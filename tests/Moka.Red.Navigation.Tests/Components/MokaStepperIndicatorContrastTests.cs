using Moka.Red.Core.Colors;
using Moka.Red.Core.Theming;
using Moka.Red.Tests.Shared;

namespace Moka.Red.Navigation.Tests.Components;

// A step not reached yet drew its number in on-primary on the outline color: white on #C4C4C4, 1.74:1, on the light
// original design. The number is text, so it needs 4.5:1 on both schemes.
public sealed class MokaStepperIndicatorContrastTests
{
	private const string Css = "MokaStepper.razor.css";

	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public void APendingStepsNumber_Reads(bool dark)
	{
		IReadOnlyDictionary<string, string> tokens = (dark ? MokaTheme.Dark : MokaTheme.Light).ToTokenMap();
		IReadOnlyDictionary<string, string> indicator = ScopedCss.Declarations(Css, "::deep .moka-step__indicator");

		MokaSrgb surface = MokaCssColor.Parse(tokens["--moka-color-surface"]);
		MokaSrgb circle = Resolve(indicator["background-color"], tokens).Over(surface);
		double ratio = MokaContrast.Ratio(Resolve(indicator["color"], tokens), circle);

		Assert.True(ratio >= MokaContrast.TextRatio, $"{ratio:0.00}:1");
	}

	private static MokaSrgb Resolve(string value, IReadOnlyDictionary<string, string> tokens)
	{
		const string prefix = "var(";
		Assert.StartsWith(prefix, value, StringComparison.Ordinal);
		return MokaCssColor.Parse(tokens[value[prefix.Length..^1]]);
	}
}
