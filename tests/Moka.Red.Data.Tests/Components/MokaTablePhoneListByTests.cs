using AngleSharp.Dom;
using Bunit;
using Moka.Red.Core.Theming;
using Moka.Red.Data.Table;
using Moka.Red.Tests.Shared;
using static Moka.Red.Data.Tests.Components.TableKit;

namespace Moka.Red.Data.Tests.Components;

// PhoneListBy Container: the same list, switched by the table's own width through a container query on its wrapper.
// The window classes give way to the container ones, so a table never answers both queries.
public class MokaTablePhoneListByTests : BunitContext
{
	private const string Css = "MokaTable.razor.css";

	public MokaTablePhoneListByTests() => JSInterop.Mode = JSRuntimeMode.Loose;

	[Fact]
	public void TheDefault_IsTheWindow()
	{
		IRenderedComponent<MokaTable<Person>> cut = Render(null, null);

		Assert.Equal(MokaTablePhoneListBy.Window, cut.Instance.PhoneListBy);
		Assert.Contains("moka-table-wrapper--phone", cut.Find(".moka-table-wrapper").ClassList);
		Assert.Contains("moka-table--phone", cut.Find("table").ClassList);
		Assert.Empty(cut.FindAll(".moka-table-wrapper--container-phone, .moka-table--container-phone, .moka-fill-width"));
	}

	[Fact]
	public void Container_PutsTheContainerClassesInPlaceOfTheWindowOnes()
	{
		IRenderedComponent<MokaTable<Person>> cut = Render(MokaTablePhoneListBy.Container, null);

		IElement wrapper = cut.Find(".moka-table-wrapper");
		Assert.Contains("moka-table-wrapper--container-phone", wrapper.ClassList);
		Assert.Contains("moka-fill-width", wrapper.ClassList);
		Assert.DoesNotContain("moka-table-wrapper--phone", wrapper.ClassList);
		IElement table = cut.Find("table");
		Assert.Contains("moka-table--container-phone", table.ClassList);
		Assert.DoesNotContain("moka-table--phone", table.ClassList);
		Assert.All(cut.FindAll("tbody > tr"), row => Assert.Contains("moka-table-row--phone", row.ClassList));
	}

	[Fact]
	public void Container_KeepsTheRolesAndSlots()
	{
		IRenderedComponent<MokaTable<Person>> cut = Render(MokaTablePhoneListBy.Container, null);

		Assert.Equal("rowgroup", cut.Find("tbody").GetAttribute("role"));
		Assert.Contains("moka-table-cell--phone-primary", cut.Find("tbody td").ClassList);
	}

	// A table with no slot never turns into a list, so it needs no container and keeps its width from its content.
	[Fact]
	public void Container_OnATableWithNoSlots_AddsNothing()
	{
		IRenderedComponent<MokaTable<Person>> cut = Render<MokaTable<Person>>(p => p
			.Add(t => t.Items, People)
			.Add(t => t.PhoneListBy, MokaTablePhoneListBy.Container)
			.Add(t => t.ChildContent, Columns(Name, Team)));

		Assert.Empty(cut.FindAll("[class*='container-phone'], [class*='container-list'], .moka-fill-width"));
	}

	[Fact]
	public void Container_WithTheListLook_WritesTheContainerList()
	{
		IRenderedComponent<MokaTable<Person>> cut = Render(MokaTablePhoneListBy.Container, MokaTableLook.List);

		IElement table = cut.Find("table");
		Assert.Contains("moka-table--container-list", table.ClassList);
		Assert.Contains("moka-table--container-phone", table.ClassList);
		Assert.DoesNotContain("moka-table--list", table.ClassList);
	}

	[Fact]
	public void Window_WithTheListLook_KeepsTheWindowList()
	{
		IRenderedComponent<MokaTable<Person>> cut = Render(MokaTablePhoneListBy.Window, MokaTableLook.List);

		Assert.Contains("moka-table--list", cut.Find("table").ClassList);
		Assert.Empty(cut.FindAll(".moka-table--container-list"));
	}

	[Fact]
	public void TheWrapper_IsTheQueryContainer() =>
		Assert.Equal("moka-table / inline-size", ScopedCss.Declarations(Css, ".moka-table-wrapper--container-phone")["container"]);

	// What the window list turns off, the container list turns off too: the sticky header, MinWidth and the pins.
	[Fact]
	public void TheContainerList_ReleasesTheHeaderTheMinimumWidthAndThePins()
	{
		Assert.Equal("static", ScopedCss.Declarations(Css, ".moka-table-container > .moka-table--container-phone > thead")["position"]);
		Assert.Equal("0", ScopedCss.Declarations(Css, ".moka-table-container > .moka-table--container-phone")["min-width"]);
		Assert.Equal("0", ScopedCss.Declarations(Css, ".moka-table-container > .moka-table--container-list")["min-width"]);
		Assert.Equal("static", ScopedCss.Declarations(Css, ".moka-table--container-phone > * > tr > .moka-table-cell--pin-start")["position"]);
		Assert.Equal("static", ScopedCss.Declarations(Css, ".moka-table--container-phone > * > tr > .moka-table-cell--pin-end")["position"]);
	}

	private IRenderedComponent<MokaTable<Person>> Render(MokaTablePhoneListBy? by, MokaTableLook? look) =>
		Render<MokaTable<Person>>(p =>
		{
			p.Add(t => t.Items, People)
				.Add(t => t.ChildContent, Columns(Name with { Phone = MokaColumnPhone.Primary }, Team with { Phone = MokaColumnPhone.Trailing }));
			if (by is { } phoneListBy)
			{
				p.Add(t => t.PhoneListBy, phoneListBy);
			}

			if (look is { } tableLook)
			{
				p.Add(t => t.Look, tableLook);
			}
		});
}
