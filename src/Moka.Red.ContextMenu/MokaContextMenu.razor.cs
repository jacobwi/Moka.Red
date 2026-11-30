using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Moka.Red.Core.Base;
using Moka.Red.Core.Enums;
using Moka.Red.Core.Theming;
using Moka.Red.Core.Utilities;

namespace Moka.Red.ContextMenu;

/// <summary>
///     Renders a context menu at a fixed position with support for icons, shortcuts,
///     dividers, checked items, disabled items, nested sub-menus, and keyboard navigation.
///     The menu measures itself after render and clamps into the viewport. A menu that does not fit
///     below its anchor opens above it; sub-menus open flush to the parent's right edge and flip to
///     the left when they would overflow. An open menu, and each sub-menu, sits in the browser's top
///     layer, so no ancestor clips or captures it and no stacking context covers it.
/// </summary>
public partial class MokaContextMenu : ComponentBase, IAsyncDisposable
{
	private const string ModulePath = "./_content/Moka.Red.ContextMenu/MokaContextMenu.razor.js";
	private const string PopupModulePath = "./_content/Moka.Red.Core/moka-popup.js";

	/// <summary>Hover-intent delay before a sub-menu opens, in milliseconds.</summary>
	private const int SubmenuOpenDelayMs = 140;

	/// <summary>Grace period before a sub-menu closes after the pointer leaves the menu, in milliseconds.</summary>
	private const int SubmenuCloseDelayMs = 250;

	/// <summary>Vertical nudge so a sub-menu's first row lines up with its parent item.</summary>
	private const double SubmenuTopOffset = 6;

	/// <summary>Horizontal offset used only when the menu cannot be measured (matches the CSS min-width).</summary>
	private const double UnmeasuredSubmenuOffset = 180;

	/// <summary>Gap kept between the menu and the viewport edge, in pixels.</summary>
	private const double ViewportMargin = 8;

	/// <summary>Gap kept between a menu and the element it opens under, matching the trigger's.</summary>
	private const double AnchorGap = 4;

	// The .NET key handler moves the highlight and opens sub-menus, so these keys must not also
	// scroll the page behind the menu. A null selector means the menu element itself.
	private static readonly Dictionary<string, object?> NavigationKeys = new()
	{
		["selector"] = null,
		["keys"] = new[] { " ", "ArrowDown", "ArrowUp", "ArrowLeft", "ArrowRight", "Home", "End" }
	};

	// Tab closes the whole menu, and closing puts focus back where it was before the menu opened.
	// Left alone, Tab would first move focus to whatever follows the menu in the page, which for a
	// shared menu at the end of the layout is somewhere unrelated, or out of the page.
	private static readonly Dictionary<string, object?> TabKey = new()
	{
		["selector"] = null,
		["keys"] = new[] { "Tab" }
	};

	private static readonly Dictionary<string, object?>[] KeyRules = [NavigationKeys];

	// Only for a menu that can close itself. One without OnClose leaves Tab alone, so Tab still
	// moves focus on instead of trapping it in a menu that stays open.
	private static readonly Dictionary<string, object?>[] ClosingKeyRules = [NavigationKeys, TabKey];

	private readonly string _idPrefix = $"moka-ctx-{Guid.NewGuid():N}";
	private ElementReference _backdropRef;
	private bool _disposed;
	private DotNetObjectReference<MokaContextMenu>? _dotNetRef;
	private int _focusedIndex = -1;
	private string? _focusToken;
	private bool _isOpen;
	private string? _liftedMenu;
	private double _menuLeft;
	private ElementReference _menuRef;
	private IJSObjectReference? _module;
	private int _openSubmenuIndex = -1;
	private MokaContextMenuItem? _openSubmenuParent;
	private IJSObjectReference? _popupModule;
	private double _positionedForX;
	private double _positionedForY;
	private bool _positionResolved;
	private bool _reclaimFocus;
	private double _renderX;
	private double _renderY;
	private bool _submenuFocusRequested;
	private ITimer? _submenuTimer;
	private int _submenuWait;
	private double _submenuX;
	private double _submenuY;
	private bool _takeFocus;
	private bool _wasVisible;

	[Inject]
	private IJSRuntime JsRuntime { get; set; } = default!;

	// Optional, so looked up rather than injected: [Inject] throws when a service is missing.
	[Inject]
	private IServiceProvider Services { get; set; } = default!;

	[Inject]
	private NavigationManager Navigation { get; set; } = default!;

	// An app can register its own clock. A test does, so no test waits on a real hover delay.
	private TimeProvider Clock => Services.GetService<TimeProvider>() ?? TimeProvider.System;

	/// <summary>The menu that renders this one as its sub-menu. Null for a root menu.</summary>
	[CascadingParameter]
	private MokaContextMenu? ParentMenu { get; set; }

