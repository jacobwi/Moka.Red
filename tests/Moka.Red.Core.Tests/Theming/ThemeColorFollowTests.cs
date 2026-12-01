using Moka.Red.Core.Colors;
using Moka.Red.Core.Theming;

namespace Moka.Red.Core.Tests.Theming;

// What a theme's colors keep and follow when another choice changes: the accent across a change of surfaces and
// scheme, borders tinted by the accent, the text on the accent, and the borders high contrast is for.
public sealed class ThemeColorFollowTests
{
	public static TheoryData<string> NewDesignPresets =>
		["Red", "RedLight", "Gate", "GateLight", "Crisp", "CrispLight", "Matrix", "MatrixLight", "Ember", "EmberLight"];

	private static readonly string[] OutlineTokens =
		["--moka-color-outline", "--moka-color-outline-variant", "--moka-color-outline-strong", "--moka-color-outline-hover"];

	private static readonly string[] EdgeGrounds =
		["--moka-color-surface", "--moka-color-surface-variant", "--moka-color-background", "--moka-color-surface-2"];

	[Theory]
	[InlineData("Red", MokaSurfaces.BlueGrey, "red")]
	[InlineData("Gate", MokaSurfaces.Graphite, "blue")]
	[InlineData("Ember", MokaSurfaces.BlueGrey, "red")]
	[InlineData("GateLight", MokaSurfaces.NearBlack, "blue")]
	public void WithSurfaces_ThenWithDark_KeepsTheAccentItShowed(string preset, MokaSurfaces surfaces, string accentId)
	{
		MokaTheme theme = Preset(preset).WithSurfaces(surfaces);
		MokaAccent accent = MokaAccent.Presets.Single(a => a.Id == accentId);

		MokaTheme other = theme.WithDark(!theme.IsDark);

		Assert.Equal(accent.For(other.IsDark).Color, other.Palette.Primary);
		Assert.Equal(accent.For(theme.IsDark).Color, other.WithDark(theme.IsDark).Palette.Primary);
	}

	[Theory]
	[InlineData("Matrix")]
	[InlineData("MatrixLight")]
	[InlineData("Ember")]
	[InlineData("EmberLight")]
	public void NearBlackBorders_FollowTheAccent(string preset)
	{
		MokaTheme theme = Preset(preset).WithAccent(MokaAccent.Blue);
		MokaSrgb accent = Resolve(theme, "--moka-color-primary");

		foreach (string token in OutlineTokens)
		{
			MokaSrgb outline = Resolve(theme, token);
			Assert.True(SameHue(accent, outline), $"{token} is {MokaCssColor.Format(outline, MokaCssFormat.LegacyRgba)} on a {theme.Palette.Primary} accent");
		}
	}

	[Fact]
	public void NearBlackSurfacesUnderABlueAccent_HaveBlueBorders()
	{
		MokaTheme theme = MokaTheme.GateLight.WithSurfaces(MokaSurfaces.NearBlack);
		MokaSrgb accent = Resolve(theme, "--moka-color-primary");

		Assert.All(OutlineTokens, token => Assert.True(SameHue(accent, Resolve(theme, token)), token));
	}

	[Theory]
	[InlineData("Matrix", "rgba(239, 83, 80, 0.12)", "rgba(239, 83, 80, 0.06)", "rgba(239, 83, 80, 0.24)", "rgba(239, 83, 80, 0.32)")]
	[InlineData("MatrixLight", "rgba(198, 40, 40, 0.16)", "rgba(198, 40, 40, 0.1)", "rgba(198, 40, 40, 0.3)", "rgba(198, 40, 40, 0.42)")]
	public void NearBlackPresets_KeepTheirRedBorders(string preset, string outline, string variant, string strong, string hover)
	{
		MokaPalette palette = Preset(preset).Palette;

		Assert.Equal(
			[outline, variant, strong, hover],
			new[] { palette.Outline, palette.OutlineVariant, palette.OutlineStrong, palette.OutlineHover }.Select(Normalized));
	}

	[Theory]
	[MemberData(nameof(NewDesignPresets))]
	public void HighContrast_HoverBorder_IsStrongerThanTheRestingOneAndReachesThreeToOne(string preset)
	{
		MokaTheme theme = Preset(preset).WithHighContrast();
		MokaSrgb surface = Resolve(theme, "--moka-color-surface");

		double resting = MokaContrast.Ratio(Resolve(theme, "--moka-color-outline-strong").Over(surface), surface);
		double hover = MokaContrast.Ratio(Resolve(theme, "--moka-color-outline-hover").Over(surface), surface);

		Assert.True(hover > resting, $"hover {hover:0.00} against resting {resting:0.00}");
		AssertReachesOnEdgeGrounds(theme, "--moka-color-outline-hover", 3);
	}

