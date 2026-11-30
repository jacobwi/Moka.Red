using AngleSharp.Dom;
using Bunit;
using Moka.Red.Forms.SchedulePicker;
using Moka.Red.Tests.Shared;

namespace Moka.Red.Forms.Tests.Components;

// A whole day of hourly rows drew the grid about 700 px tall, taller than a dialog has room for, and nothing let it
// shrink or scroll.
public class MokaSchedulePickerLayoutTests : BunitContext
{
	private const string Stylesheet = "MokaSchedulePicker.razor.css";

	[Fact]
	public void ByDefault_TheGridKeepsItsMarkup()
	{
		IRenderedComponent<MokaSchedulePicker> cut = Render<MokaSchedulePicker>();

		IElement root = cut.Find(".moka-schedule-picker");
		IElement grid = cut.Find(".moka-schedule-picker__grid");
		Assert.False(root.ClassList.Contains("moka-schedule-picker--dense"));
		Assert.False(root.ClassList.Contains("moka-schedule-picker--scrolls"));
		Assert.Equal("moka-schedule-picker__grid", grid.GetAttribute("class"));
		Assert.DoesNotContain("max-height", grid.GetAttribute("style"), StringComparison.Ordinal);
	}

	[Fact]
	public void Dense_MarksTheRoot()
	{
		IRenderedComponent<MokaSchedulePicker> cut = Render<MokaSchedulePicker>(p => p.Add(x => x.Dense, true));

		Assert.True(cut.Find(".moka-schedule-picker").ClassList.Contains("moka-schedule-picker--dense"));
	}

	[Fact]
	public void MaxHeight_CapsTheGridAndLetsItScroll()
	{
		IRenderedComponent<MokaSchedulePicker> cut = Render<MokaSchedulePicker>(p => p.Add(x => x.MaxHeight, "min(60vh, 24rem)"));

		IElement grid = cut.Find(".moka-schedule-picker__grid");
		Assert.True(cut.Find(".moka-schedule-picker").ClassList.Contains("moka-schedule-picker--scrolls"));
		Assert.True(grid.ClassList.Contains("moka-thin-scrollbar"));
		Assert.Contains("max-height: min(60vh, 24rem)", grid.GetAttribute("style"), StringComparison.Ordinal);
	}

	[Fact]
	public void MaxHeight_ABareNumberIsPixels()
	{
		IRenderedComponent<MokaSchedulePicker> cut = Render<MokaSchedulePicker>(p => p.Add(x => x.MaxHeight, "320"));

		Assert.Contains("max-height: 320px", cut.Find(".moka-schedule-picker__grid").GetAttribute("style"), StringComparison.Ordinal);
	}

	[Theory]
	[InlineData("red")]
	[InlineData("10rem; background: red")]
	[InlineData("")]
	public void MaxHeight_ThatIsNotALength_IsIgnored(string value)
	{
		IRenderedComponent<MokaSchedulePicker> cut = Render<MokaSchedulePicker>(p => p.Add(x => x.MaxHeight, value));

		IElement grid = cut.Find(".moka-schedule-picker__grid");
		Assert.False(cut.Find(".moka-schedule-picker").ClassList.Contains("moka-schedule-picker--scrolls"));
		Assert.Equal("moka-schedule-picker__grid", grid.GetAttribute("class"));
		Assert.DoesNotContain("max-height", grid.GetAttribute("style"), StringComparison.Ordinal);
		Assert.DoesNotContain("background", grid.GetAttribute("style"), StringComparison.Ordinal);
	}

	// The drag listens on each slot, so slots scrolled under the pointer join it as they would anywhere else.
	[Fact]
	public void ADragStillSelectsInsideAScrollingGrid()
	{
		List<int> reports = [];
		IRenderedComponent<MokaSchedulePicker> cut = Render<MokaSchedulePicker>(p => p
			.Add(x => x.MaxHeight, "12rem")
			.Add(x => x.Dense, true)
			.Add(x => x.StartHour, 0)
			.Add(x => x.EndHour, 24)
			.Add(x => x.SelectedSlotsChanged, slots => reports.Add(slots.Count)));

		IReadOnlyList<IElement> slots = cut.FindAll(".moka-schedule-picker__slot");
		Assert.Equal(24 * 5, slots.Count);
		slots[0].MouseDown();
		cut.FindAll(".moka-schedule-picker__slot")[5].MouseEnter();
		cut.FindAll(".moka-schedule-picker__slot")[10].MouseEnter();
		cut.Find(".moka-schedule-picker").MouseUp();

		Assert.Equal([1, 2, 3], reports);
	}

	[Fact]
	public void TheStylesheet_KeepsTheDayNamesAtTheTopWhileTheGridScrolls()
	{
		IReadOnlyDictionary<string, string> grid = ScopedCss.Declarations(Stylesheet,
			".moka-schedule-picker--scrolls .moka-schedule-picker__grid");
		IReadOnlyDictionary<string, string> header = ScopedCss.Declarations(Stylesheet,
			".moka-schedule-picker--scrolls .moka-schedule-picker__day-header");
		IReadOnlyDictionary<string, string> corner = ScopedCss.Declarations(Stylesheet,
			".moka-schedule-picker--scrolls .moka-schedule-picker__corner");

		Assert.Equal("hidden auto", grid["overflow"]);
		Assert.Equal("sticky", header["position"]);
		Assert.Equal("0", header["top"]);
		Assert.Equal("sticky", corner["position"]);
		Assert.Equal("0", corner["top"]);
	}

	[Fact]
	public void TheStylesheet_SizesDenseRowsFromTokens()
	{
		IReadOnlyDictionary<string, string> slot = ScopedCss.Declarations(Stylesheet,
			".moka-schedule-picker--dense .moka-schedule-picker__slot");
		IReadOnlyDictionary<string, string> label = ScopedCss.Declarations(Stylesheet,
			".moka-schedule-picker--dense .moka-schedule-picker__time-label");

		Assert.Equal("var(--moka-control-height-xs)", slot["min-height"]);
		Assert.StartsWith("var(--moka-spacing-", label["padding"], StringComparison.Ordinal);
		Assert.Equal("var(--moka-line-height-tight)", label["line-height"]);
	}
}