	/// <summary>The menu items to display.</summary>
	[Parameter]
	[EditorRequired]
	public IReadOnlyList<MokaContextMenuItem> Items { get; set; } = [];

	/// <summary>Whether the menu is visible.</summary>
	[Parameter]
	public bool Visible { get; set; }

	/// <summary>Horizontal position in pixels from the left edge of the viewport.</summary>
	[Parameter]
	public double X { get; set; }

	/// <summary>Vertical position in pixels from the top edge of the viewport.</summary>
	[Parameter]
	public double Y { get; set; }

	/// <summary>
	///     Whether the keyboard opened the menu. It then opens with its first enabled item highlighted, so
	///     Enter chooses it straight away. Read when the menu opens. <see cref="MokaContextMenuTrigger" /> and
	///     <see cref="MokaContextMenuHost" /> set it.
	/// </summary>
	[Parameter]
	public bool OpenedFromKeyboard { get; set; }

	/// <summary>
	///     Top edge of what the menu opens under, in viewport pixels, such as the button a menu hangs below.
	///     A menu that does not fit below <see cref="Y" /> opens above this line instead of covering it.
	///     Leave it null for a menu at a pointer, which then opens above <see cref="Y" />.
	/// </summary>
	[Parameter]
	public double? AnchorTop { get; set; }

	/// <summary>
	///     Opens the menu under whatever has focus instead of at <see cref="X" /> and <see cref="Y" />, for a
	///     menu the keyboard opened: a keyboard click and the context-menu key both report a position of 0,0,
	///     which would put the menu in the corner of the viewport. The focused element is measured while the
	///     menu positions itself, before it takes focus. Ignored by sub-menus, which sit beside their item.
	/// </summary>
	[Parameter]
	public bool AnchorToFocus { get; set; }

	/// <summary>
	///     Whether this instance is a nested sub-menu. Set automatically when a parent menu renders
	///     its children: sub-menus skip the backdrop, and take focus only when the keyboard opens them.
	/// </summary>
	[Parameter]
	public bool IsSubmenu { get; set; }

	/// <summary>
	///     Left edge of the parent menu in viewport pixels. Set automatically for sub-menus and used
	///     as the flip anchor when the sub-menu does not fit to the right of its parent.
	/// </summary>
	[Parameter]
	public double? ParentLeft { get; set; }

	/// <summary>
	///     Fires when the menu should close: a backdrop click, Escape in the top-level menu, Tab in any
	///     menu, or item activation. Escape in a sub-menu closes only that sub-menu.
	/// </summary>
	[Parameter]
	public EventCallback OnClose { get; set; }

	/// <summary>
	///     How the menu's panel is drawn. Null takes the theme's popup look (<see cref="MokaTheme.WithPopups" />), which
	///     reaches every floating panel through the provider's root. A value here wins over the theme, and a menu passes
	///     it on to its sub-menus. Only the new design draws the looks: under <see cref="MokaTheme.Dark" /> and
	///     <see cref="MokaTheme.Light" /> the menu looks the same whatever this says.
	/// </summary>
	[Parameter]
	public MokaPopupLook? Look { get; set; }

	/// <summary>
	///     How the rows' text is drawn. <see cref="MokaContextMenuItemStyle.Standard" /> by default;
	///     <see cref="MokaContextMenuItemStyle.Quiet" /> is regular weight in a softer ink until a row is lit. A menu passes
	///     it on to its sub-menus. Only the new design draws it: under <see cref="MokaTheme.Dark" /> and
	///     <see cref="MokaTheme.Light" /> the rows look the same whatever this says.
	/// </summary>
	[Parameter]
	public MokaContextMenuItemStyle ItemStyle { get; set; }

	/// <summary>
	///     What screen readers hear after the text of an item whose <see cref="MokaContextMenuItem.Target" /> opens another
	///     tab, after a comma. The row shows an external-link mark. A menu passes it on to its sub-menus.
	/// </summary>
	[Parameter]
	public string NewTabText { get; set; } = "opens in a new tab";

	/// <summary>
	///     The component that redraws after an item runs. Each item's <see cref="MokaContextMenuItem.OnClick" /> runs
	///     through it the way an <see cref="EventCallback" /> runs through its receiver, so what the item changed shows
	///     without a <c>StateHasChanged</c>. Null runs items from the menu, which redraws only the menu. A menu passes it on
	///     to its sub-menus. <see cref="MokaContextMenuHost" /> passes <see cref="IMokaContextMenuService.Owner" />.
	/// </summary>
	[Parameter]
	public IHandleEvent? Owner { get; set; }

	/// <summary>Id of the item whose sub-menu is open. The sub-menu takes its accessible name from it.</summary>
	internal string? OpenSubmenuItemId => _openSubmenuParent is null ? null : ItemId(_openSubmenuIndex);

