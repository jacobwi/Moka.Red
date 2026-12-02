using Bunit;
using Moka.Red.Primitives.Typography;
using Moka.Red.Tests.Shared;

namespace Moka.Red.Primitives.Tests.Components;

// A clamp ends its last line in an ellipsis. A word longer than the box, such as a machine name, used to run past the
// box's edge and be cut off there with no ellipsis, since nothing let it break.
public sealed class MokaTextClampTests : BunitContext
{
	[Fact]
	public void TruncateWithLines_TakesTheSharedClamp()
	{
		IRenderedComponent<MokaText> cut = Render<MokaText>(p => p
			.Add(x => x.Truncate, true)
			.Add(x => x.Lines, 2)
			.AddChildContent("DESKTOP-K3J9F2LQX"));

		Assert.Contains("moka-text--clamp", cut.Find("p").ClassList);
	}

	[Fact]
	public void AWordLongerThanTheBox_BreaksInsideIt_SoTheClampEndsInItsEllipsis()
	{
		IReadOnlyDictionary<string, string> clamp = ScopedCss.Declarations("moka.css", ".moka-text--clamp");

		Assert.Equal("anywhere", clamp["overflow-wrap"]);
		Assert.Equal("hidden", clamp["overflow"]);
	}
}
