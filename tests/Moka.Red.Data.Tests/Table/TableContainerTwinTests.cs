using System.Text.RegularExpressions;

namespace Moka.Red.Data.Tests.Table;

/// <summary>
///     The phone list, the list look's wide spacing and the pins' release are written twice in the table's stylesheet: under
///     a window media query for <c>PhoneListBy</c> Window, and under the <c>moka-table</c> container query for Container,
///     where the table and its wrapper carry the container classes in place of the window ones. Each window block is
///     followed at once by its twin, rule for rule, so the cascade is the same either way, and a rule outside the blocks
///     that names a window class names the container class beside it.
/// </summary>
public sealed partial class TableContainerTwinTests
{
	private static readonly Dictionary<string, string> Twins = new(StringComparer.Ordinal)
	{
		["@media (max-width: 720px)"] = "@container moka-table (width <= 720px)",
		["@media (min-width: 721px)"] = "@container moka-table (width > 720px)"
	};

	private static readonly List<CssRule> Rules =
		Parse(Comment().Replace(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Css", "MokaTable.razor.css")), " "));

	[Fact]
	public void EveryWindowBlock_IsFollowedByItsContainerTwin()
	{
		List<List<CssRule>> blocks = Blocks();
		List<string> problems = [];
		int windowBlocks = 0;
		for (int i = 0; i < blocks.Count; i++)
		{
			List<CssRule> block = blocks[i];
			if (block[0].AtRules.Count != 1 || !Twins.TryGetValue(block[0].AtRules[0], out string? twinQuery)
			                                || !block.Any(rule => WindowClass().IsMatch(rule.Selectors)))
			{
				continue;
			}

			windowBlocks++;
			List<CssRule>? twin = i + 1 < blocks.Count ? blocks[i + 1] : null;
			if (twin is null || twin[0].AtRules.Count != 1 || twin[0].AtRules[0] != twinQuery)
			{
				problems.Add($"{block[0].AtRules[0]} starting {Squash(block[0].Selectors)} has no {twinQuery} block after it.");
				continue;
			}

			if (twin.Count != block.Count)
			{
				problems.Add($"{twinQuery} after {Squash(block[0].Selectors)} has {twin.Count} rules for {block.Count}.");
				continue;
			}

			for (int r = 0; r < block.Count; r++)
			{
				if (!SelectorList(twin[r].Selectors).SequenceEqual(SelectorList(Mapped(block[r].Selectors))) ||
				    !twin[r].Declarations.SequenceEqual(block[r].Declarations))
				{
					problems.Add($"{Squash(twin[r].Selectors)} is not the twin of {Squash(block[r].Selectors)}.");
				}
			}
		}

		Assert.Equal(3, windowBlocks);
		Assert.True(problems.Count == 0, string.Join("\n", problems));
	}

	[Fact]
	public void NoContainerRule_StandsWithoutAWindowRule()
	{
		List<List<CssRule>> blocks = Blocks();
		List<string> orphans = [];
		for (int i = 0; i < blocks.Count; i++)
		{
			List<CssRule> block = blocks[i];
			bool twinBlock = block[0].AtRules.Count == 1 && Twins.ContainsValue(block[0].AtRules[0]);
			if (!twinBlock || !block.Any(rule => ContainerClass().IsMatch(rule.Selectors)))
			{
				continue;
			}

			List<CssRule>? window = i > 0 ? blocks[i - 1] : null;
			if (window is null || window[0].AtRules.Count != 1 || Twins.GetValueOrDefault(window[0].AtRules[0]) != block[0].AtRules[0])
			{
				orphans.Add($"{block[0].AtRules[0]} starting {Squash(block[0].Selectors)}");
			}
		}

		Assert.True(orphans.Count == 0, "Container blocks with no window block before them:\n" + string.Join("\n", orphans));
	}

	[Fact]
	public void ARuleOutsideTheBlocks_NamesBothClasses()
	{
		List<string> missing = [];
		foreach (CssRule rule in Rules.Where(static rule => rule.AtRules.Count == 0))
		{
			List<string> selectors = SelectorList(rule.Selectors);
			foreach (string selector in selectors.Where(selector => WindowClass().IsMatch(selector)))
			{
				if (!selectors.Contains(Mapped(selector), StringComparer.Ordinal))
				{
					missing.Add(selector);
				}
			}

			foreach (string selector in selectors.Where(selector => ContainerClass().IsMatch(selector)))
			{
				if (selector != ".moka-table-wrapper--container-phone" && !selectors.Contains(Unmapped(selector), StringComparer.Ordinal))
				{
					missing.Add(selector);
				}
			}
		}

		Assert.True(missing.Count == 0, "No twin in the same rule:\n" + string.Join("\n", missing));
	}

	[Fact]
	public void TheContainer_IsDeclaredOnTheContainerWrapper() =>
		Assert.Contains(Rules, static rule => rule.AtRules.Count == 0
		                                      && rule.Selectors.Trim() == ".moka-table-wrapper--container-phone"
		                                      && rule.Declarations.Contains("container: moka-table / inline-size"));

	// Runs of rules that share their at-rules, in file order, so a block is followed by what comes right after it.
	private static List<List<CssRule>> Blocks()
	{
		List<List<CssRule>> blocks = [];
		foreach (CssRule rule in Rules)
		{
			if (blocks.Count > 0 && blocks[^1][0].Block == rule.Block)
			{
				blocks[^1].Add(rule);
			}
			else
			{
				blocks.Add([rule]);
			}
		}

		return blocks;
	}

	private static string Mapped(string selectors) =>
		WindowList().Replace(WindowPhone().Replace(WindowWrapper().Replace(selectors, ".moka-table-wrapper--container-phone"),
			".moka-table--container-phone"), ".moka-table--container-list");

	private static string Unmapped(string selectors) => selectors
		.Replace(".moka-table-wrapper--container-phone", ".moka-table-wrapper--phone", StringComparison.Ordinal)
		.Replace(".moka-table--container-phone", ".moka-table--phone", StringComparison.Ordinal)
		.Replace(".moka-table--container-list", ".moka-table--list", StringComparison.Ordinal);

	// Style rules with the at-rules around them, and the block that holds them: a top-level at-rule, or a run of
	// top-level rules between two of them.
	private static List<CssRule> Parse(string css)
	{
		List<CssRule> rules = [];
		Stack<(string Prelude, int BodyStart, int Block)> open = new();
		int preludeStart = 0;
		int block = 0;
		for (int i = 0; i < css.Length; i++)
		{
			switch (css[i])
			{
				case '{':
					string prelude = Squash(css[preludeStart..i]);
					if (open.Count == 0 && prelude.StartsWith('@'))
					{
						block++;
					}

					open.Push((prelude, i + 1, open.Count == 0 ? block : open.Peek().Block));
					preludeStart = i + 1;
					break;
				case '}' when open.Count > 0:
					(string head, int bodyStart, int owner) = open.Pop();
					if (!head.StartsWith('@'))
					{
						List<string> atRules = [.. open.Reverse().Select(static o => o.Prelude)];
						rules.Add(new CssRule(head, atRules, Declarations(css[bodyStart..i]), owner));
					}
					else if (open.Count == 0)
					{
						block++;
					}

					preludeStart = i + 1;
					break;
				case ';':
					preludeStart = i + 1;
					break;
			}
		}

		return rules;
	}

	private static List<string> Declarations(string body) =>
	[
		.. body.Split(';').Select(Squash).Where(static declaration => declaration.Length > 0)
	];

	private static List<string> SelectorList(string list)
	{
		List<string> selectors = [];
		int depth = 0, start = 0;
		for (int i = 0; i < list.Length; i++)
		{
			switch (list[i])
			{
				case '(':
					depth++;
					break;
				case ')':
					depth--;
					break;
				case ',' when depth == 0:
					selectors.Add(Squash(list[start..i]));
					start = i + 1;
					break;
			}
		}

		selectors.Add(Squash(list[start..]));
		return selectors;
	}

	private static string Squash(string text) => Whitespace().Replace(text, " ").Trim();

	[GeneratedRegex(@"/\*.*?\*/", RegexOptions.Singleline)]
	private static partial Regex Comment();

	[GeneratedRegex(@"\s+")]
	private static partial Regex Whitespace();

	[GeneratedRegex(@"\.moka-table(?:-wrapper)?--(?:phone|list)(?![\w-])")]
	private static partial Regex WindowClass();

	[GeneratedRegex(@"\.moka-table(?:-wrapper)?--container-(?:phone|list)(?![\w-])")]
	private static partial Regex ContainerClass();

	[GeneratedRegex(@"\.moka-table-wrapper--phone(?![\w-])")]
	private static partial Regex WindowWrapper();

	[GeneratedRegex(@"\.moka-table--phone(?![\w-])")]
	private static partial Regex WindowPhone();

	[GeneratedRegex(@"\.moka-table--list(?![\w-])")]
	private static partial Regex WindowList();

	private sealed record CssRule(string Selectors, List<string> AtRules, List<string> Declarations, int Block);
}
