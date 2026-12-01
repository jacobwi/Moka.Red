using System.Globalization;
using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Moka.Red.Data.Chart;
using Moka.Red.Data.Heatmap;
using Moka.Red.Tests.Shared;

namespace Moka.Red.Data.Tests.Charts;

// A heatmap only colored its cells, so a map of drive bays with each drive's name and temperature had to be a grid of the
// app's own. CellLabel writes text in each grid cell, CellTemplate draws anything there, and LabelInk picks the ink.
public sealed class MokaHeatmapLabelTests : BunitContext
{
	private const string Css = "MokaHeatmap.razor.css";

	private static readonly IReadOnlyList<IReadOnlyList<double>> Bays =
	[
		[31d, 34, double.NaN],
		[29d, 52, 40]
	];

	private static readonly string[] Drives = ["sda", "sdb", "sdc", "sdd", "sde", "sdf"];

	public MokaHeatmapLabelTests()
	{
		CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
		CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
	}

	private static ComponentParameterCollectionBuilder<MokaHeatmap> Grid(ComponentParameterCollectionBuilder<MokaHeatmap> p) => p
		.Add(x => x.Layout, MokaHeatmapLayout.Grid)
		.Add(x => x.GridValues, Bays);

	private static string? DriveLabel(int row, int column, double value) =>
		double.IsFinite(value) ? $"{Drives[row * 3 + column]} {value}°" : null;

	[Fact]
	public void WithoutLabels_TheCellsStayEmpty_AndTheGridCarriesNoLabelClasses()
	{
		IRenderedComponent<MokaHeatmap> cut = Render<MokaHeatmap>(p => Grid(p));

		Assert.All(cut.FindAll(".moka-heatmap-cell"), cell => Assert.Equal(0, cell.ChildElementCount));
		Assert.DoesNotContain(cut.Find(".moka-heatmap").ClassList, name => name.StartsWith("moka-heatmap--labels", StringComparison.Ordinal)
		                                                                     || name.StartsWith("moka-heatmap--ink", StringComparison.Ordinal));
		Assert.DoesNotContain("--_hm-cell", cut.Find(".moka-heatmap").GetAttribute("style") ?? string.Empty, StringComparison.Ordinal);
	}

	[Fact]
	public void CellLabel_WritesTextInEachCell_AndANullAnswerLeavesItBare()
	{
		List<double> asked = [];
		IRenderedComponent<MokaHeatmap> cut = Render<MokaHeatmap>(p => Grid(p).Add(x => x.CellLabel, (row, column, value) =>
		{
			asked.Add(value);
			return DriveLabel(row, column, value);
		}));

		IReadOnlyList<IElement> cells = cut.FindAll(".moka-heatmap-cell");
		Assert.Equal("sda 31°", cells[0].QuerySelector(".moka-heatmap__label")!.TextContent);
		Assert.Equal("sde 52°", cells[4].QuerySelector(".moka-heatmap__label")!.TextContent);
		Assert.Equal(0, cells[2].ChildElementCount);
		Assert.Contains(asked, double.IsNaN);
		Assert.NotNull(cells[1].GetAttribute("title"));
	}

	[Fact]
	public void CellTemplate_WinsOverCellLabel_AndIsGivenTheCell()
	{
		List<MokaHeatmapCellContext> given = [];
		RenderFragment<MokaHeatmapCellContext> template = cell => builder =>
		{
			given.Add(cell);
			builder.OpenElement(0, "b");
			builder.AddContent(1, $"{cell.Row}/{cell.Column}:{cell.ValueText}:{cell.Label}");
			builder.CloseElement();
		};

		IRenderedComponent<MokaHeatmap> cut = Render<MokaHeatmap>(p => Grid(p)
			.Add(x => x.CellLabel, DriveLabel)
			.Add(x => x.CellTemplate, template));

		IReadOnlyList<IElement> cells = cut.FindAll(".moka-heatmap-cell");
		Assert.Equal("0/0:31:sda 31°", cells[0].QuerySelector(".moka-heatmap__label > b")!.TextContent);
		Assert.Equal("0/2:No data:", cells[2].QuerySelector(".moka-heatmap__label > b")!.TextContent);
		MokaHeatmapCellContext unknown = given.Single(cell => cell is { Row: 0, Column: 2 });
		Assert.False(unknown.IsKnown);
		Assert.True(given.Single(cell => cell is { Row: 1, Column: 1 }).IsKnown);
	}

