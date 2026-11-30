using Bunit;
using Moka.Red.Core.Enums;
using Moka.Red.Primitives.List;
using Moka.Red.Primitives.Stat;

namespace Moka.Red.Primitives.Tests.Components;

// A theme with descriptions turned off left a list row's second line and a figure's help text showing, though a row
// often says what a section holds and help text what a figure counts.
public class HelpTextKindTests : BunitContext
{
	public HelpTextKindTests() => JSInterop.Mode = JSRuntimeMode.Loose;

	[Fact]
	public void AListRowsSecondLine_IsAFact_UnlessItSaysItIsHelp()
	{
		IRenderedComponent<MokaListItem> fact = Render<MokaListItem>(p => p.Add(x => x.Text, "Backups").Add(x => x.SecondaryText, "Ran at 03:00"));
		IRenderedComponent<MokaListItem> help = Render<MokaListItem>(p => p
			.Add(x => x.Text, "Backups")
			.Add(x => x.SecondaryText, "Copies of your folders")
			.Add(x => x.SecondaryKind, MokaTextKind.Help));

		Assert.Equal(["moka-list-item__secondary"], fact.Find(".moka-list-item__secondary").ClassList);
		Assert.Equal(["moka-list-item__secondary", "moka-about"], help.Find(".moka-list-item__secondary").ClassList);
	}

	[Fact]
	public void AFiguresHelpText_IsAFact_UnlessItSaysItIsHelp()
	{
		IRenderedComponent<MokaStat> fact = Render<MokaStat>(p => p.Add(x => x.Value, "12").Add(x => x.HelpText, "3 more than last week"));
		IRenderedComponent<MokaStat> help = Render<MokaStat>(p => p
			.Add(x => x.Value, "12")
			.Add(x => x.HelpText, "Devices seen in the last hour")
			.Add(x => x.HelpTextKind, MokaTextKind.Help));

		Assert.Equal(["moka-stat__help"], fact.Find(".moka-stat__help").ClassList);
		Assert.Equal(["moka-stat__help", "moka-about"], help.Find(".moka-stat__help").ClassList);
	}
}