	[Theory]
	[MemberData(nameof(NewDesignPresets))]
	public void HighContrast_OffMarks_ReachThreeToOne(string preset) =>
		AssertReachesOnEdgeGrounds(Preset(preset).WithHighContrast(), "--moka-color-on-surface-quaternary", 3);

	[Theory]
	[MemberData(nameof(NewDesignPresets))]
	public void HighContrastOff_PutsEveryColorBack(string preset)
	{
		MokaTheme theme = Preset(preset);

		Assert.Equal(theme.Palette, theme.WithHighContrast().WithHighContrast(false).Palette);
	}

	[Theory]
	[InlineData(true, "#FFE000")]
	[InlineData(true, "#F4F0FF")]
	[InlineData(true, "#00E676")]
	[InlineData(true, "#B5BFD0")]
	[InlineData(true, "#3CC8E6")]
	[InlineData(false, "#FFE000")]
	[InlineData(false, "#FF9800")]
	[InlineData(false, "#F4F0FF")]
	public void OriginalDesign_TextOnAnyAccent_ReachesThreeToOne(bool dark, string accent)
	{
		MokaTheme theme = (dark ? MokaTheme.Dark : MokaTheme.Light).WithAccent(accent);

		double ratio = MokaContrast.Ratio(Resolve(theme, "--moka-button-primary-color"), Resolve(theme, "--moka-button-primary-bg"));

		Assert.True(ratio >= 3, $"{theme.Palette.OnPrimary} on {accent}: {ratio:0.00}");
	}

	[Theory]
	[InlineData(true, "#EF5350")]
	[InlineData(true, "#1E88E5")]
	[InlineData(false, "#D32F2F")]
	[InlineData(false, "#1565C0")]
	public void OriginalDesign_KeepsWhiteOnAnAccentItReadsOn(bool dark, string accent) =>
		Assert.Equal("#ffffff", (dark ? MokaTheme.Dark : MokaTheme.Light).WithAccent(accent).Palette.OnPrimary);

	// The rotation's first and eighth slots are the accent, the second the secondary grey and the seventh the text color,
	// so a grey accent made four greys of eight series.
	[Theory]
	[MemberData(nameof(NewDesignPresets))]
	public void GreyAccent_StandardChartSeries_StayApart(string preset)
	{
		foreach (MokaTheme theme in new[] { Preset(preset).WithAccent(MokaAccent.Silver), Preset(preset).WithAccent("#7A8290") })
		{
			MokaSrgb surface = Resolve(theme, "--moka-color-surface");
			MokaOklab[] series = [.. Enumerable.Range(1, 8).Select(i => Resolve(theme, $"--moka-chart-{i}").Over(surface).ToOklab())];
			for (int i = 0; i + 1 < series.Length; i++)
			{
				double distance = series[i].DistanceTo(series[i + 1]) * 100;
				Assert.True(distance >= 8, $"{theme.Palette.Primary}: series {i + 1} and {i + 2} are {distance:0.0} apart");
			}

			double toText = series[0].DistanceTo(series[6]) * 100;
			Assert.True(toText >= 8, $"{theme.Palette.Primary}: series 1 and 7 are {toText:0.0} apart");
		}
	}

	private static void AssertReachesOnEdgeGrounds(MokaTheme theme, string token, double target)
	{
		foreach (string ground in EdgeGrounds)
		{
			MokaSrgb back = Resolve(theme, ground);
			double ratio = MokaContrast.Ratio(Resolve(theme, token).Over(back), back);
			Assert.True(ratio >= target, $"{token} on {ground}: {ratio:0.00}");
		}
	}

	private static bool SameHue(MokaSrgb accent, MokaSrgb tinted)
	{
		MokaOklch a = accent.Opaque.ToOklch();
		MokaOklch t = tinted.Opaque.ToOklch();
		double gap = Math.Abs(a.H - t.H) % 360;
		return Math.Min(gap, 360 - gap) < 3;
	}

	private static string Normalized(string value) => value.Replace("0.10)", "0.1)", StringComparison.Ordinal)
		.Replace("0.30)", "0.3)", StringComparison.Ordinal);

	private static MokaSrgb Resolve(MokaTheme theme, string token)
	{
		Assert.True(theme.TryResolveColor(token, out MokaSrgb color), $"{token} doesn't resolve");
		return color;
	}

	private static MokaTheme Preset(string name) =>
		(MokaTheme)typeof(MokaTheme).GetProperty(name)!.GetValue(null)!;
}
