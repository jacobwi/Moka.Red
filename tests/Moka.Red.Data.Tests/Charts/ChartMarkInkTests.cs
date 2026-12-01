using System.Text.RegularExpressions;
using AngleSharp.Dom;
using Bunit;
using Moka.Red.Core.Colors;
using Moka.Red.Core.Theming;
using Moka.Red.Data.Chart;
using Moka.Red.Tests.Shared;

namespace Moka.Red.Data.Tests.Charts;

/// <summary>
///     A value printed inside a bar or on a donut's segment reads in black or white by the lightness of the mark's color
///     (WCAG 1.4.3), as MokaAvatar's own-color initials and MokaHeatmap's Auto labels do. The surface color it read before
///     measured 3.13:1 on the Reference orange and teal and 3.02:1 on the Muted teal.
/// </summary>
public sealed class ChartMarkInkTests : BunitContext
{
	private const string Formula =
		"lab(from color(from var(--moka-chart-color, var(--moka-color-primary)) xyz-d65 calc(y * 0.9505) y calc(y * 1.0891)) clamp(0, (49.4 - l) * 1000, 100) 0 0)";

	private const string Fallback = "var(--moka-chart-surface, var(--moka-color-surface))";

	// CIE lightness where black text and white text have the same WCAG contrast.
	private const double Tie = 49.4;

	private static readonly (string Sheet, string Ink, (string Selector, string Property)[] Uses)[] Sheets =
	[
		("MokaChartColumns.razor.css", "--_mark-ink",
		[
			(".moka-chart-value--in-hi", "color"), (".moka-chart-value--in-lo", "color"), (".moka-chart-mark__label", "color")
		]),
		("MokaDonutChart.razor.css", "--_share-ink",
		[
			(".moka-donutchart-seg-share", "color"), (".moka-donutchart-ringshare text", "fill")
		])
	];

	public ChartMarkInkTests() => this.Static();

	[Fact]
	public void EveryValueOnAMark_ReadsTheSharedInk_WithTheSurfaceWhereColorsCantBeWorkedOut()
	{
		foreach ((string sheet, string ink, (string Selector, string Property)[] uses) in Sheets)
		{
			foreach ((string selector, string property) in uses)
			{
				Assert.Equal($"var({ink})", ScopedCss.Declarations(sheet, selector)[property]);
				Assert.Equal([Fallback, Formula],
					ScopedCss.Values(sheet, selector, ink).Select(v => Regex.Replace(v, @"\s+", " ")));
			}
		}
	}

	[Fact]
	public void AMutedSegment_KeepsTheTextColor()
	{
		Assert.Equal("var(--moka-color-on-surface)",
			ScopedCss.Declarations("MokaChartColumns.razor.css", ".moka-chart-muted > .moka-chart-mark__label")["color"]);
		Assert.Equal("var(--moka-color-on-surface)",
			ScopedCss.Declarations("MokaChartColumns.razor.css", ".moka-chart-muted:is(.moka-chart-value--in-hi, .moka-chart-value--in-lo)")["color"]);
	}

	// The value inside a row's bar is the bar's sibling, so it carries the bar's color class and inline color.
	[Fact]
	public void AValueInsideARowsBar_CarriesTheBarsColor()
	{
		List<ChartTip> tips = [];
		ChartColumns.RowTips(tips, "18,240", 0, 0.9, false, "moka-chart-c3", "--moka-chart-color: var(--moka-color-info)");

		ChartTip inside = tips[1];
		Assert.Contains("moka-chart-value--in-hi", inside.Class, StringComparison.Ordinal);
		Assert.Contains("moka-chart-c3", inside.Class.Split(' '));
		Assert.Equal("--_at: 90%; --moka-chart-color: var(--moka-color-info)", inside.Style);
		Assert.DoesNotContain("moka-chart-c3", tips[0].Class.Split(' '));
	}

	[Fact]
	public void AHorizontalBarChart_GivesTheValueInsideABarThatBarsColor()
	{
		IRenderedComponent<MokaBarChart> cut = Render<MokaBarChart>(p => p
			.Add(x => x.Look, MokaChartLook.Quiet)
			.Add(x => x.Legend, MokaChartLegendPosition.None)
			.Add(x => x.Horizontal, true)
			.Add(x => x.ValueLabels, MokaValueLabels.Tip)
			.Add(x => x.Labels, ["a", "b"])
			.Add(x => x.Series, [new MokaBarSeries { Name = "Queries", Values = [2000, 1990], ColorValue = "#0ca397" }]));

		IElement inside = cut.Find(".moka-chart-value--in-hi");
		IElement bar = inside.ParentElement!.QuerySelector(".moka-chart-mark")!;
		string seriesClass = bar.ClassList.Single(c => c.StartsWith("moka-chart-c", StringComparison.Ordinal));
		Assert.Contains(seriesClass, inside.ClassList);
		Assert.Contains("--moka-chart-color: #0ca397", inside.GetAttribute("style"), StringComparison.Ordinal);
	}

	[Fact]
	public void ADonutsShareOnTheRing_CarriesItsSegmentsColor()
	{
		IRenderedComponent<MokaDonutChart> cut = Render<MokaDonutChart>(p => p
			.Add(x => x.ShowShares, true)
			.Add(x => x.Segments,
			[
				new MokaDonutSegment { Name = "Kept", Value = 70, ColorValue = "#ed6b03" },
				new MokaDonutSegment { Name = "Dropped", Value = 30 }
			]));

		IReadOnlyList<IElement> shares = cut.FindAll(".moka-donutchart-ringshare");
		Assert.NotEmpty(shares);
		IElement first = shares[0];
		Assert.Contains("--moka-chart-color: #ed6b03", first.GetAttribute("style"), StringComparison.Ordinal);
		Assert.Contains(first.ClassList, c => c.StartsWith("moka-chart-c", StringComparison.Ordinal));
	}

