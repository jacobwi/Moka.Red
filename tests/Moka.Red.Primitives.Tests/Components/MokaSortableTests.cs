using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Moka.Red.Primitives.Sortable;
using Moka.Red.Tests.Shared;

namespace Moka.Red.Primitives.Tests.Components;

// Blazor only checks @key values against the previous render, so a repeated key passed the first
// render and threw on the next one. The list also moves from the keyboard: its script picks an item up, moves a bar and
// reports only the drop, which lands in Move.
public class MokaSortableTests : BunitContext
{
	private const string Module = "./_content/Moka.Red.Primitives/Sortable/MokaSortable.razor.js";
	private const string Css = "MokaSortable.razor.css";

	private readonly BunitJSModuleInterop _module;
	private readonly List<(int OldIndex, int NewIndex)> _moves = [];

	public MokaSortableTests()
	{
		JSInterop.Mode = JSRuntimeMode.Loose;
		_module = JSInterop.SetupModule(Module);
		_module.Mode = JSRuntimeMode.Loose;
	}

	[Fact]
	public void EqualItems_WithoutAnItemKey_SurviveARerender()
	{
		List<string> items = ["alpha", "alpha", "beta"];

		IRenderedComponent<MokaSortable<string>> cut = Render<MokaSortable<string>>(p => p
			.Add(x => x.Items, items));
		cut.Render();

		Assert.Equal(["alpha", "alpha", "beta"],
			cut.FindAll(".moka-sortable-item__text").Select(e => e.TextContent));
	}

	[Fact]
	public void ARepeatedItemKey_SurvivesARerender()
	{
		List<string> items = ["one", "two", "three"];

		IRenderedComponent<MokaSortable<string>> cut = Render<MokaSortable<string>>(p => p
			.Add(x => x.Items, items)
			.Add(x => x.ItemKey, item => item.Length));
		cut.Render();

		Assert.Equal(3, cut.FindAll(".moka-sortable-item").Count);
	}

	// Items with a unique key must still move with their DOM and components rather than be rebuilt
	// in place.
	[Fact]
	public void UniqueKeys_StillMoveTheirItems()
	{
		List<string> items = ["a", "b", "c"];

		IRenderedComponent<MokaSortable<string>> cut = Render<MokaSortable<string>>(p => p
			.Add(x => x.Items, items)
			.Add(x => x.ItemTemplate, item => builder =>
			{
				builder.OpenComponent<Probe>(0);
				builder.AddAttribute(1, nameof(Probe.Value), item);
				builder.CloseComponent();
			}));
		Probe c = cut.FindComponents<Probe>()[2].Instance;

		items.Reverse();
		cut.Render();

		Probe first = cut.FindComponents<Probe>()[0].Instance;
		Assert.Same(c, first);
		Assert.Equal("c", first.Value);
	}

	// Every item is a tab stop that says how to move it, through a description kept out of the list's own items.
	[Fact]
	public void Items_AreTabStopsInAList_DescribedByTheInstructions()
	{
		IRenderedComponent<MokaSortable<string>> cut = Sortable(["Disks", "Files", "Tasks"]);

		Assert.Equal("list", cut.Find(".moka-sortable").GetAttribute("role"));
		IElement hint = cut.Find(".moka-sortable > span[hidden]");
		Assert.Equal(MokaSortableText.Default.Instructions, hint.TextContent);
		Assert.All(cut.FindAll(".moka-sortable-item"), item =>
		{
			Assert.Equal("listitem", item.GetAttribute("role"));
			Assert.Equal("0", item.GetAttribute("tabindex"));
			Assert.Equal(hint.Id, item.GetAttribute("aria-describedby"));
		});
	}

	[Fact]
	public void ADisabledItem_IsLeftOutOfTheTabOrder()
	{
		IRenderedComponent<MokaSortable<string>> cut = Render<MokaSortable<string>>(p => p
			.Add(x => x.Items, new List<string> { "Disks", "Files" })
			.Add(x => x.IsItemDisabled, item => item == "Files"));

		IElement files = cut.FindAll(".moka-sortable-item")[1];
		Assert.False(files.HasAttribute("tabindex"));
		Assert.False(files.HasAttribute("aria-describedby"));
		Assert.Equal("true", files.GetAttribute("data-disabled"));
	}