	/// <inheritdoc />
	public async ValueTask DisposeAsync()
	{
		if (_disposed)
		{
			return;
		}

		_disposed = true;
		CancelSubmenuTimer();

		if (_focusToken is not null)
		{
			string token = _focusToken;
			_focusToken = null;
			await TryInvokeVoidAsync("restoreFocus", token);
		}

		if (_liftedMenu is not null)
		{
			_liftedMenu = null;
			await TryInvokePopupAsync("close", _idPrefix);
		}

		await _module.SafeDisposeAsync();
		_module = null;
		await _popupModule.SafeDisposeAsync();
		_popupModule = null;
		_dotNetRef?.Dispose();

		GC.SuppressFinalize(this);
	}

	/// <summary>
	///     Called from JS just before a key press, with the row the mouse is on, so the key carries on from there
	///     instead of from the row the keyboard last lit. Changes nothing on screen until the key is handled.
	/// </summary>
	/// <param name="index">The row's <c>data-moka-index</c>.</param>
	[JSInvokable]
	public void OnItemHovered(int index)
	{
		int actionIndex = index - HoverIndexBase;
		List<MokaContextMenuItem> actionItems = GetActionItems();
		if (actionIndex >= 0 && actionIndex < actionItems.Count && !actionItems[actionIndex].Disabled)
		{
			_focusedIndex = actionIndex;
		}
	}

	// A sub-menu is a DOM child of its parent, so the parent's hover tracking also sees the sub-menu's rows
	// and reports them on a key press. Each menu numbers its rows after its parent's, so a parent can tell a
	// row of its own from one of a sub-menu's and ignore the latter.
	private int HoverIndexBase => ParentMenu is null ? 0 : ParentMenu.HoverIndexBase + ParentMenu.GetActionItems().Count;

	// Whether the last render drew the menu. Closed, it draws nothing, so new parameters while it stays closed (a trigger
	// with no host passes its items on every render) need no render; the render that closes it still runs.
	private bool _drawnOpen;

	/// <inheritdoc />
	protected override bool ShouldRender() => Visible || _drawnOpen;

	/// <inheritdoc />
	protected override void OnParametersSet()
	{
		if (!Visible)
		{
			_isOpen = false;
			_focusedIndex = -1;
			_openSubmenuParent = null;
			_openSubmenuIndex = -1;
			_submenuFocusRequested = false;
			_takeFocus = false;
			_reclaimFocus = false;
			CancelSubmenuTimer();
			_positionResolved = false;
			_renderX = X;
			_renderY = Y;
			return;
		}

		if (!_isOpen)
		{
			_isOpen = true;

			// Enter should choose something right after a keyboard open, as in a native menu.
			if (OpenedFromKeyboard)
			{
				MoveHighlight(-1, 1, GetActionItems());
			}
		}

		// Asked on every parameter set, not just the first, so a sub-menu already open from a
		// hover also hears it when the keyboard opens it.
		if (ParentMenu?.TakeSubmenuFocusRequest() == true)
		{
			_takeFocus = true;
			MoveHighlight(-1, 1, GetActionItems());
		}

		if (_positionResolved && _positionedForX == X && _positionedForY == Y)
		{
			return;
		}

		_positionResolved = false;
		_renderX = X;
		_renderY = Y;
	}

	/// <inheritdoc />
	protected override async Task OnAfterRenderAsync(bool firstRender)
	{
		// Before anything measures the menu: in the top layer its fixed coordinates are always the
		// window's, which a transformed, filtered or contained ancestor would otherwise have captured.
		await SyncTopLayerAsync();

		// Position first: the menu is visibility:hidden until it is clamped, and a hidden
		// element cannot take focus. Resolving triggers the re-render that runs the open hook.
		if (Visible && !_positionResolved)
		{
			await ResolvePositionAsync();
			return;
		}

		if (Visible != _wasVisible)
		{
			_wasVisible = Visible;
			if (!Visible)
			{
				await HandleClosedAsync();
				return;
			}

			await HandleOpenedAsync();
		}

		if (!Visible)
		{
			return;
		}

		if (_takeFocus)
		{
			_takeFocus = false;
			await FocusMenuAsync();
		}

		if (_reclaimFocus)
		{
			_reclaimFocus = false;
			await TryInvokeVoidAsync("reclaimFocus", _menuRef);
		}
	}

	#region Rendering helpers

	private string MenuClass => new CssBuilder("moka-ctx-menu")
		.AddClass("moka-ctx-menu--submenu", IsSubmenu)
		.AddClass("moka-ctx-menu--measuring", !_positionResolved)
		.AddClass(Look is { } look ? $"moka-popups-{MokaEnumHelpers.ToCssClass(look)}" : null)
		.AddClass("moka-ctx-menu--quiet", ItemStyle == MokaContextMenuItemStyle.Quiet)
		.Build();

