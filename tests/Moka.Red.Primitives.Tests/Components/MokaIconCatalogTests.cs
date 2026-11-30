using System.Reflection;
using Moka.Red.Core.Icons;
using Moka.Red.Icons;

namespace Moka.Red.Primitives.Tests.Components;

public class MokaIconCatalogTests
{
	private static List<MokaIconDefinition> AllIcons() => typeof(MokaIcons).GetNestedTypes()
		.SelectMany(group => group.GetFields(BindingFlags.Public | BindingFlags.Static))
		.Where(field => field.FieldType == typeof(MokaIconDefinition))
		.Select(field => (MokaIconDefinition)field.GetValue(null)!)
		.ToList();

	[Fact]
	public void EveryIcon_HasANameAndAPath()
	{
		List<MokaIconDefinition> icons = AllIcons();

		Assert.NotEmpty(icons);
		Assert.All(icons, icon =>
		{
			Assert.False(string.IsNullOrWhiteSpace(icon.Name));
			Assert.False(string.IsNullOrWhiteSpace(icon.SvgPath), icon.Name);
		});
	}

	[Fact]
	public void Scale_IsInTheCatalog() => Assert.Contains(AllIcons(), icon => icon.Name == "scale" && icon == MokaIcons.Content.Scale);

	[Fact]
	public void IconNames_AreUniqueAcrossTheCatalog()
	{
		List<string> repeatedNames = AllIcons()
			.GroupBy(icon => icon.Name, StringComparer.Ordinal)
			.Where(names => names.Count() > 1)
			.Select(names => names.Key)
			.ToList();

		Assert.Empty(repeatedNames);
	}

	// Lucide's strength scales: each step draws the step before it and one more mark, so an icon swapped as the signal
	// changes keeps the marks it shares in place.
	[Fact]
	public void TheStrengthScales_AddOneMarkAStep()
	{
		AssertScale(MokaIcons.Status.WifiZero, MokaIcons.Status.WifiLow, MokaIcons.Status.WifiHigh, MokaIcons.Status.Wifi);
		AssertScale(MokaIcons.Status.SignalZero, MokaIcons.Status.SignalLow, MokaIcons.Status.SignalMedium,
			MokaIcons.Status.SignalHigh, MokaIcons.Status.SignalFull);
	}

	private static void AssertScale(params MokaIconDefinition[] steps)
	{
		for (int i = 1; i < steps.Length; i++)
		{
			string[] before = Marks(steps[i - 1]);
			string[] after = Marks(steps[i]);
			Assert.Equal(before.Length + 1, after.Length);
			Assert.Subset(after.ToHashSet(StringComparer.Ordinal), before.ToHashSet(StringComparer.Ordinal));
		}
	}

	private static string[] Marks(MokaIconDefinition icon) =>
		icon.SvgPath.Split('M', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