	[Theory]
	[InlineData(MokaHeatmapLabelInk.Auto, "moka-heatmap--ink-auto")]
	[InlineData(MokaHeatmapLabelInk.Halo, "moka-heatmap--ink-halo")]
	[InlineData(MokaHeatmapLabelInk.Light, "moka-heatmap--ink-light")]
	[InlineData(MokaHeatmapLabelInk.Dark, "moka-heatmap--ink-dark")]
	public void LabelInk_PutsItsClassOnTheGrid(MokaHeatmapLabelInk ink, string expected)
	{
		IRenderedComponent<MokaHeatmap> cut = Render<MokaHeatmap>(p => Grid(p)
			.Add(x => x.CellLabel, DriveLabel)
			.Add(x => x.LabelInk, ink));

		IElement grid = cut.Find(".moka-heatmap");
		Assert.Contains("moka-heatmap--labels", grid.ClassList);
		Assert.Contains(expected, grid.ClassList);
		Assert.Single(grid.ClassList, name => name.StartsWith("moka-heatmap--ink-", StringComparison.Ordinal));
	}

	[Fact]
	public void LabelledCells_AreLarger_UnlessCellSizeOrFillSaySo()
	{
		IRenderedComponent<MokaHeatmap> plain = Render<MokaHeatmap>(p => Grid(p).Add(x => x.CellLabel, DriveLabel));
		IRenderedComponent<MokaHeatmap> sized = Render<MokaHeatmap>(p => Grid(p).Add(x => x.CellLabel, DriveLabel).Add(x => x.CellSize, "3rem"));
		IRenderedComponent<MokaHeatmap> filled = Render<MokaHeatmap>(p => Grid(p).Add(x => x.CellLabel, DriveLabel).Add(x => x.Fill, true));

		Assert.Contains("--_hm-cell-max: 4rem; --_hm-cell-min: 2.5rem", plain.Find(".moka-heatmap").GetAttribute("style"), StringComparison.Ordinal);
		Assert.Contains("--_hm-cell-max: 3rem; --_hm-cell-min: min(2.5rem, 3rem)", sized.Find(".moka-heatmap").GetAttribute("style"), StringComparison.Ordinal);
		Assert.Contains("--_hm-cell-max: 1fr; --_hm-cell-min: 2.5rem", filled.Find(".moka-heatmap").GetAttribute("style"), StringComparison.Ordinal);
	}

	[Fact]
	public void ALabelledGrid_WiderThanTall_ScrollsRatherThanTurning()
	{
		IReadOnlyList<IReadOnlyList<double>> wide = [[.. Enumerable.Range(0, 24).Select(hour => (double)hour)]];

		IRenderedComponent<MokaHeatmap> bare = Render<MokaHeatmap>(p => p.Add(x => x.Layout, MokaHeatmapLayout.Grid).Add(x => x.GridValues, wide));
		IRenderedComponent<MokaHeatmap> labelled = Render<MokaHeatmap>(p => p
			.Add(x => x.Layout, MokaHeatmapLayout.Grid)
			.Add(x => x.GridValues, wide)
			.Add(x => x.CellLabel, (_, column, _) => column.ToString(CultureInfo.InvariantCulture)));

		Assert.Contains(bare.Find(".moka-heatmap").ClassList, name => name.StartsWith("moka-heatmap--flip-", StringComparison.Ordinal));
		Assert.DoesNotContain(labelled.Find(".moka-heatmap").ClassList, name => name.StartsWith("moka-heatmap--flip-", StringComparison.Ordinal));
	}