	private string MenuStyle => new StyleBuilder()
		.AddStyle("left", FormatPx(_renderX))
		.AddStyle("top", FormatPx(_renderY))
		.Build() ?? string.Empty;

	private static string FormatPx(double value) =>
		value.ToString("0.##", CultureInfo.InvariantCulture) + "px";

	// Focus stays on the menu while the arrows move the highlight, so aria-activedescendant
	// points at the highlighted item by this id.
	private string ItemId(int actionIndex) => $"{_idPrefix}-item-{actionIndex}";

	private string ItemClass(MokaContextMenuItem item, int actionIndex) => new CssBuilder("moka-ctx-item")
		.AddClass("moka-ctx-item--disabled", item.Disabled)
		.AddClass("moka-ctx-item--focused", actionIndex == _focusedIndex)
		.AddClass("moka-ctx-item--danger", item.Danger)
		.AddClass("moka-ctx-item--hinted", HasHint(item))
		.AddClass(item.CssClass)
		.Build();

	private static bool HasHint(MokaContextMenuItem item) => !string.IsNullOrWhiteSpace(item.Hint);

	private string? HintId(MokaContextMenuItem item, int actionIndex) => HasHint(item) ? $"{ItemId(actionIndex)}-hint" : null;

	// The swatch sits in the box an icon takes, so a menu of colors lines up with one of icons.
	private static readonly string IconSlotStyle =
		new StyleBuilder().AddStyle("--moka-icon-slot", MokaEnumHelpers.ToPixels(MokaSize.Xs)).Build()!;

	// The check usually takes the icon's place. Where an item's color would then be lost, the check gets a column of
	// its own in every row, so a checked color shows both and the names still line up.
	private bool HasCheckColumn => Items.Any(item => item.Checked) && Items.Any(item => ItemColor(item) is not null);

	private static string? ItemColor(MokaContextMenuItem item)
	{
		if (CssValues.IsColor(item.ColorValue))
		{
			return item.ColorValue.Trim();
		}

		return item.Label is { } label && Enum.IsDefined(label) ? MokaLabelColors.Solid(label) : null;
	}

	// Written on the element itself, so the rules that recolor a hovered or lit row's icon can't reach it.
	private static string? ColorStyle(string color) => new StyleBuilder().AddStyle("color", color).Build();

	private static string? SwatchStyle(string color) => new StyleBuilder().AddStyle("background-color", color).Build();

	// A string, not a bool: Blazor drops a false boolean attribute, and a missing aria-expanded
	// does not read as collapsed.
	private string? AriaExpanded(MokaContextMenuItem item)
	{
		if (!item.HasChildren)
		{
			return null;
		}

		return ReferenceEquals(_openSubmenuParent, item) ? "true" : "false";
	}

	/// <summary>
	///     Flattens <see cref="Items" /> into the rows actually rendered. An item with no text and no
	///     children is a divider regardless of <see cref="MokaContextMenuItem.DividerBefore" />, so it
	///     never becomes an empty clickable row. Leading, trailing, and repeated dividers are dropped.
	///     <c>ActionIndex</c> matches the index used for keyboard focus.
	/// </summary>
	private List<MenuEntry> BuildEntries()
	{
		var entries = new List<MenuEntry>(Items.Count);
		int actionIndex = 0;
		bool pendingDivider = false;

		foreach (MokaContextMenuItem item in Items)
		{
			if (string.IsNullOrEmpty(item.Text) && !item.HasChildren)
			{
				pendingDivider = entries.Count > 0;
				continue;
			}

			if ((pendingDivider || item.DividerBefore) && entries.Count > 0)
			{
				entries.Add(new MenuEntry(true, null, -1));
			}

			pendingDivider = false;
			entries.Add(new MenuEntry(false, item, actionIndex));
			actionIndex++;
		}

		return entries;
	}

	private List<MokaContextMenuItem> GetActionItems()
	{
		var items = new List<MokaContextMenuItem>(Items.Count);
		foreach (MenuEntry entry in BuildEntries())
		{
			if (!entry.IsDivider && entry.Item is not null)
			{
				items.Add(entry.Item);
			}
		}

		return items;
	}

	#endregion

	#region Interaction

	// Navigating to a javascript: URL would run it, and so would a link to one.
	private static string? LinkOf(MokaContextMenuItem item) =>
		item.HasChildren || string.IsNullOrEmpty(item.Href) ? null : UrlValues.SafeHref(item.Href);

	// Checked is a bool, so only an item that is on can be told apart from a plain one; it says so to screen readers.
	private static bool IsCheckedItem(MokaContextMenuItem item) => item.Checked && !item.HasChildren;

