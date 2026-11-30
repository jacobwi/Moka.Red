using AngleSharp.Dom;
using AngleSharp.Html.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Moka.Red.Data.Table;
using Moka.Red.Tests.Shared;
using static Moka.Red.Data.Tests.Components.TableKit;

namespace Moka.Red.Data.Tests.Components;

// A table had no way to say a row can't be picked: a parent that dropped a row from the selection made its box flip
// back with no reason. RowSelectable turns rows down everywhere a selection is made, and UnselectableReason says why.
public sealed class MokaTableRowSelectableTests : BunitContext
{
	private const string Css = "MokaTable.razor.css";

	// Grace and Barbara work in Research, and can't be picked.
	private static bool InEngineering(Person person) => person.Team == "Engineering";

	public MokaTableRowSelectableTests() => JSInterop.Mode = JSRuntimeMode.Loose;

	private IRenderedComponent<MokaTable<Person>> RenderTable(
		Action<ComponentParameterCollectionBuilder<MokaTable<Person>>>? extra = null, Func<Person, bool>? selectable = null) =>
		Render<MokaTable<Person>>(p =>
		{
			p.Add(t => t.Items, People);
			p.Add(t => t.Selectable, true);
			p.Add(t => t.RowSelectable, selectable ?? InEngineering);
			p.Add(t => t.ChildContent, DefaultColumns);
			extra?.Invoke(p);
		});

	private static IElement Box(IRenderedComponent<MokaTable<Person>> cut, int row) =>
		DataRows(cut)[row].QuerySelector("input[type=checkbox]")!;

	private static IElement Cell(IRenderedComponent<MokaTable<Person>> cut, int row) =>
		DataRows(cut)[row].QuerySelector("td.moka-table-cell--checkbox")!;

	[Fact]
	public void ARowThatCantBePicked_HasADisabledBox_ThatStaysATabStop()
	{
		IRenderedComponent<MokaTable<Person>> cut = RenderTable();

		IElement off = Box(cut, 1);
		Assert.Equal("true", off.GetAttribute("aria-disabled"));
		Assert.False(off.HasAttribute("disabled"));
		Assert.False(Box(cut, 0).HasAttribute("aria-disabled"));
	}

	[Fact]
	public void TheReason_IsTheBoxsTooltipAndDescription()
	{
		IRenderedComponent<MokaTable<Person>> cut = RenderTable(p => p
			.Add(t => t.UnselectableReason, (Person person) => $"{person.Name} is in {person.Team}."));

		IElement cell = Cell(cut, 1);
		Assert.Equal("Grace is in Research.", Box(cut, 1).GetAttribute("aria-description"));
		Assert.Equal("Grace is in Research.", cell.QuerySelector("[role=tooltip]")!.TextContent.Trim());
		Assert.False(Box(cut, 1).HasAttribute("title"));
		Assert.Null(Cell(cut, 0).QuerySelector("[role=tooltip]"));
	}

	[Fact]
	public void WithoutAReason_ThereIsNoTooltip()
	{
		IRenderedComponent<MokaTable<Person>> cut = RenderTable(p => p.Add(t => t.UnselectableReason, (Person _) => ""));

		Assert.Null(Cell(cut, 1).QuerySelector("[role=tooltip]"));
		Assert.False(Box(cut, 1).HasAttribute("aria-description"));
	}

	[Fact]
	public void Hidden_DrawsNoBox_AndKeepsTheReasonForScreenReaders()
	{
		IRenderedComponent<MokaTable<Person>> cut = RenderTable(p => p
			.Add(t => t.UnselectableBox, MokaUnselectableBox.Hidden)
			.Add(t => t.UnselectableReason, (Person _) => "Busy"));

		Assert.Null(Cell(cut, 1).QuerySelector("input"));
		Assert.Equal("Busy", Cell(cut, 1).QuerySelector(".moka-visually-hidden")!.TextContent);
		Assert.NotNull(Box(cut, 0));
	}

	[Fact]
	public async Task Space_OnARowThatCantBePicked_PicksNothing()
	{
		HashSet<Person>? selected = null;
		IRenderedComponent<MokaTable<Person>> cut = RenderTable(p => p.Add(t => t.SelectedItemsChanged, s => selected = s));

		await cut.InvokeAsync(() => cut.Instance.OnCellKey(1, 0, " "));

		Assert.Null(selected);
		Assert.Empty(cut.FindAll("tbody input[type=checkbox]:checked"));
	}

