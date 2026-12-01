using Moka.Red.Tests.Shared;

namespace Moka.Red.Primitives.Tests.Components;

// The new design's segment rule sets every segment's height, padding, size and opacity, at a weight above the original
// design's size and disabled rules, so anything it doesn't restate falls back to it: large segments drew as medium and
// disabled ones at full strength.
public sealed class MokaSegmentedControlGateSizeTests
{
	private const string Css = "MokaSegmentedControl.razor.css";

	[Fact]
	public void LargeSegments_AreAStepTallerThanMedium_LikeLargeFields()
	{
		IReadOnlyDictionary<string, string> large = ScopedCss.Declarations(Css, ".moka-gate .moka-segmented--lg ::deep .moka-segment");

		Assert.Equal("var(--_segment-height, calc(var(--moka-segment-height) + var(--moka-spacing-md)))", large.GetValueOrDefault("min-height"));
		Assert.Equal("var(--moka-font-size-md)", large.GetValueOrDefault("font-size"));
	}

	[Fact]
	public void DisabledSegments_StayFaded()
	{
		IReadOnlyDictionary<string, string> disabled = ScopedCss.Declarations(Css, ".moka-gate .moka-segmented ::deep .moka-segment--disabled");

		Assert.Equal("var(--moka-opacity-disabled)", disabled.GetValueOrDefault("opacity"));
	}
}