	// A click on a row with an address was the link's own. From the keyboard the menu follows it: another tab first,
	// while the browser still counts the key press, and the page last, after the action.
	private async Task HandleItemClick(MokaContextMenuItem item, bool byKeyboard)
	{
		if (item.Disabled || item.HasChildren)
		{
			return;
		}

		string? href = byKeyboard ? LinkOf(item) : null;
		bool newTab = href is not null && UrlValues.OpensNewTab(item.Target);
		if (newTab)
		{
			await TryInvokeVoidAsync("openTab", href, item.Target);
		}

		// Close first. The menu used to wait for the action, so an action that opened a dialog left
		// the menu open behind it until the dialog was done.
		if (OnClose.HasDelegate)
		{
			await OnClose.InvokeAsync();
		}

		MulticastDelegate? action = (MulticastDelegate?)item.OnClick ?? item.OnClickSync;
		if (action is not null)
		{
			await new EventCallback(Owner, action).InvokeAsync();
		}

		if (href is not null && !newTab)
		{
			Navigation.NavigateTo(href);
		}
	}

	// Hovering only opens and closes sub-menus: CSS draws the highlight. Without sub-menus there's nothing to
	// do, and a default EventCallback renders no listener, so a plain menu spends no round trips on the mouse.
	private bool HasSubmenus => Items.Any(item => item.HasChildren);

	private EventCallback MenuEnterHandler => HasSubmenus
		? EventCallback.Factory.Create(this, HandleMenuMouseEnter)
		: default;

	private EventCallback MenuLeaveHandler => HasSubmenus
		? EventCallback.Factory.Create(this, HandleMenuMouseLeave)
		: default;

	private EventCallback ItemEnterHandler(MokaContextMenuItem item, int actionIndex) => HasSubmenus
		? EventCallback.Factory.Create(this, () => HandleMouseEnterItem(item, actionIndex))
		: default;

	private void HandleMouseEnterItem(MokaContextMenuItem item, int actionIndex)
	{
		CancelSubmenuTimer();

		if (!item.HasChildren)
		{
			// Leaving a sub-menu parent for a sibling closes the sub-menu immediately.
			CloseSubmenu();
			return;
		}

		if (ReferenceEquals(_openSubmenuParent, item))
		{
			return;
		}

		StartSubmenuTimer(SubmenuOpenDelayMs, () => OpenSubmenuAsync(item, actionIndex, takeFocus: false));
	}

	private void HandleMenuMouseEnter() => CancelSubmenuTimer();

	/// <summary>
	///     The sub-menu is a DOM descendant of this menu, so <c>mouseleave</c> fires only once the
	///     pointer has left both. A short grace period keeps the sub-menu open across that transition.
	/// </summary>
	private void HandleMenuMouseLeave()
	{
		if (_openSubmenuParent is null)
		{
			return;
		}

		StartSubmenuTimer(SubmenuCloseDelayMs, () =>
		{
			CloseSubmenu();
			StateHasChanged();
			return Task.CompletedTask;
		});
	}

	private async Task HandleKeyDown(KeyboardEventArgs e)
	{
		List<MokaContextMenuItem> actionItems = GetActionItems();

		switch (e.Key)
		{
			case "Escape":
				CancelSubmenuTimer();

				// Escape closes only the menu that has focus. In a sub-menu that hands focus back.
				if (ParentMenu is not null)
				{
					await ParentMenu.CloseSubmenuFromKeyboardAsync();
				}
				else if (OnClose.HasDelegate)
				{
					await OnClose.InvokeAsync();
				}

				break;

			case "Tab":
				// Tab leaves the menu, so the whole menu closes: a sub-menu gets the root's OnClose.
				// The browser does not move focus (ClosingKeyRules), and the root puts it back on close.
				CancelSubmenuTimer();
				if (OnClose.HasDelegate)
				{
					await OnClose.InvokeAsync();
				}

				break;

			case "ArrowDown":
				MoveHighlight(_focusedIndex, 1, actionItems);
				break;

			case "ArrowUp":
				MoveHighlight(_focusedIndex, -1, actionItems);
				break;

			case "Home":
				MoveHighlight(-1, 1, actionItems);
				break;

			case "End":
				MoveHighlight(actionItems.Count, -1, actionItems);
				break;

			// A held key repeats. Enter that opened the menu from a button can still be down when the menu
			// takes focus, and its repeats would choose the item a keyboard open highlights.
			case "Enter" or " " when !e.Repeat:
				if (TryGetFocusedItem(actionItems, out MokaContextMenuItem activated))
				{
					if (activated.HasChildren)
					{
						await OpenSubmenuFromKeyboardAsync(activated, _focusedIndex);
					}
					else
					{
						await HandleItemClick(activated, true);
					}
				}

				break;

			case "ArrowRight":
				if (TryGetFocusedItem(actionItems, out MokaContextMenuItem expanded) && expanded.HasChildren)
				{
					await OpenSubmenuFromKeyboardAsync(expanded, _focusedIndex);
				}

				break;

			case "ArrowLeft":
				CancelSubmenuTimer();
				if (ParentMenu is not null)
				{
					await ParentMenu.CloseSubmenuFromKeyboardAsync();
				}
				else
				{
					CloseSubmenu();
				}

				break;
		}
	}

