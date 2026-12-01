namespace Moka.Red.Feedback.Tests.Conventions;

/// <summary>
///     A placeholder is text, so it reads at 4.5:1 (WCAG 1.4.3). Every field's placeholder takes
///     <c>--moka-color-on-surface-tertiary</c>, the token for the faintest text that still reads, at full opacity: on the
///     original design they were on-surface at 0.4, 3.31:1 on Dark and 2.49:1 on Light. Full opacity is said each time,
///     since Firefox gives a placeholder an opacity of its own. A popup look's muted text may stand in front of it.
/// </summary>
public sealed partial class PlaceholderColorTests
{
	private const string Tertiary = "var(--moka-color-on-surface-tertiary)";

	[Fact]
	public void EveryPlaceholder_ReadsTheTertiaryTextAtFullOpacity()
	{
		List<string> found = [];
		foreach (string sheet in CssRules.ComponentStylesheets())
		{
			foreach (CssRule rule in CssRules.Read(sheet).Where(r => r.Selectors.Any(s => s.Contains("::placeholder", StringComparison.Ordinal))))
			{
				string? color = rule.Declarations.LastOrDefault(d => d.Property == "color").Value;
				string? opacity = rule.Declarations.LastOrDefault(d => d.Property == "opacity").Value;
				if (color is not (Tertiary or $"var(--moka-popup-muted, {Tertiary})") || opacity != "1")
				{
					found.Add($"{sheet}:{rule.Line}: color {color ?? "unset"}, opacity {opacity ?? "unset"}");
				}
			}
		}

		Assert.True(found.Count == 0, string.Join(Environment.NewLine, found));
	}

	// A Gate placeholder rule without one for the original design leaves that design to the browser's own placeholder,
	// a gray that isn't checked against the theme.
	[Fact]
	public void EveryNewDesignPlaceholder_HasOneForTheOriginalDesign()
	{
		List<string> found = [];
		foreach (string sheet in CssRules.ComponentStylesheets())
		{
			IReadOnlyList<CssRule> rules = CssRules.Read(sheet);
			HashSet<string> original =
				[.. rules.Where(r => !r.InGateBlock).SelectMany(r => r.Selectors).Where(s => s.Contains("::placeholder", StringComparison.Ordinal))];
			found.AddRange(rules.Where(r => r.InGateBlock)
				.SelectMany(r => r.Selectors)
				.Where(s => s.Contains("::placeholder", StringComparison.Ordinal) && s.StartsWith(".moka-gate ", StringComparison.Ordinal))
				.Where(s => !original.Contains(s[".moka-gate ".Length..]))
				.Select(s => $"{sheet}: {s}"));
		}

		Assert.True(found.Count == 0, string.Join(Environment.NewLine, found));
	}
}