	[Fact]
	public void TheCalendar_HoldsNoLabels()
	{
		IRenderedComponent<MokaHeatmap> cut = Render<MokaHeatmap>(p => p
			.Add(x => x.Data, new Dictionary<DateTime, int> { [new DateTime(2026, 3, 4)] = 3 })
			.Add(x => x.EndDate, new DateTime(2026, 3, 4))
			.Add(x => x.Weeks, 2)
			.Add(x => x.CellLabel, (_, _, _) => "x"));

		Assert.Empty(cut.FindAll(".moka-heatmap__label"));
		Assert.DoesNotContain("moka-heatmap--labels", cut.Find(".moka-heatmap").ClassList);
	}

	[Fact]
	public void InTheFrame_LabelledCellsKeepTheirPlace_AndTheTableListsTheLabels()
	{
		this.StaticFrame();

		IRenderedComponent<MokaHeatmap> cut = Render<MokaHeatmap>(p => Grid(p)
			.Add(x => x.Title, "Bays")
			.Add(x => x.CellLabel, DriveLabel));

		IReadOnlyList<IElement> cells = cut.FindAll(".moka-heatmap__view .moka-heatmap-cell");
		Assert.Equal("4", cells[4].GetAttribute("data-i"));
		Assert.Equal("sde 52°", cells[4].QuerySelector(".moka-heatmap__label")!.TextContent);
		Assert.Contains("moka-heatmap--labels", cut.Find(".moka-heatmap__view").ClassList);
		ChartTableModel table = cut.Instance.TableModel!;
		Assert.Equal(["Row", "Column", "Value", "Label"], table.Headers);
		Assert.Equal("sde 52°", table.Display(4, 3));
		Assert.Equal(string.Empty, table.Raw(2, 3));
	}

	[Fact]
	public void InTheFrame_ATemplateHandedOverAgain_DrawsTheCellsAgain()
	{
		this.StaticFrame();
		string word = "first";
		RenderFragment<MokaHeatmapCellContext> Template() => cell => builder => builder.AddContent(0, word);

		IRenderedComponent<MokaHeatmap> cut = Render<MokaHeatmap>(p => Grid(p)
			.Add(x => x.Title, "Bays")
			.Add(x => x.CellTemplate, Template()));
		Assert.Equal("first", cut.Find(".moka-heatmap__label").TextContent);

		word = "second";
		cut.Render(p => p.Add(x => x.CellTemplate, Template()));

		Assert.Equal("second", cut.Find(".moka-heatmap__label").TextContent);
	}

	[Fact]
	public void AutoInk_IsBlackOrWhiteByTheColorTheCellShows_WithAHaloElsewhere()
	{
		string css = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Css", Css));

		Assert.Contains(
			"lab(from color(from var(--_hm-fill, var(--moka-color-surface)) xyz-d65 calc(y * 0.9505) y calc(y * 1.0891))\n\t\t\tclamp(0, (49.4 - (l * alpha + var(--_hm-under-l) * (1 - alpha))) * 1000, 100) 0 0 / 1)",
			css.ReplaceLineEndings("\n"), StringComparison.Ordinal);
		Assert.Equal("var(--moka-color-on-surface)", ScopedCss.Declarations(Css, ".moka-heatmap--ink-halo .moka-heatmap-cell")["color"]);
		Assert.Equal("white", ScopedCss.Declarations(Css, ".moka-heatmap--ink-light .moka-heatmap-cell")["color"]);
		Assert.Equal("black", ScopedCss.Declarations(Css, ".moka-heatmap--ink-dark .moka-heatmap-cell")["color"]);
		Assert.Equal("12", ScopedCss.Declarations(Css, ".moka-dark .moka-heatmap--labels")["--_hm-under-l"]);
	}
}