	[Fact]
	public void ItemLabel_NamesTheItem()
	{
		IRenderedComponent<MokaSortable<string>> cut = Render<MokaSortable<string>>(p => p
			.Add(x => x.Items, new List<string> { "disk-1" })
			.Add(x => x.ItemLabel, item => $"Disk {item[^1]}"));

		Assert.Equal("Disk 1", cut.Find(".moka-sortable-item").GetAttribute("aria-label"));
	}

	// The grip is 14 px; moka-hit-target centres a 24 px hit area on it without moving anything.
	[Fact]
	public void TheHandle_HasATwentyFourPixelHitArea()
	{
		IRenderedComponent<MokaSortable<string>> cut = Render<MokaSortable<string>>(p => p
			.Add(x => x.Items, new List<string> { "Disks", "Files" })
			.Add(x => x.DragHandle, true));

		Assert.All(cut.FindAll(".moka-sortable-handle"), handle =>
		{
			Assert.Contains("moka-hit-target", handle.ClassList);
			Assert.Equal("true", handle.GetAttribute("aria-hidden"));
		});
		Assert.DoesNotContain("position", ScopedCss.Declarations(Css, ".moka-sortable-handle").Keys);
	}

	[Fact]
	public void BindsTheScriptOnce_WithItsOptionsAndWords()
	{
		IRenderedComponent<MokaSortable<string>> cut = Render<MokaSortable<string>>(p => p
			.Add(x => x.Items, new List<string> { "Disks", "Files" })
			.Add(x => x.Horizontal, true)
			.Add(x => x.Text, new MokaSortableText { Dropped = "Placed {item}." }));
		cut.Render();

		JSRuntimeInvocation bind = Assert.Single(_module.Invocations, i => i.Identifier == "bindSortable");
		Assert.IsType<ElementReference>(bind.Arguments[0]);
		Assert.IsType<DotNetObjectReference<MokaSortable<string>>>(bind.Arguments[1]);
		Dictionary<string, object?> options = Assert.IsType<Dictionary<string, object?>>(bind.Arguments[2]);
		Assert.Equal(true, options["horizontal"]);
		Assert.Equal(false, options["dragHandle"]);
		Assert.Equal("Placed {item}.", options["dropped"]);
		Assert.Equal(MokaSortableText.Default.PickedUp, options["pickedUp"]);
	}

	// A new copy of the same words is the same binding; another orientation needs a new one.
	[Fact]
	public void ChangingTheOrientation_BindsAgain_ButEqualWordsDoNot()
	{
		IRenderedComponent<MokaSortable<string>> cut = Sortable(["Disks", "Files"]);

		cut.Render(p => p.Add(x => x.Text, new MokaSortableText()));
		Assert.Single(_module.Invocations, i => i.Identifier == "bindSortable");

		cut.Render(p => p.Add(x => x.Horizontal, true));
		Assert.Single(_module.Invocations, i => i.Identifier == "unbindSortable");
		Assert.Equal(2, _module.Invocations.Count(i => i.Identifier == "bindSortable"));
	}

	[Fact]
	public void ADisabledList_LoadsNoScript_AndTakesNoFocus()
	{
		IRenderedComponent<MokaSortable<string>> cut = Render<MokaSortable<string>>(p => p
			.Add(x => x.Items, new List<string> { "Disks", "Files" })
			.Add(x => x.Disabled, true));

		Assert.Empty(_module.Invocations);
		Assert.Empty(cut.FindAll(".moka-sortable > span[hidden]"));
		Assert.All(cut.FindAll(".moka-sortable-item"), item => Assert.False(item.HasAttribute("tabindex")));
	}

