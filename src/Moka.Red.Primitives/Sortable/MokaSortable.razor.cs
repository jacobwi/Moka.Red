using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Moka.Red.Core.Interactions;
using Moka.Red.Core.Utilities;

namespace Moka.Red.Primitives.Sortable;

/// <summary>
///     A list people reorder by dragging an item, or its handle, or from the keyboard: Space picks the focused item up,
///     the arrow keys and Home and End move where it would land, Space or Enter drops it and Escape puts it back, with each
///     step announced. While an item moves from the keyboard it stays in place, raised, and a bar marks the spot, all in
///     the browser; only the drop reaches .NET, which moves the item in <see cref="Items" /> and raises
///     <see cref="OnReorder" />. Reordering is confined to one list.
/// </summary>
/// <typeparam name="TItem">The item type.</typeparam>
public partial class MokaSortable<TItem>
{
	private const string JsModulePath = "./_content/Moka.Red.Primitives/Sortable/MokaSortable.razor.js";

	private readonly string _id = $"moka-sortable-{Guid.NewGuid():N}";
	private ElementReference _root;
	private DotNetObjectReference<MokaSortable<TItem>>? _dotNetRef;
	private Binding? _bound;
	private int? _focus;

	/// <summary>The list of items to render and reorder. Must be a mutable list.</summary>
	[Parameter]
	[EditorRequired]
	public IList<TItem> Items { get; set; } = default!;

	/// <summary>Template for rendering each item.</summary>
	[Parameter]
	public RenderFragment<TItem>? ItemTemplate { get; set; }

	/// <summary>
	///     Raised once an item has moved, by a drag or from the keyboard, with its old place and its new one. The list in
	///     <see cref="Items" /> is already in the new order.
	/// </summary>
	[Parameter]
	public EventCallback<(int OldIndex, int NewIndex)> OnReorder { get; set; }

	/// <summary>
	///     When true, only the grip handle starts a drag, and the rest of the item takes the pointer as usual. Default false
	///     (the whole item). The handle's hit area is 24 px, around a 14 px grip. Keyboard moves start from the item either way.
	/// </summary>
	[Parameter]
	public bool DragHandle { get; set; }

	/// <summary>
	///     How each item is drawn: <see cref="MokaSortableItemLook.Framed" />, the default, is a bordered row;
	///     <see cref="MokaSortableItemLook.Plain" /> draws no border, padding or background, for templates that are cards
	///     in their own right.
	/// </summary>
	[Parameter]
	public MokaSortableItemLook ItemLook { get; set; }

	/// <summary>
	///     Lays the items out in a row that wraps. Default false (a column). From the keyboard, Left and Right move an item
	///     in a row (swapped in a right-to-left page) and Up and Down in a column.
	/// </summary>
	[Parameter]
	public bool Horizontal { get; set; }

	/// <summary>Per-item disabled predicate. A disabled item can't be dragged, picked up or reached with Tab.</summary>
	[Parameter]
	public Func<TItem, bool>? IsItemDisabled { get; set; }

	/// <summary>
	///     Identifies an item across renders, so a moved item keeps its DOM and component state.
	///     Without it the item itself is the key. A key that more than one item returns identifies none
	///     of them: those items render unkeyed instead of making Blazor throw on the repeated key.
	/// </summary>
	[Parameter]
	public Func<TItem, object>? ItemKey { get; set; }

	/// <summary>
	///     An item's name for screen readers, such as a task's title, when the item shows more than its name. Unset, the
	///     item's text names it, in the announcements too.
	/// </summary>
	[Parameter]
	public Func<TItem, string?>? ItemLabel { get; set; }

	/// <summary>The words a screen reader hears while an item moves from the keyboard. English unless set.</summary>
	[Parameter]
	public MokaSortableText? Text { get; set; }

	/// <summary>Stops items from moving: no dragging and no keyboard moves, and the items leave the tab order.</summary>
	[Parameter]
	public override bool Disabled { get; set; }

	/// <summary>
	///     Fires on right-click of an item. When attached, the browser's default context menu is
	///     suppressed. Pair with a context-menu service:
	///     <c>OnItemContextMenu="a =&gt; Menu.Show(a.MouseEvent, ItemsFor(a.Item))"</c>.
	/// </summary>
	[Parameter]
	public EventCallback<MokaItemContextMenuArgs<TItem>> OnItemContextMenu { get; set; }

	/// <inheritdoc />
	protected override string RootClass => "moka-sortable";

	/// <inheritdoc />
	protected override string CssClass => new CssBuilder(RootClass)
		.AddClass("moka-sortable--horizontal", Horizontal)
		.AddClass("moka-sortable--has-handle", DragHandle)
		.AddClass("moka-sortable--plain", ItemLook == MokaSortableItemLook.Plain)
		.AddClass(Class)
		.Build();

	private MokaSortableText Words => Text ?? MokaSortableText.Default;

	private string HintId => $"{_id}-hint";

	/// <inheritdoc />
	protected override bool ShouldRender() => true;