	[Fact]
	public void SelectAll_PicksOnlyTheRowsThatCanBePicked()
	{
		HashSet<Person>? selected = null;
		IRenderedComponent<MokaTable<Person>> cut = RenderTable(p => p.Add(t => t.SelectedItemsChanged, s => selected = s));

		cut.Find("thead input[type=checkbox]").Change(true);

		Assert.Equal(["Ada", "Alan"], selected!.Select(static person => person.Name).Order());
		Assert.True(((IHtmlInputElement)cut.Find("thead input[type=checkbox]")).IsChecked);
	}

	[Fact]
	public void ARowTheParentPicked_StaysPicked_ThroughSelectAllAndBack()
	{
		HashSet<Person>? selected = null;
		IRenderedComponent<MokaTable<Person>> cut = RenderTable(p => p
			.Add(t => t.SelectedItems, new HashSet<Person> { People[1] })
			.Add(t => t.SelectedItemsChanged, s => selected = s));

		Assert.True(((IHtmlInputElement)Box(cut, 1)).IsChecked);
		cut.Find("thead input[type=checkbox]").Change(true);
		cut.Find("thead input[type=checkbox]").Change(false);

		Assert.Equal(["Grace"], selected!.Select(static person => person.Name));
	}

	[Fact]
	public async Task AShiftRun_PassesByTheRowsThatCantBePicked()
	{
		HashSet<Person>? selected = null;
		IRenderedComponent<MokaTable<Person>> cut = RenderTable(p => p.Add(t => t.SelectedItemsChanged, s => selected = s));

		await cut.InvokeAsync(() => cut.Instance.OnCellKey(0, 0, " "));
		await cut.InvokeAsync(() => cut.Instance.OnCellKey(3, 0, "Shift+ "));

		Assert.Equal(["Ada", "Alan"], selected!.Select(static person => person.Name).Order());
	}

	[Fact]
	public async Task AClickOnARowThatCantBePicked_LeavesTheSelection_AndStillReachesOnRowClick()
	{
		HashSet<Person>? selected = null;
		Person? clicked = null;
		IRenderedComponent<MokaTable<Person>> cut = RenderTable(p => p
			.Add(t => t.SelectOnRowClick, true)
			.Add(t => t.SelectedItemsChanged, s => selected = s)
			.Add(t => t.OnRowClick, (Person person) => clicked = person));

		await DataRows(cut)[0].ClickAsync(new MouseEventArgs());
		await DataRows(cut)[1].ClickAsync(new MouseEventArgs());

		Assert.Equal(["Ada"], selected!.Select(static person => person.Name));
		Assert.Equal("Grace", clicked!.Name);
	}

	[Fact]
	public void TheHeaderBox_IsDisabled_WhileNoRowOnScreenCanBePicked()
	{
		IRenderedComponent<MokaTable<Person>> cut = RenderTable(selectable: static _ => false);

		Assert.True(cut.Find("thead input[type=checkbox]").HasAttribute("disabled"));
	}

	[Fact]
	public void WithoutRowSelectable_EveryRowCanBePicked_AsBefore()
	{
		IRenderedComponent<MokaTable<Person>> cut = Render<MokaTable<Person>>(p => p
			.Add(t => t.Items, People)
			.Add(t => t.Selectable, true)
			.Add(t => t.ChildContent, DefaultColumns));

		Assert.Empty(cut.FindAll("tbody input[aria-disabled]"));
		Assert.False(cut.Find("thead input[type=checkbox]").HasAttribute("disabled"));
	}

	[Fact]
	public void TheBox_SitsInALabel_ThatTheRowsDontDraw()
	{
		IRenderedComponent<MokaTable<Person>> cut = RenderTable();

		Assert.Equal("LABEL", Box(cut, 0).ParentElement!.TagName);
		Assert.Equal("contents", ScopedCss.Declarations(Css, ".moka-table-cell--checkbox ::deep > .moka-table-row-box")["display"]);
	}

	// On a phone the box was 13 px in a 20 px cell, under the 24 px WCAG 2.2 asks of a target.
	[Theory]
	[InlineData(".moka-table-container > .moka-table--phone > tbody > .moka-table-row--phone > .moka-table-cell--checkbox ::deep > .moka-table-row-box")]
	[InlineData(".moka-table-container > .moka-table--list > tbody > .moka-table-row--phone > .moka-table-cell--checkbox ::deep > .moka-table-row-box")]
	public void InTheList_TheBoxsLabel_IsATargetOfTheMinimumSize(string selector)
	{
		IReadOnlyDictionary<string, string> label = ScopedCss.Declarations(Css, selector);

		Assert.Equal("var(--moka-target-min)", label["min-width"]);
		Assert.Equal("var(--moka-target-min)", label["min-height"]);
		Assert.Equal("inline-flex", label["display"]);
	}
}