	[Fact]
	public void Disabling_UnbindsTheScript()
	{
		IRenderedComponent<MokaSortable<string>> cut = Sortable(["Disks", "Files"]);

		cut.Render(p => p.Add(x => x.Disabled, true));

		Assert.Single(_module.Invocations, i => i.Identifier == "unbindSortable");
	}

	[Fact]
	public async Task AKeyboardDrop_MovesTheItem_ReportsItOnce_AndSendsFocusToItsNewPlace()
	{
		List<string> items = ["Disks", "Files", "Tasks", "Users"];
		IRenderedComponent<MokaSortable<string>> cut = Sortable(items);

		await cut.InvokeAsync(() => cut.Instance.Move(1, 3, true));

		Assert.Equal(["Disks", "Tasks", "Users", "Files"], items);
		cut.WaitForAssertion(() => Assert.Equal((1, 3), Assert.Single(_moves)));
		Assert.Equal(["Disks", "Tasks", "Users", "Files"], cut.FindAll(".moka-sortable-item__text").Select(e => e.TextContent));
		cut.WaitForAssertion(() =>
		{
			JSRuntimeInvocation focus = Assert.Single(_module.Invocations, i => i.Identifier == "focusItem");
			Assert.Equal(3, focus.Arguments[1]);
		});
	}

	[Fact]
	public async Task APointerDrop_MovesTheItem_AndLeavesFocusAlone()
	{
		List<string> items = ["Disks", "Files", "Tasks"];
		IRenderedComponent<MokaSortable<string>> cut = Sortable(items);

		await cut.InvokeAsync(() => cut.Instance.OnSortEnd(2, 0));

		Assert.Equal(["Tasks", "Disks", "Files"], items);
		cut.WaitForAssertion(() => Assert.Equal((2, 0), Assert.Single(_moves)));
		Assert.DoesNotContain(_module.Invocations, i => i.Identifier == "focusItem");
	}

	[Theory]
	[InlineData(1, 1)]
	[InlineData(-1, 0)]
	[InlineData(0, 3)]
	[InlineData(3, 0)]
	public async Task ADropThatNamesNoMove_IsIgnored(int oldIndex, int newIndex)
	{
		List<string> items = ["Disks", "Files", "Tasks"];
		IRenderedComponent<MokaSortable<string>> cut = Sortable(items);

		await cut.InvokeAsync(() => cut.Instance.Move(oldIndex, newIndex, true));

		Assert.Equal(["Disks", "Files", "Tasks"], items);
		Assert.Empty(_moves);
	}

	[Fact]
	public async Task ADisabledItem_DoesNotMove()
	{
		List<string> items = ["Disks", "Files", "Tasks"];
		IRenderedComponent<MokaSortable<string>> cut = Render<MokaSortable<string>>(p => p
			.Add(x => x.Items, items)
			.Add(x => x.IsItemDisabled, item => item == "Files")
			.Add(x => x.OnReorder, ((int OldIndex, int NewIndex) move) => _moves.Add(move)));

		await cut.InvokeAsync(() => cut.Instance.Move(1, 0, true));

		Assert.Equal(["Disks", "Files", "Tasks"], items);
		Assert.Empty(_moves);
	}

	[Fact]
	public void TheFocusRing_AndThePickedItem_AreDrawn()
	{
		Assert.Equal("var(--moka-focus-ring)", ScopedCss.Declarations(Css, ".moka-sortable-item:focus-visible")["box-shadow"]);
		Assert.Contains("var(--moka-focus-ring)", ScopedCss.Declarations(Css, ".moka-sortable-item[data-moka-picked]")["box-shadow"],
			StringComparison.Ordinal);
	}

	private IRenderedComponent<MokaSortable<string>> Sortable(List<string> items) =>
		Render<MokaSortable<string>>(p => p
			.Add(x => x.Items, items)
			.Add(x => x.OnReorder, ((int OldIndex, int NewIndex) move) => _moves.Add(move)));

	private sealed class Probe : ComponentBase
	{
		[Parameter] public string? Value { get; set; }
	}
}