	// The browser picks white below CIE lightness 49.4 of the gray with the mark's WCAG luminance, black from it. At that
	// lightness black and white give the same WCAG contrast, 4.58:1, so the pick reaches 4.5:1 on any opaque color, and
	// beyond the tie it is always the better of the two. Checked on the colors that failed and on a sweep across the tie.
	[Theory]
	[InlineData("#ed6b03")]
	[InlineData("#0ca397")]
	[InlineData("#14a3a8")]
	[InlineData("#8a8a8a")]
	[InlineData("#777777")]
	[InlineData("#767676")]
	[InlineData("#7a7a7a")]
	[InlineData("#ff0000")]
	[InlineData("#0000ff")]
	[InlineData("#00b300")]
	[InlineData("#e5484d")]
	public void TheInkThresholdPicks_TheBetterOfBlackAndWhite_AtLeast4Point5(string hex)
	{
		MokaSrgb mark = Parse(hex);
		MokaSrgb ink = InkLightness(mark) < Tie ? MokaSrgb.White : MokaSrgb.Black;
		double picked = MokaContrast.Ratio(ink, mark);
		double other = MokaContrast.Ratio(ink == MokaSrgb.White ? MokaSrgb.Black : MokaSrgb.White, mark);

		Assert.True(picked >= 4.5 || picked >= other, $"{hex}: {picked:0.00}:1, the other ink {other:0.00}:1");
	}

	// lab() alone works in D50, so on a saturated blue near the tie its lightness picks white at 4.49:1 where black gives
	// 4.67:1. The luminance gray picks black.
	[Fact]
	public void TheLuminanceGray_PicksTheBetterInk_WhereLabsOwnLightnessDoesNot()
	{
		MokaSrgb blue = MokaSrgb.FromBytes(0, 110, 255);

		Assert.True(LabLightness(blue) < Tie);
		Assert.True(InkLightness(blue) >= Tie);
		Assert.True(MokaContrast.Ratio(MokaSrgb.Black, blue) > 4.5);
		Assert.True(MokaContrast.Ratio(MokaSrgb.White, blue) < 4.5);
	}

	[Fact]
	public void AcrossTheTie_ThePickNeverFallsUnder4Point5()
	{
		for (int r = 0; r <= 255; r += 5)
		{
			for (int g = 0; g <= 255; g += 5)
			{
				for (int b = 0; b <= 255; b += 15)
				{
					MokaSrgb mark = MokaSrgb.FromBytes(r, g, b);
					double lightness = InkLightness(mark);
					if (Math.Abs(lightness - Tie) > 3)
					{
						continue;
					}

					MokaSrgb ink = lightness < Tie ? MokaSrgb.White : MokaSrgb.Black;
					double picked = MokaContrast.Ratio(ink, mark);
					double other = MokaContrast.Ratio(ink == MokaSrgb.White ? MokaSrgb.Black : MokaSrgb.White, mark);
					Assert.True(picked >= 4.5 || picked >= other, $"rgb({r} {g} {b}): {picked:0.00}:1 against {other:0.00}:1");
				}
			}
		}
	}

	// What the stylesheet computes: the color's xyz-d65 y, the gray with that luminance (D65 white scaled by it), and that
	// gray's lab() lightness after CSS Color 4's Bradford step to D50.
	private static double InkLightness(MokaSrgb color)
	{
		double luminance = (87098.0 / 409605 * MokaSrgb.Linearize(color.R)) + (175762.0 / 245763 * MokaSrgb.Linearize(color.G)) +
		                   (12673.0 / 175545 * MokaSrgb.Linearize(color.B));
		double y50 = (0.02962780877005599 * 0.9505 * luminance) + (0.9904344267538799 * luminance) -
		             (0.017073799063418826 * 1.0891 * luminance);
		const double epsilon = 216.0 / 24389;
		const double kappa = 24389.0 / 27;
		return y50 > epsilon ? (116 * Math.Cbrt(y50)) - 16 : kappa * y50;
	}

	// lab()'s own lightness of the color, as the avatar's and heatmap's ink read it.
	private static double LabLightness(MokaSrgb color)
	{
		double r = MokaSrgb.Linearize(color.R);
		double g = MokaSrgb.Linearize(color.G);
		double b = MokaSrgb.Linearize(color.B);
		double x = (506752.0 / 1228815 * r) + (87881.0 / 245763 * g) + (12673.0 / 70218 * b);
		double y = (87098.0 / 409605 * r) + (175762.0 / 245763 * g) + (12673.0 / 175545 * b);
		double z = (7918.0 / 409605 * r) + (87881.0 / 737289 * g) + (1001167.0 / 1053270 * b);
		double y50 = (0.02962780877005599 * x) + (0.9904344267538799 * y) - (0.017073799063418826 * z);
		const double epsilon = 216.0 / 24389;
		const double kappa = 24389.0 / 27;
		return y50 > epsilon ? (116 * Math.Cbrt(y50)) - 16 : kappa * y50;
	}

	private static MokaSrgb Parse(string hex) => MokaSrgb.FromBytes(
		Convert.ToInt32(hex[1..3], 16), Convert.ToInt32(hex[3..5], 16), Convert.ToInt32(hex[5..7], 16));
}
