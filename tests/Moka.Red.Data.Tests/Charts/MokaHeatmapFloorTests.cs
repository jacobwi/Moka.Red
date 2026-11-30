using System.Globalization;
using AngleSharp.Dom;
using Bunit;
using Moka.Red.Data.Chart;
using Moka.Red.Data.Heatmap;

namespace Moka.Red.Data.Tests.Charts;

// Where the ramp starts: values in a narrow band, such as disk temperatures, spread over every step rather than crowding
// the deepest, and the key, the tooltip, the table and the labels all read the same steps.
public sealed class MokaHeatmapFloorTests : BunitContext
{
	private static readonly IReadOnlyList<IReadOnlyList<double>> Disks = [[28d, 33, 37, 45]];

	private static readonly DateTime Friday = new(2026, 3, 6);

	public MokaHeatmapFloorTests()
	{
		CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
		CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
	}

	[Fact]
	public void WithoutAFloor_ANarrowBandCrowdsTheDeepestSteps()
	{
		IRenderedComponent<MokaHeatmap> cut = Render<MokaHeatmap>(p => Grid(p, Disks).Add(x => x.MaxGridValue, 50d));

		Assert.Equal(["s3", "s4", "s4", "s5"], Steps(cut));
	}

	[Fact]
	public void MinGridValue_SpreadsANarrowBandOverEveryStep()
	{
		IRenderedComponent<MokaHeatmap> cut = Render<MokaHeatmap>(p => Grid(p, Disks)
			.Add(x => x.MaxGridValue, 50d)
			.Add(x => x.MinGridValue, 25d));

		Assert.Equal(["s1", "s2", "s3", "s4"], Steps(cut));
	}

	[Fact]
	public void WithAFloor_EveryKnownValueTakesAStep_TheLightestAtOrBelowIt()
	{
		IRenderedComponent<MokaHeatmap> cut = Render<MokaHeatmap>(p => Grid(p, [[25d, 10, 0, -5, double.NaN, 60]])
			.Add(x => x.MaxGridValue, 50d)
			.Add(x => x.MinGridValue, 25d));

		Assert.Equal(["s1", "s1", "s1", "s1", "unknown", "s5"], Steps(cut));
	}

	[Fact]
	public void WithAFloor_TheAccentRampSpreadsToo()
	{
		IRenderedComponent<MokaHeatmap> cut = Render<MokaHeatmap>(p => Grid(p, Disks)
			.Add(x => x.Ramp, MokaHeatmapRamp.Accent)
			.Add(x => x.MaxGridValue, 45d)
			.Add(x => x.MinGridValue, 25d));

		Assert.Equal(["l1", "l2", "l3", "l4"], Steps(cut));
	}

	[Fact]
	public void WithoutAMaxAboveTheFloor_TheGridsLargestValueTopsTheRamp()
	{
		IRenderedComponent<MokaHeatmap> cut = Render<MokaHeatmap>(p => Grid(p, Disks)
			.Add(x => x.MaxGridValue, 20d)
			.Add(x => x.MinGridValue, 25d));

		Assert.Equal(["s1", "s2", "s3", "s5"], Steps(cut));
	}

	[Fact]
	public void AFloorAtOrAboveEveryValue_PutsThemAllOnTheLightestStep()
	{
		IRenderedComponent<MokaHeatmap> cut = Render<MokaHeatmap>(p => Grid(p, [[10d, 15]]).Add(x => x.MinGridValue, 20d));

		Assert.Equal(["s1", "s1"], Steps(cut));
	}

	[Fact]
	public void ANegativeFloor_SpreadsValuesBelowZero()
	{
		IRenderedComponent<MokaHeatmap> cut = Render<MokaHeatmap>(p => Grid(p, [[-20d, -10, 0, 10]])
			.Add(x => x.MinGridValue, -20d)
			.Add(x => x.MaxGridValue, 10d));

		Assert.Equal(["s1", "s2", "s4", "s5"], Steps(cut));
	}

	[Fact]
	public void TheKey_ShowsTheStepsTheCellsTake()
	{
		IRenderedComponent<MokaHeatmap> cut = Render<MokaHeatmap>(p => Grid(p, Disks)
			.Add(x => x.MaxGridValue, 50d)
			.Add(x => x.MinGridValue, 25d)
			.Add(x => x.ShowScale, true));

		string[] key = [.. cut.Find(".moka-heatmap__scale").QuerySelectorAll(".moka-heatmap-cell").Select(Step)];
		Assert.Equal(["s1", "s2", "s3", "s4", "s5"], key);
		Assert.All(Steps(cut), step => Assert.Contains(step, key));
	}