	private bool TryGetFocusedItem(List<MokaContextMenuItem> actionItems, out MokaContextMenuItem item)
	{
		if (_focusedIndex >= 0 && _focusedIndex < actionItems.Count)
		{
			item = actionItems[_focusedIndex];
			return true;
		}

		item = null!;
		return false;
	}

	/// <summary>
	///     Moves the highlight from <paramref name="start" /> to the next enabled item in the direction
	///     of <paramref name="delta" />, wrapping at the ends. -1 and <c>Count</c> sit just outside the
	///     list, for Home and End. With every item disabled the highlight stays where it was.
	/// </summary>
	private void MoveHighlight(int start, int delta, List<MokaContextMenuItem> actionItems)
	{
		int index = start;
		for (int step = 0; step < actionItems.Count; step++)
		{
			index += delta;
			if (index < 0)
			{
				index = actionItems.Count - 1;
			}
			else if (index >= actionItems.Count)
			{
				index = 0;
			}

			if (!actionItems[index].Disabled)
			{
				_focusedIndex = index;
				return;
			}
		}
	}

	private async Task HandleBackdropClick()
	{
		CancelSubmenuTimer();
		if (OnClose.HasDelegate)
		{
			await OnClose.InvokeAsync();
		}
	}

	#endregion

	#region Sub-menus

	/// <summary>Right, Enter or Space on an item with children: open its sub-menu with focus in it.</summary>
	private async Task OpenSubmenuFromKeyboardAsync(MokaContextMenuItem item, int actionIndex)
	{
		CancelSubmenuTimer();

		if (ReferenceEquals(_openSubmenuParent, item))
		{
			// Already open from a hover, so it only needs focus. It picks the request up when
			// this menu renders.
			_submenuFocusRequested = true;
			StateHasChanged();
			return;
		}

		await OpenSubmenuAsync(item, actionIndex, takeFocus: true);
	}

	/// <summary>
	///     Called by the open sub-menu each time it gets parameters: whether the keyboard opened it,
	///     in which case it takes focus and highlights its first enabled item. Answers true once.
	/// </summary>
	internal bool TakeSubmenuFocusRequest()
	{
		bool requested = _submenuFocusRequested;
		_submenuFocusRequested = false;
		return requested;
	}

	/// <summary>Left or Escape in the open sub-menu: close it and put focus back on its item here.</summary>
	internal async Task CloseSubmenuFromKeyboardAsync()
	{
		CancelSubmenuTimer();
		if (_openSubmenuParent is null)
		{
			return;
		}

		_focusedIndex = _openSubmenuIndex;
		CloseSubmenu();
		StateHasChanged();

		// This call goes out before the render that removes the sub-menu, so focus moves straight
		// here instead of falling to the body first.
		await FocusMenuAsync();
	}

	/// <summary>
	///     Closes the open sub-menu. If focus was in it, removing it leaves focus on the body, so this
	///     menu takes focus back after the render.
	/// </summary>
	private void CloseSubmenu()
	{
		if (_openSubmenuParent is null)
		{
			return;
		}

		_openSubmenuParent = null;
		_openSubmenuIndex = -1;
		_submenuFocusRequested = false;
		_reclaimFocus = true;
	}

	// The pointer routinely leaves before a wait runs out, so a wait is cut short by disposing its timer, which
	// throws nothing. That doesn't stop a callback that already fired and is waiting for the renderer, so each
	// wait carries the number it started under and only the latest one acts.
	private void StartSubmenuTimer(int delayMs, Func<Task> work)
	{
		CancelSubmenuTimer();
		int wait = _submenuWait;
		_submenuTimer = Clock.CreateTimer(
			_ => _ = RunSubmenuTimerAsync(wait, work),
			null,
			TimeSpan.FromMilliseconds(delayMs),
			Timeout.InfiniteTimeSpan);
	}

	private void CancelSubmenuTimer()
	{
		_submenuTimer?.Dispose();
		_submenuTimer = null;
		_submenuWait++;
	}

	private async Task RunSubmenuTimerAsync(int wait, Func<Task> work)
	{
		try
		{
			await InvokeAsync(() => _disposed || wait != _submenuWait ? Task.CompletedTask : work());
		}
		catch (Exception ex) when (!_disposed)
		{
			await DispatchExceptionAsync(ex);
		}
	}

	#endregion

	#region Positioning

