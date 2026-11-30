using Bunit;
using Moka.Red.Core.Enums;
using Moka.Red.Layout.BentoGrid;
using Moka.Red.Layout.Card;
using Moka.Red.Layout.GlassCard;

namespace Moka.Red.Layout.Tests.Components;

// A theme with descriptions turned off left a card's subtitle and a bento item's description showing, though a card
// often says under its title what it holds.
public class HelpTextKindTests : BunitContext
{
	public HelpTextKindTests() => JSInterop.Mode = JSRuntimeMode.Loose;

	[Fact]
	public void ACardsSubtitle_IsAFact_UnlessItSaysItIsHelp()
	{
		IRenderedComponent<MokaCard> fact = Render<MokaCard>(p => p.Add(x => x.Title, "Disk").Add(x => x.Subtitle, "412 GB free"));
		IRenderedComponent<MokaCard> help = Render<MokaCard>(p => p
			.Add(x => x.Title, "Disk")
			.Add(x => x.Subtitle, "Where your files are kept")
			.Add(x => x.SubtitleKind, MokaTextKind.Help));

		Assert.Equal(["moka-card-subtitle"], fact.Find(".moka-card-subtitle").ClassList);
		Assert.Equal(["moka-card-subtitle", "moka-about"], help.Find(".moka-card-subtitle").ClassList);
	}

	[Fact]
	public void AGlassCardsSubtitle_IsAFact_UnlessItSaysItIsHelp()
	{
		IRenderedComponent<MokaGlassCard> fact = Render<MokaGlassCard>(p => p.Add(x => x.Title, "Disk").Add(x => x.Subtitle, "412 GB free"));
		IRenderedComponent<MokaGlassCard> help = Render<MokaGlassCard>(p => p
			.Add(x => x.Title, "Disk")
			.Add(x => x.Subtitle, "Where your files are kept")
			.Add(x => x.SubtitleKind, MokaTextKind.Help));

		Assert.Equal(["moka-glass-card__subtitle"], fact.Find(".moka-glass-card__subtitle").ClassList);
		Assert.Equal(["moka-glass-card__subtitle", "moka-about"], help.Find(".moka-glass-card__subtitle").ClassList);
	}

	[Fact]
	public void ABentoItemsDescription_IsAFact_UnlessItSaysItIsHelp()
	{
		IRenderedComponent<MokaBentoItem> fact = Render<MokaBentoItem>(p => p.Add(x => x.Title, "Disk").Add(x => x.Description, "412 GB free"));
		IRenderedComponent<MokaBentoItem> help = Render<MokaBentoItem>(p => p
			.Add(x => x.Title, "Disk")
			.Add(x => x.Description, "Where your files are kept")
			.Add(x => x.DescriptionKind, MokaTextKind.Help));

		Assert.Equal(["moka-bento-item__desc"], fact.Find(".moka-bento-item__desc").ClassList);
		Assert.Equal(["moka-bento-item__desc", "moka-about"], help.Find(".moka-bento-item__desc").ClassList);
	}
}
