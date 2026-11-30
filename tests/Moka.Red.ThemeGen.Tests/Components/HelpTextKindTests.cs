using Bunit;
using Microsoft.AspNetCore.Components;
using Moka.Red.Core.Enums;
using Moka.Red.ThemeGen.Appearance;

namespace Moka.Red.ThemeGen.Tests.Components;

// A theme with descriptions turned off left the lines under an appearance row and under the palette cards showing.
public class HelpTextKindTests : BunitContext
{
	public HelpTextKindTests()
	{
		JSInterop.Mode = JSRuntimeMode.Loose;
		SetRendererInfo(new RendererInfo("Server", true));
	}

	[Fact]
	public void ARowsHint_IsAFact_UnlessItSaysItIsHelp()
	{
		IRenderedComponent<MokaAppearanceRow> fact = Render<MokaAppearanceRow>(p => p.Add(x => x.Label, "Font").Add(x => x.Hint, "Inter"));
		IRenderedComponent<MokaAppearanceRow> help = Render<MokaAppearanceRow>(p => p
			.Add(x => x.Label, "Font")
			.Add(x => x.Hint, "The letters text is set in")
			.Add(x => x.HintKind, MokaTextKind.Help));

		Assert.Equal(["moka-appearance-row__hint"], fact.Find(".moka-appearance-row__hint").ClassList);
		Assert.Equal(["moka-appearance-row__hint", "moka-about"], help.Find(".moka-appearance-row__hint").ClassList);
	}

	[Fact]
	public void ThePanelsCardHints_AreFacts_UnlessThePanelSaysTheyAreHelp()
	{
		IRenderedComponent<MokaAppearancePanel> fact = Render<MokaAppearancePanel>(p => p.Add(x => x.Value, new MokaAppearance()));
		IRenderedComponent<MokaAppearancePanel> help = Render<MokaAppearancePanel>(p => p
			.Add(x => x.Value, new MokaAppearance())
			.Add(x => x.HintKind, MokaTextKind.Help));

		Assert.NotEmpty(help.FindAll(".moka-radio-item__hint"));
		Assert.All(fact.FindAll(".moka-radio-item__hint"), hint => Assert.DoesNotContain("moka-about", hint.ClassList));
		Assert.All(help.FindAll(".moka-radio-item__hint"), hint => Assert.Contains("moka-about", hint.ClassList));
	}
}