	/// <summary>
	///     Shows the rendered menu, with the root's backdrop under it, in the browser's top layer, and takes it
	///     out once the menu is gone. The menu keeps placing itself: Core's moka-popup.js gets no anchor, so it
	///     only lifts it. A menu element is new on every open, so a new one is lifted again.
	/// </summary>
	private async Task SyncTopLayerAsync()
	{
		string? menu = Visible ? _menuRef.Id : null;
		if (menu == _liftedMenu)
		{
			return;
		}

		_liftedMenu = menu;
		if (menu is null)
		{
			await TryInvokePopupAsync("close", _idPrefix);
			return;
		}

		object? backdrop = IsSubmenu ? null : _backdropRef;
		await TryInvokePopupAsync("open", _idPrefix, _menuRef, null, backdrop, null);
	}

	/// <summary>
	///     Anchors a sub-menu to the parent's measured right edge and the hovered row's top edge.
	///     The sub-menu clamps and, if needed, flips itself once it knows its own size.
	/// </summary>
	private async Task OpenSubmenuAsync(MokaContextMenuItem item, int actionIndex, bool takeFocus)
	{
		if (item.Disabled)
		{
			return;
		}

		ItemAnchor? anchor = await TryInvokeAsync<ItemAnchor?>("measureItemAnchor", _menuRef, actionIndex);

		if (anchor is not null)
		{
			_menuLeft = anchor.MenuLeft;
			_submenuX = anchor.MenuRight;
			_submenuY = anchor.ItemTop - SubmenuTopOffset;
		}
		else
		{
			_menuLeft = _renderX;
			_submenuX = _renderX + UnmeasuredSubmenuOffset;
			_submenuY = _renderY;
		}

		// Swapping one sub-menu for another drops focus to the body if the old one had it.
		if (_openSubmenuParent is not null && !ReferenceEquals(_openSubmenuParent, item))
		{
			_reclaimFocus = true;
		}

		_openSubmenuParent = item;
		_openSubmenuIndex = actionIndex;

		// Set after the measurement, not before: this menu renders while that call is out, and the
		// sub-menu open at that moment (from a hover) would take the request meant for this one.
		_submenuFocusRequested = takeFocus;
		StateHasChanged();
	}

	/// <summary>
	///     Measures the rendered menu and moves it so it sits inside the viewport. A sub-menu that
	///     would overflow the right edge flips to the left of its parent first. A root menu that would
	///     overflow the bottom opens above its anchor, and is only pushed up when that does not fit either.
	/// </summary>
	private async Task ResolvePositionAsync()
	{
		try
		{
			MenuMetrics? metrics = await TryInvokeAsync<MenuMetrics?>("measureMenu", _menuRef);
			if (metrics is null)
			{
				return;
			}

			double? anchorTop = AnchorTop;
			if (AnchorToFocus && !IsSubmenu &&
			    await TryInvokeAsync<FocusBox?>("measureFocusedElement") is { } focused)
			{
				_renderX = focused.Left;
				_renderY = focused.Bottom + AnchorGap;
				anchorTop = focused.Top - AnchorGap;
			}

			double x = _renderX;
			if (IsSubmenu && ParentLeft.HasValue &&
			    x + metrics.Width > metrics.ViewportWidth - ViewportMargin)
			{
				x = ParentLeft.Value - metrics.Width;
			}

			// Clamping alone would push the menu up over the pointer or the button it opened from.
			// A sub-menu keeps the clamp: it sits beside its item, so moving up covers nothing.
			double y = _renderY;
			if (!IsSubmenu && y + metrics.Height > metrics.ViewportHeight - ViewportMargin)
			{
				double above = (anchorTop ?? y) - metrics.Height;
				if (above >= ViewportMargin)
				{
					y = above;
				}
			}

			Point? clamped = await TryInvokeAsync<Point?>(
				"constrainToViewport", x, y, metrics.Width, metrics.Height, ViewportMargin);

			_renderX = clamped?.X ?? x;
			_renderY = clamped?.Y ?? y;
		}
		finally
		{
			// Whatever happened, stop hiding the menu and do not measure this position again.
			_positionedForX = X;
			_positionedForY = Y;
			_positionResolved = true;
			StateHasChanged();
		}
	}

	#endregion

	#region Focus

	private async Task HandleOpenedAsync()
	{
		// The menu element is new on every open, so it is bound every time.
		await TryInvokeVoidAsync("preventKeys", _menuRef, OnClose.HasDelegate ? ClosingKeyRules : KeyRules);

		// The row under the mouse is lit in CSS and reaches .NET only just before a key, so hovering sends nothing.
		_dotNetRef ??= DotNetObjectReference.Create(this);
		await TryInvokeVoidAsync("trackHover", _menuRef, _dotNetRef);

		// A sub-menu takes focus only when the keyboard opened it, through the parent's request.
		if (IsSubmenu)
		{
			return;
		}

		_focusToken = await TryInvokeAsync<string?>("captureFocus");
		_takeFocus = true;
	}

