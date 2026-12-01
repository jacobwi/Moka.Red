using Moka.Red.Core.Colors;
using Moka.Red.Core.Theming;

namespace Moka.Red.Core.Tests.Theming;

// What a theme's colors keep and follow when another choice changes: the accent across a change of surfaces and
// scheme, borders tinted by the accent, the text on the accent, and the borders high contrast is for.
public sealed class ThemeColorFollowTests
{
	public static TheoryData<string> NewDesignPresets =>
		["Red", "RedLight", "Gate", "GateLight", "Crisp", "CrispLight", "Matrix", "MatrixLight", "Ember", "EmberLight"];

	private static readonly string[] DividerTokens = ["--moka-color-outline", "--moka-color-outline-variant"];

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

		foreach (string token in DividerTokens)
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

		Assert.All(DividerTokens, token => Assert.True(SameHue(accent, Resolve(theme, token)), token));
	}

	[Theory]
	[InlineData("Matrix", "rgba(239, 83, 80, 0.12)", "rgba(239, 83, 80, 0.06)")]
	[InlineData("MatrixLight", "rgba(198, 40, 40, 0.16)", "rgba(198, 40, 40, 0.1)")]
	public void NearBlackPresets_KeepTheirRedDividers(string preset, string outline, string variant)
	{
		MokaPalette palette = Preset(preset).Palette;

		Assert.Equal([outline, variant], new[] { palette.Outline, palette.OutlineVariant }.Select(Normalized));
	}

	// A field's edge, a button's border and the marks of what is off are a control's edge and state, which WCAG 1.4.11
	// holds to 3:1; on the new design they read 1.3 to 2.0:1. The hover edge stays stronger than the resting one.
	[Theory]
	[MemberData(nameof(NewDesignPresets))]
	public void ControlEdgesAndOffMarks_ReachThreeToOne(string preset)
	{
		MokaTheme theme = Preset(preset);

		AssertReachesOnEdgeGrounds(theme, "--moka-color-outline-strong", 3);
		AssertReachesOnEdgeGrounds(theme, "--moka-color-on-surface-quaternary", 3);
		AssertReachesOnEdgeGrounds(theme, "--moka-color-outline-hover", 3.5);
	}

	// Captions, timestamps and table headings are text, 4.5:1 on every surface they sit on, a hovered row's included.
	[Theory]
	[MemberData(nameof(NewDesignPresets))]
	[InlineData("Dark")]
	[InlineData("Light")]
	public void TertiaryText_ReachesFourPointFive(string preset)
	{
		MokaTheme theme = Preset(preset);
		foreach (string ground in EdgeGrounds.Append("--moka-color-surface-hover"))
		{
			MokaSrgb back = Resolve(theme, ground);
			double ratio = MokaContrast.Ratio(Resolve(theme, "--moka-color-on-surface-tertiary"), back);
			Assert.True(ratio >= 4.5, $"tertiary on {ground}: {ratio:0.00}");
		}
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
	public void OriginalDesign_TextOnAnyAccent_ReachesFourPointFive(bool dark, string accent)
	{
		MokaTheme theme = (dark ? MokaTheme.Dark : MokaTheme.Light).WithAccent(accent);

		double ratio = MokaContrast.Ratio(Resolve(theme, "--moka-button-primary-color"), Resolve(theme, "--moka-button-primary-bg"));

		Assert.True(ratio >= 4.5, $"{theme.Palette.OnPrimary} on {accent}: {ratio:0.00}");
	}

	// The original design's own colors give the same text as WithAccent of them.
	[Fact]
	public void OriginalDesign_TextOnItsOwnAccent_IsWhatWithAccentGives()
	{
		Assert.Equal(MokaTheme.Dark.Palette.OnPrimary, MokaTheme.Dark.WithAccent(MokaTheme.Dark.Palette.Primary).Palette.OnPrimary);
		Assert.Equal(MokaTheme.Light.Palette.OnPrimary, MokaTheme.Light.WithAccent(MokaTheme.Light.Palette.Primary).Palette.OnPrimary);
		Assert.Equal(MokaTheme.Light.Palette.PrimaryLight, MokaTheme.Light.WithAccent(MokaTheme.Light.Palette.Primary).Palette.PrimaryLight);
	}

	// Links and accent text on the light scheme mixed the accent toward white: the original light design's own links read
	// at 2.88:1 on white, and a light custom accent at 1.0:1.
	[Theory]
	[InlineData("#D32F2F")]
	[InlineData("#42A5F5")]
	[InlineData("#FFEB3B")]
	[InlineData("#1565C0")]
	public void OriginalLightDesign_LinksReadOnTheLightSurfaces(string accent)
	{
		MokaTheme theme = MokaTheme.Light.WithAccent(accent);
		foreach (string ground in EdgeGrounds.Append("--moka-color-surface-3"))
		{
			double ratio = MokaContrast.Ratio(Resolve(theme, "--moka-color-primary-light"), Resolve(theme, ground));
			Assert.True(ratio >= 4.5, $"{accent} link on {ground}: {ratio:0.00}");
		}
	}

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
