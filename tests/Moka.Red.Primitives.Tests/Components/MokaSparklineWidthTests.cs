using Bunit;
using Moka.Red.Primitives.Sparkline;
using Moka.Red.Tests.Shared;

namespace Moka.Red.Primitives.Tests.Components;

// The box's width: a length as Height takes, or the container's whole width, with Size's width kept otherwise.
public class MokaSparklineWidthTests : BunitContext
{
	private const string Css = "MokaSparkline.razor.css";

	private static readonly double[] Values = [3, 7, 4, 8];

	[Fact]
	public void ByDefault_TheSizeSetsTheWidth_AndNothingElseDoes()
	{
		IRenderedComponent<MokaSparkline> cut = Render<MokaSparkline>(p => p.Add(x => x.Values, Values));

		Assert.Equal("moka-sparkline moka-sparkline--md", cut.Find(".moka-sparkline").ClassName);
		Assert.Null(cut.Find(".moka-sparkline").GetAttribute("style"));
		Assert.Equal("7.5rem", ScopedCss.Declarations(Css, ".moka-sparkline--md:not(:where(.moka-fill-width))")["width"]);
		Assert.False(ScopedCss.Declarations(Css, ".moka-sparkline--md").ContainsKey("width"));
	}

	[Theory]
	[InlineData("200px", "width: 200px")]
	[InlineData("24", "width: 24px")]
	[InlineData("100%", "width: 100%")]
	[InlineData("calc(100% - 1rem)", "width: calc(100% - 1rem)")]
	[InlineData("var(--cell-width)", "width: var(--cell-width)")]
	[InlineData("1rem; color: red", null)]
	[InlineData("wide", null)]
	public void Width_SetsTheBox_AsALengthOrALengthExpression(string width, string? expected)
	{
		IRenderedComponent<MokaSparkline> cut = Render<MokaSparkline>(p => p
			.Add(x => x.Values, Values)
			.Add(x => x.Width, width));

		Assert.Equal(expected, cut.Find(".moka-sparkline").GetAttribute("style"));
	}

	[Fact]
	public void WidthAndHeight_BothLandOnTheBox()
	{
		IRenderedComponent<MokaSparkline> cut = Render<MokaSparkline>(p => p
			.Add(x => x.Values, Values)
			.Add(x => x.Width, "300px")
			.Add(x => x.Height, "48px"));

		Assert.Equal("width: 300px; height: 48px", cut.Find(".moka-sparkline").GetAttribute("style"));
	}

	[Fact]
	public void FullWidth_FillsTheContainer_ThroughTheSharedFillUtility()
	{
		IRenderedComponent<MokaSparkline> cut = Render<MokaSparkline>(p => p
			.Add(x => x.Values, Values)
			.Add(x => x.FullWidth, true));

		Assert.Equal("moka-sparkline moka-sparkline--md moka-fill-width", cut.Find(".moka-sparkline").ClassName);
		Assert.Null(cut.Find(".moka-sparkline").GetAttribute("style"));
		Assert.Equal("2.25rem", ScopedCss.Declarations(Css, ".moka-sparkline--md")["height"]);
	}

	[Theory]
	[InlineData("xs", "4rem")]
	[InlineData("sm", "6rem")]
	[InlineData("md", "7.5rem")]
	[InlineData("lg", "12rem")]
	public void EverySizesWidth_GivesWayToFullWidth(string size, string width) =>
		Assert.Equal(width, ScopedCss.Declarations(Css, $".moka-sparkline--{size}:not(:where(.moka-fill-width))")["width"]);

	[Fact]
	public void AWidth_WinsOverFullWidth()
	{
		IRenderedComponent<MokaSparkline> cut = Render<MokaSparkline>(p => p
			.Add(x => x.Values, Values)
			.Add(x => x.FullWidth, true)
			.Add(x => x.Width, "10rem"));

		Assert.Equal("width: 10rem", cut.Find(".moka-sparkline").GetAttribute("style"));
	}
}