	private async Task HandleClosedAsync()
	{
		CancelSubmenuTimer();

		if (_focusToken is null)
		{
			return;
		}

		string token = _focusToken;
		_focusToken = null;
		await TryInvokeVoidAsync("restoreFocus", token);
	}

	private async Task FocusMenuAsync()
	{
		if (_disposed)
		{
			return;
		}

		try
		{
			await _menuRef.FocusAsync();
		}
		catch (Exception ex) when (MokaJsInterop.IsCircuitGone(ex))
		{
		}
		catch (JSException)
		{
			// The menu left the DOM before the call reached the browser.
		}
		catch (InvalidOperationException)
		{
			// No JS runtime (prerender) or the element is already gone.
		}
	}

	#endregion

	#region JS interop

	/// <summary>
	///     Invokes a module function, returning <c>default</c> when JS is unavailable
	///     (prerendering, a disconnected circuit, or a disposed component).
	/// </summary>
	private async Task<T?> TryInvokeAsync<[DynamicallyAccessedMembers(
		DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.PublicFields |
		DynamicallyAccessedMemberTypes.PublicProperties)] T>(string identifier, params object?[] args)
	{
		if (_disposed)
		{
			return default;
		}

		try
		{
			_module ??= await JsRuntime.InvokeAsync<IJSObjectReference>("import", ModulePath);
			return await _module.InvokeAsync<T>(identifier, args);
		}
		catch (Exception ex) when (MokaJsInterop.IsCircuitGone(ex))
		{
			return default;
		}
		catch (InvalidOperationException)
		{
			// JS interop attempted during prerendering.
			return default;
		}
	}

	/// <summary>Invokes a module function that returns nothing, with the same guards as <see cref="TryInvokeAsync{T}" />.</summary>
	private async Task TryInvokeVoidAsync(string identifier, params object?[] args)
	{
		if (_disposed && _module is null)
		{
			return;
		}

		try
		{
			_module ??= await JsRuntime.InvokeAsync<IJSObjectReference>("import", ModulePath);
			await _module.InvokeVoidAsync(identifier, args);
		}
		catch (Exception ex) when (MokaJsInterop.IsCircuitGone(ex))
		{
		}
		catch (InvalidOperationException)
		{
			// JS interop attempted during prerendering.
		}
	}

	/// <summary>Invokes a function of Core's moka-popup.js, with the same guards as <see cref="TryInvokeVoidAsync" />.</summary>
	private async Task TryInvokePopupAsync(string identifier, params object?[] args)
	{
		if (_disposed && _popupModule is null)
		{
			return;
		}

		try
		{
			_popupModule ??= await JsRuntime.InvokeAsync<IJSObjectReference>("import", PopupModulePath);
			await _popupModule.InvokeVoidAsync(identifier, args);
		}
		catch (Exception ex) when (MokaJsInterop.IsCircuitGone(ex))
		{
		}
		catch (InvalidOperationException)
		{
			// JS interop attempted during prerendering.
		}
	}

	#endregion

	#region Interop models

	/// <summary>One rendered row: either a divider or an item with its keyboard-focus index.</summary>
	private sealed record MenuEntry(bool IsDivider, MokaContextMenuItem? Item, int ActionIndex);

	/// <summary>The focused element's box, as returned by <c>measureFocusedElement</c>.</summary>
	private sealed class FocusBox
	{
		public double Left { get; set; }

		public double Top { get; set; }

		public double Bottom { get; set; }
	}

	/// <summary>Menu rectangle plus viewport size, as returned by <c>measureMenu</c>.</summary>
	internal sealed class MenuMetrics
	{
		/// <summary>Distance from the left of the viewport.</summary>
		public double Left { get; set; }

		/// <summary>Distance from the top of the viewport.</summary>
		public double Top { get; set; }

		/// <summary>Measured menu width.</summary>
		public double Width { get; set; }

		/// <summary>Measured menu height.</summary>
		public double Height { get; set; }

		/// <summary>Viewport width.</summary>
		public double ViewportWidth { get; set; }

		/// <summary>Viewport height.</summary>
		public double ViewportHeight { get; set; }
	}

	/// <summary>Parent menu edges and the anchored row's top, as returned by <c>measureItemAnchor</c>.</summary>
	internal sealed class ItemAnchor
	{
		/// <summary>Left edge of the parent menu.</summary>
		public double MenuLeft { get; set; }

		/// <summary>Right edge of the parent menu.</summary>
		public double MenuRight { get; set; }

		/// <summary>Top edge of the anchored item row.</summary>
		public double ItemTop { get; set; }
	}

	/// <summary>A clamped viewport coordinate, as returned by <c>constrainToViewport</c>.</summary>
	internal sealed class Point
	{
		/// <summary>Clamped horizontal position.</summary>
		public double X { get; set; }

		/// <summary>Clamped vertical position.</summary>
		public double Y { get; set; }
	}

	#endregion
}
