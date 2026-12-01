using Moka.Red.Tests.Shared;

namespace Moka.Red.Layout.Tests.Components;

// The new design's drop target rule sets a border color at the weight of the original design's lit target, and later, so
// the target under the pointer filled with the accent but kept the resting border.
public sealed class MokaDockDropTargetTests
{
	[Fact]
	public void TheLitTarget_TakesTheAccentBorder_OnTheNewDesign() =>
		Assert.Equal("var(--moka-color-primary)", ScopedCss.Declarations("MokaDockLayout.razor.css",
			".moka-gate .moka-dock-layout > .moka-dock-drop ::deep .moka-dock-drop__target[data-moka-on]").GetValueOrDefault("border-color"));
}
