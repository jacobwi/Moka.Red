using System.Text.RegularExpressions;
using Moka.Red.Tests.Shared;

namespace Moka.Red.Primitives.Tests.Components;

// A new-design base rule outweighs the original design's state rules for the same element, so a state the new design
// doesn't restate shows the original design's color: hovered and pressed soft buttons painted the old tints, a pressed
// soft chip lost its fill, and the theme toggle's switch took the old accent border on hover.
public sealed partial class GateStateRulesTests
{
	private const string Marker = "/* Gate look.";

	// Every hover and press the original design gives a variant and tone has a new-design rule naming the same state,
	// and that rule sets everything the original one does, so none of the original's values shows through.
	[Fact]
	public void EveryButtonState_IsRestatedOnTheNewDesign()
	{
		string css = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Css", "MokaButton.razor.css"));
		int marker = css.IndexOf(Marker, StringComparison.Ordinal);
		List<(List<string> Selectors, HashSet<string> Properties)> original = Rules(Comment().Replace(css[..marker], " "));
		List<(List<string> Selectors, HashSet<string> Properties)> gate = Rules(Comment().Replace(css[marker..], " "));

		int states = 0;
		List<string> missing = [];
		foreach ((List<string> selectors, HashSet<string> properties) in original)
		{
			foreach (string selector in selectors.Where(s => ButtonState().IsMatch(s)))
			{
				states++;
				HashSet<string> restated = [.. gate.Where(rule => rule.Selectors.Contains($".moka-gate {selector}")).SelectMany(rule => rule.Properties)];
				missing.AddRange(properties.Except(restated).Select(property => $"{selector}: {property}"));
			}
		}

		Assert.True(states >= 40, $"Only {states} button states were found, so the stylesheet wasn't read.");
		Assert.True(missing.Count == 0, string.Join(Environment.NewLine, missing));
	}

	[Fact]
	public void APressedSoftChip_KeepsTheNewDesignsFill()
	{
		IReadOnlyDictionary<string, string> pressed = ScopedCss.Declarations("MokaChip.razor.css",
			".moka-gate .moka-chip--soft:active:where(:not(.moka-chip--disabled, .moka-chip--static))");

		Assert.Equal("var(--moka-color-surface-hover)", pressed.GetValueOrDefault("background-color"));
	}

	[Fact]
	public void TheThemeSwitch_TakesTheNewDesignsHoverBorder()
	{
		IReadOnlyDictionary<string, string> hovered = ScopedCss.Declarations("MokaThemeToggle.razor.css",
			".moka-gate .moka-theme-toggle-switch:hover:not(:disabled, .moka-theme-toggle-switch--disabled)");

		Assert.Equal("var(--moka-color-outline-hover)", hovered.GetValueOrDefault("border-color"));
	}

	private static List<(List<string> Selectors, HashSet<string> Properties)> Rules(string css) =>
	[
		.. Rule().Matches(css).Select(rule => (
			SelectorList(rule.Groups[1].Value),
			rule.Groups[2].Value.Split(';')
				.Select(declaration => declaration.Split(':')[0].Trim())
				.Where(property => property.Length > 0)
				.ToHashSet(StringComparer.Ordinal)))
	];

	// A comma inside :not() or :is() does not separate selectors.
	private static List<string> SelectorList(string head)
	{
		List<string> selectors = [];
		int depth = 0, start = 0;
		for (int i = 0; i < head.Length; i++)
		{
			switch (head[i])
			{
				case '(':
					depth++;
					break;
				case ')':
					depth--;
					break;
				case ',' when depth == 0:
					selectors.Add(Space().Replace(head[start..i], " ").Trim());
					start = i + 1;
					break;
			}
		}

		selectors.Add(Space().Replace(head[start..], " ").Trim());
		return selectors;
	}

	[GeneratedRegex(@"/\*.*?\*/", RegexOptions.Singleline)]
	private static partial Regex Comment();

	[GeneratedRegex(@"([^{}]+)\{([^{}]*)\}")]
	private static partial Regex Rule();

	[GeneratedRegex(@"^\.moka-btn--(filled|outlined|text|soft)\.moka-btn--\w+:(hover|active):not\(\.moka-btn--disabled\)$")]
	private static partial Regex ButtonState();

	[GeneratedRegex(@"\s+")]
	private static partial Regex Space();
}