	private static string ItemCssClass(bool disabled) => new CssBuilder("moka-sortable-item")
		.AddClass("moka-sortable-item--disabled", disabled)
		.Build();

	private string? ItemTabIndex(bool disabled) => Disabled || disabled ? null : "0";

	private string? ItemHintId(bool disabled) => Disabled || disabled ? null : HintId;

	// Blazor throws when two sibling items carry the same @key, which equal items do without an
	// ItemKey (a list of strings with a repeat, say). A key several items share is dropped for all
	// of them, so they render unkeyed and are matched by position; unique keys stay. The set uses
	// the default equality, which is what Blazor compares keys with.
	private object?[] ItemKeys()
	{
		var keys = new object?[Items.Count];
		var seen = new HashSet<object>();
		HashSet<object>? repeated = null;
		for (int i = 0; i < Items.Count; i++)
		{
			object? key = ItemKey?.Invoke(Items[i]) ?? Items[i];
			keys[i] = key;
			if (key is not null && !seen.Add(key))
			{
				(repeated ??= []).Add(key);
			}
		}

		if (repeated is not null)
		{
			for (int i = 0; i < keys.Length; i++)
			{
				if (keys[i] is { } key && repeated.Contains(key))
				{
					keys[i] = null;
				}
			}
		}

		return keys;
	}

	private async Task HandleItemContextMenu(TItem item, MouseEventArgs e)
	{
		if (OnItemContextMenu.HasDelegate)
		{
			await OnItemContextMenu.InvokeAsync(new MokaItemContextMenuArgs<TItem>(item, e));
		}
	}

	/// <summary>Called from the browser when a drag ends: the item at <paramref name="oldIndex" /> goes to <paramref name="newIndex" />.</summary>
	/// <param name="oldIndex">Where the item was.</param>
	/// <param name="newIndex">Where it lands, counted in the list as it is after the move.</param>
	/// <returns>A completed task; the move is applied before it returns.</returns>
	[JSInvokable]
	public Task OnSortEnd(int oldIndex, int newIndex) => Move(oldIndex, newIndex, false);

	/// <summary>
	///     Called from the browser when an item is dropped: the item at <paramref name="oldIndex" /> goes to
	///     <paramref name="newIndex" />, counted in the list as it is after the move.
	/// </summary>
	/// <param name="oldIndex">Where the item was.</param>
	/// <param name="newIndex">Where it lands.</param>
	/// <param name="byKeyboard">Whether it was moved from the keyboard, so focus follows it.</param>
	/// <returns>A completed task; the move is applied before it returns.</returns>
	[JSInvokable]
	public Task Move(int oldIndex, int newIndex, bool byKeyboard)
	{
		if (Disabled || oldIndex == newIndex || oldIndex < 0 || oldIndex >= Items.Count || newIndex < 0 || newIndex >= Items.Count)
		{
			return Task.CompletedTask;
		}

		TItem item = Items[oldIndex];
		if (IsItemDisabled?.Invoke(item) == true)
		{
			return Task.CompletedTask;
		}

		Items.RemoveAt(oldIndex);
		Items.Insert(newIndex, item);
		if (byKeyboard)
		{
			_focus = newIndex;
		}

		StateHasChanged();
		RunDetached(() => OnReorder.InvokeAsync((oldIndex, newIndex)));
		return Task.CompletedTask;
	}

	/// <inheritdoc />
	protected override async Task OnAfterRenderAsync(bool firstRender)
	{
		Binding? wanted = Disabled ? null : new Binding(Horizontal, DragHandle, Words);
		if (wanted != _bound)
		{
			if (_bound is not null)
			{
				await SafeModuleInvokeVoidAsync(JsModulePath, "unbindSortable", _root);
			}

			_bound = wanted;
			if (wanted is { } binding)
			{
				_dotNetRef ??= DotNetObjectReference.Create(this);
				await SafeModuleInvokeVoidAsync(JsModulePath, "bindSortable", _root, _dotNetRef, Options(binding));
			}
		}

		if (_focus is { } index)
		{
			_focus = null;
			await SafeModuleInvokeVoidAsync(JsModulePath, "focusItem", _root, index);
		}
	}

	/// <inheritdoc />
	protected override async ValueTask DisposeAsyncCore()
	{
		if (_bound is not null)
		{
			await SafeModuleInvokeVoidAsync(JsModulePath, "unbindSortable", _root);
		}

		_dotNetRef?.Dispose();
		_dotNetRef = null;

		await base.DisposeAsyncCore();
	}

	private static Dictionary<string, object?> Options(Binding binding) => new()
	{
		["horizontal"] = binding.Horizontal,
		["dragHandle"] = binding.DragHandle,
		["pickedUp"] = binding.Words.PickedUp,
		["moving"] = binding.Words.Moving,
		["dropped"] = binding.Words.Dropped,
		["cancelled"] = binding.Words.Cancelled
	};

	private readonly record struct Binding(bool Horizontal, bool DragHandle, MokaSortableText Words);
}