	[Fact]
	public void TheTooltip_KeysTheValueByTheStepTheFloorGaveIt()
	{
		this.InteractiveFrame();
		IRenderedComponent<MokaHeatmap> cut = Render<MokaHeatmap>(p => Grid(p, Disks)
			.Add(x => x.MaxGridValue, 50d)
			.Add(x => x.MinGridValue, 25d)
			.Add(x => x.Tooltip, MokaChartTooltip.Auto));

		cut.InvokeAsync(() => cut.Instance.OnActive(0, -1, 0, false));

		Assert.Equal("28", cut.Find(".moka-chart-tip__value").TextContent);
		Assert.Contains("--moka-chart-seq-1", cut.Find(".moka-chart-tip__key").GetAttribute("style"), StringComparison.Ordinal);
		Assert.Equal("s1", Step(cut.FindAll(".moka-heatmap__matrix .moka-heatmap-cell")[0]));
	}

	[Fact]
	public void TheTableAndTheLabels_ShowTheValues_AndLabelledCellsTakeTheSameSteps()
	{
		this.StaticFrame();
		IRenderedComponent<MokaHeatmap> cut = Render<MokaHeatmap>(p => Grid(p, Disks)
			.Add(x => x.MaxGridValue, 50d)
			.Add(x => x.MinGridValue, 25d)
			.Add(x => x.Title, "Disks")
			.Add(x => x.CellLabel, (_, column, value) => $"sd{(char)('a' + column)} {value:0}"));

		ChartTableModel table = cut.Instance.TableModel!;
		Assert.Equal(["28", "33", "37", "45"], Enumerable.Range(0, 4).Select(row => table.Raw(row, 2)));
		Assert.Equal(["sda 28", "sdb 33", "sdc 37", "sdd 45"], Enumerable.Range(0, 4).Select(row => table.Raw(row, 3)));
		IReadOnlyList<IElement> cells = cut.FindAll(".moka-heatmap__matrix .moka-heatmap-cell");
		Assert.Equal(["s1", "s2", "s3", "s4"], cells.Select(Step));
		Assert.Equal("sda 28", cells[0].TextContent.Trim());
	}

	[Fact]
	public void AChangedFloor_DrawsTheCellsAgain()
	{
		IRenderedComponent<MokaHeatmap> cut = Render<MokaHeatmap>(p => Grid(p, Disks).Add(x => x.MaxGridValue, 50d));

		cut.Render(p => p.Add(x => x.MinGridValue, 25d));

		Assert.Equal(["s1", "s2", "s3", "s4"], Steps(cut));
	}

	[Fact]
	public void MinValue_SpreadsACalendarsNarrowBand_AndADayWithNothingStaysEmpty()
	{
		IRenderedComponent<MokaHeatmap> cut = Render<MokaHeatmap>(p => Calendar(p).Add(x => x.MinValue, 40));

		Assert.Equal(["s0", "s1", "s2", "s3", "s5"], Days(cut));
	}

	[Theory]
	[InlineData(null)]
	[InlineData(0)]
	[InlineData(-3)]
	public void MinValue_ZeroOrLess_StartsTheRampAtZero(int? floor)
	{
		IRenderedComponent<MokaHeatmap> cut = Render<MokaHeatmap>(p => Calendar(p).Add(x => x.MinValue, floor));

		Assert.Equal(["s0", "s4", "s4", "s5", "s5"], Days(cut));
	}

	private static ComponentParameterCollectionBuilder<MokaHeatmap> Grid(ComponentParameterCollectionBuilder<MokaHeatmap> p,
		IReadOnlyList<IReadOnlyList<double>> values) => p
		.Add(x => x.Layout, MokaHeatmapLayout.Grid)
		.Add(x => x.GridValues, values);

	// Monday to Friday of one week: nothing, then 40, 45, 50 and 60 builds.
	private static ComponentParameterCollectionBuilder<MokaHeatmap> Calendar(ComponentParameterCollectionBuilder<MokaHeatmap> p) => p
		.Add(x => x.Ramp, MokaHeatmapRamp.Steps)
		.Add(x => x.Weeks, 1)
		.Add(x => x.EndDate, Friday)
		.Add(x => x.MaxValue, 60)
		.Add(x => x.Data, new Dictionary<DateTime, int>
		{
			[Friday.AddDays(-4)] = 0, [Friday.AddDays(-3)] = 40, [Friday.AddDays(-2)] = 45, [Friday.AddDays(-1)] = 50, [Friday] = 60
		});

	private static IEnumerable<string> Steps(IRenderedComponent<MokaHeatmap> cut) =>
		cut.FindAll(".moka-heatmap__matrix .moka-heatmap-cell").Select(Step);

	private static IEnumerable<string> Days(IRenderedComponent<MokaHeatmap> cut) =>
		cut.FindAll(".moka-heatmap-grid .moka-heatmap-cell").Where(c => !c.ClassList.Contains("moka-heatmap-cell--future")).Select(Step);

	private static string Step(IElement cell) =>
		cell.ClassList.First(name => name.StartsWith("moka-heatmap-cell--", StringComparison.Ordinal))["moka-heatmap-cell--".Length..];
}
