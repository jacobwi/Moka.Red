using Moka.Red.Tests.Shared;

namespace Moka.Red.Data.Tests.Charts;

// A donut's shares sat on every segment in the accent's text color, which only stands out from the accent: white on the
// original dark design's green segment was 1.67:1 and on its grey 2.59:1. They read in the ink a bar's printed value
// uses, and a muted segment's in the text color, as a muted bar's does.
public sealed class DonutShareInkTests
{
	private const string Donut = "MokaDonutChart.razor.css";
	private const string Columns = "MokaChartColumns.razor.css";

	[Fact]
	public void SharesOnSegments_ReadInTheInkOfABarsValue()
	{
		string ink = ScopedCss.Declarations(Columns, ".moka-chart-value--in-hi")["color"];

		Assert.Equal(ink, ScopedCss.Declarations(Donut, ".moka-donutchart-seg-share")["color"]);
		Assert.Equal(ink, ScopedCss.Declarations(Donut, ".moka-donutchart-ringshare text")["fill"]);
	}

	[Fact]
	public void SharesOnAMutedSegment_ReadInTheTextColor()
	{
		Assert.Equal("var(--moka-color-on-surface)", ScopedCss.Declarations(Donut, ".moka-chart-muted > .moka-donutchart-seg-share")["color"]);
		Assert.Equal("var(--moka-color-on-surface)", ScopedCss.Declarations(Donut, ".moka-chart-muted.moka-donutchart-ringshare text")["fill"]);
	}
}
