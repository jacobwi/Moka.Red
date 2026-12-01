using System.Text;
using System.Text.RegularExpressions;

namespace Moka.Red.Feedback.Tests.Conventions;

/// <summary>
///     Each component's Gate look is a block at the end of its stylesheet, with every selector under
///     <c>.moka-gate</c>, so the rules above it, which are the Matrix look, never move. Every value in the block
///     has to be a token, because three presets read those tokens at different sizes and colors.
/// </summary>
public sealed partial class GateRulesTests
{
	private const string Marker = "/* Gate look.";

	private static readonly string[] DevTools = ["Moka.Red.Diagnostics", "Moka.Red.ThemeGen"];

	[Fact]
	public void EverySelectorInAGateBlock_IsUnderTheGateClass()
	{
		List<string> found = [];
		foreach ((string file, string block) in GateBlocks())
		{
			string withoutComments = Comment().Replace(block, " ");
			foreach (Match rule in RuleHead().Matches(withoutComments))
			{
				string head = rule.Groups[1].Value;
				if (head.TrimStart().StartsWith('@'))
				{
					continue;
				}

				foreach (string selector in TopLevelSelectors(head))
				{
					if (!selector.StartsWith(".moka-gate", StringComparison.Ordinal) && !IsKeyframeStep(selector))
					{
						found.Add($"{file}: {selector}");
					}
				}
			}
		}

		Assert.True(found.Count == 0, string.Join(Environment.NewLine, found));
	}

	// Blazor puts the scope attribute on what sits before ::deep. On .moka-gate it can never match.
	[Fact]
	public void NoGateRule_PutsDeepRightAfterTheGateClass()
	{
		List<string> found = [.. GateBlocks().Where(b => DeepOnGate().IsMatch(b.Block)).Select(b => b.File)];

		Assert.True(found.Count == 0, string.Join(Environment.NewLine, found));
	}

	[Fact]
	public void NoGateRule_HardCodesAColor()
	{
		List<string> found = [];
		foreach ((string file, string block) in GateBlocks())
		{
			found.AddRange(HardCodedColors(block).Select(color => $"{file}: {color}"));
		}

		Assert.True(found.Count == 0, string.Join(Environment.NewLine, found));
	}

	// The check reads values with patterns, so it's shown each kind of color it has to find and each token form it has
	// to leave alone.
	[Theory]
	[InlineData(".moka-gate .x { color: #ef5350; }", true)]
	[InlineData(".moka-gate .x { color: rgba(0, 0, 0, 0.5); }", true)]
	[InlineData(".moka-gate .x { color: hsl(0 100% 50%); }", true)]
	[InlineData(".moka-gate .x { background: hsla(0, 100%, 50%, 0.5); }", true)]
	[InlineData(".moka-gate .x { background: hwb(0 0% 0%); }", true)]
	[InlineData(".moka-gate .x { color: lab(50 20 30); }", true)]
	[InlineData(".moka-gate .x { color: lch(50 30 120); }", true)]
	[InlineData(".moka-gate .x { color: oklab(0.6 0.1 0.1); }", true)]
	[InlineData(".moka-gate .x { box-shadow: 0 0 0 1px oklch(0.6 0.1 200); }", true)]
	[InlineData(".moka-gate .x { border-color: Crimson; }", true)]
	[InlineData(".moka-gate .x { --_tone: white; }", true)]
	[InlineData(".moka-gate .x { color: lab(from var(--moka-color-primary) l a b); }", false)]
	[InlineData(".moka-gate .x { color: oklch(from var(--moka-color-primary) calc(l + 0.05) c h); }", false)]
	[InlineData(".moka-gate .x { color: var(--moka-popup-color, white); }", false)]
	[InlineData(".moka-gate .x { background: color-mix(in oklab, var(--moka-color-primary) 20%, transparent); }", false)]
	[InlineData(".moka-gate .x { color: currentColor; background: transparent; border-color: inherit; fill: initial; stroke: unset; }", false)]
	[InlineData(".moka-gate .x { content: \"red\"; grid-area: center; }", false)]
	[InlineData(".moka-gate .moka-chip--red { color: var(--moka-color-error); }", false)]
	public void TheColorCheck_FindsEveryKindOfLiteral(string block, bool found) =>
		Assert.Equal(found, HardCodedColors(block).Any());

	// #hex and rgb() anywhere in a declaration, as before. The other color functions and named colors only outside var()
	// and strings, and a function only when it doesn't start with from: those forms read tokens.
	private static IEnumerable<string> HardCodedColors(string block)
	{
		string css = Comment().Replace(block, " ");
		foreach (Match match in HardCodedColor().Matches(css))
		{
			yield return match.Value;
		}

		foreach (Match body in RuleBody().Matches(css))
		{
			foreach (string declaration in body.Groups[1].Value.Split(';'))
			{
				int colon = declaration.IndexOf(':', StringComparison.Ordinal);
				if (colon <= 0)
				{
					continue;
				}

				string value = WithoutVar(QuotedString().Replace(declaration[(colon + 1)..], " "));
				if (ColorFunction().IsMatch(value) || NamedColor().IsMatch(value))
				{
					yield return declaration.Trim();
				}
			}
		}
	}

	private static string WithoutVar(string value)
	{
		StringBuilder kept = new();
		for (int i = 0; i < value.Length; i++)
		{
			if (string.CompareOrdinal(value, i, "var(", 0, 4) != 0)
			{
				kept.Append(value[i]);
				continue;
			}

			int depth = 0;
			for (i += 3; i < value.Length; i++)
			{
				depth += value[i] switch { '(' => 1, ')' => -1, _ => 0 };
				if (depth == 0)
				{
					break;
				}
			}

			kept.Append(' ');
		}

		return kept.ToString();
	}

	// 1px borders and 2px offsets are fine. Anything bigger has to follow the theme, so it reads a token.
	[Fact]
	public void NoGateRule_HardCodesAPixelSize()
	{
		List<string> found = [];
		foreach ((string file, string block) in GateBlocks())
		{
			foreach (Match match in LargePixelSize().Matches(Comment().Replace(block, " ")))
			{
				found.Add($"{file}: {match.Value}");
			}
		}

		Assert.True(found.Count == 0, string.Join(Environment.NewLine, found));
	}

	[Fact]
	public void TheCoreComponents_HaveAGateBlock()
	{
		string[] names = [.. GateBlocks().Select(b => Path.GetFileName(b.File))];

		foreach (string expected in new[]
		         {
			         "MokaButton.razor.css", "MokaTextField.razor.css", "MokaCard.razor.css", "MokaTable.razor.css",
			         "MokaDialog.razor.css", "MokaMenu.razor.css", "MokaTag.razor.css", "MokaAlert.razor.css"
		         })
		{
			Assert.Contains(expected, names);
		}
	}

	// moka-hover.js keeps one highlight: the row under the mouse or the keyboard's, whichever moved last. A rule
	// that lights either kind of row without reading data-moka-pointer draws two.
	[Fact]
	public void AListWithOneHighlight_KeepsItInTheGateBlock()
	{
		string src = FindSrc();
		int lists = 0;
		List<string> found = [];
		foreach ((string file, string block) in GateBlocks())
		{
			string text = File.ReadAllText(Path.Combine(src, file));
			string matrix = text[..text.IndexOf(Marker, StringComparison.Ordinal)];
			Match mouseRow = MouseRow().Match(matrix);
			Match keyboardRow = KeyboardRow().Match(matrix);
			if (!mouseRow.Success || !keyboardRow.Success)
			{
				continue;
			}

			lists++;
			string hovered = $"{mouseRow.Groups[1].Value}:hover";
			string focused = keyboardRow.Groups[1].Value;
			foreach (Match rule in RuleHead().Matches(Comment().Replace(block, " ")))
			{
				found.AddRange(TopLevelSelectors(rule.Groups[1].Value)
					.Where(s => s.Contains(hovered, StringComparison.Ordinal) || s.Contains(focused, StringComparison.Ordinal))
					.Where(s => !s.Contains("data-moka-pointer", StringComparison.Ordinal))
					.Select(s => $"{file}: {s}"));
			}
		}

		Assert.True(lists > 0, "No stylesheet reads data-moka-pointer any more, so this test checks nothing.");
		Assert.True(found.Count == 0, string.Join(Environment.NewLine, found));
	}

	// A comma inside :not() or :is() does not separate selectors.
	private static IEnumerable<string> TopLevelSelectors(string head)
	{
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
					yield return head[start..i].Trim();
					start = i + 1;
					break;
			}
		}

		yield return head[start..].Trim();
	}

	private static bool IsKeyframeStep(string selector) =>
		selector is "from" or "to" || selector.EndsWith('%');

	private static IEnumerable<(string File, string Block)> GateBlocks()
	{
		string src = FindSrc();
		foreach (string file in Directory.EnumerateFiles(src, "*.razor.css", SearchOption.AllDirectories))
		{
			string relative = Path.GetRelativePath(src, file);
			if (DevTools.Any(tool => relative.StartsWith(tool, StringComparison.Ordinal)) ||
			    relative.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal) ||
			    relative.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
			{
				continue;
			}

			string text = File.ReadAllText(file);
			int start = text.IndexOf(Marker, StringComparison.Ordinal);
			if (start >= 0)
			{
				yield return (relative, text[start..]);
			}
		}
	}

	private static string FindSrc()
	{
		for (DirectoryInfo? dir = new(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
		{
			string candidate = Path.Combine(dir.FullName, "src");
			if (Directory.Exists(Path.Combine(candidate, "Moka.Red.Core")))
			{
				return candidate;
			}
		}

		throw new DirectoryNotFoundException("Could not find the src folder above the test output.");
	}

	[GeneratedRegex(@"/\*.*?\*/", RegexOptions.Singleline)]
	private static partial Regex Comment();

	[GeneratedRegex(@"([^{}]+)\{")]
	private static partial Regex RuleHead();

	[GeneratedRegex(@"\[data-moka-pointer\]\s+(\.[\w-]+):hover")]
	private static partial Regex MouseRow();

	[GeneratedRegex(@":not\(\[data-moka-pointer\]\)\s+(\.[\w-]+)")]
	private static partial Regex KeyboardRow();

	[GeneratedRegex(@"\.moka-gate\s+::deep")]
	private static partial Regex DeepOnGate();

	[GeneratedRegex(@":[^;{}]*?(#[0-9a-fA-F]{3,8}\b|rgba?\()")]
	private static partial Regex HardCodedColor();

	[GeneratedRegex(@"\{([^{}]*)\}")]
	private static partial Regex RuleBody();

	[GeneratedRegex("\"[^\"]*\"|'[^']*'")]
	private static partial Regex QuotedString();

	[GeneratedRegex(@"(?<![\w-])(hsla?|hwb|lab|lch|oklab|oklch)\(\s*(?!from\b)", RegexOptions.IgnoreCase)]
	private static partial Regex ColorFunction();

	// The CSS named colors. transparent, currentColor and the global keywords aren't in it.
	[GeneratedRegex(@"(?<![\w-])(aliceblue|antiquewhite|aqua|aquamarine|azure|beige|bisque|black|blanchedalmond|blue|blueviolet|brown|burlywood|cadetblue|chartreuse|chocolate|coral|cornflowerblue|cornsilk|crimson|cyan|darkblue|darkcyan|darkgoldenrod|darkgray|darkgreen|darkgrey|darkkhaki|darkmagenta|darkolivegreen|darkorange|darkorchid|darkred|darksalmon|darkseagreen|darkslateblue|darkslategray|darkslategrey|darkturquoise|darkviolet|deeppink|deepskyblue|dimgray|dimgrey|dodgerblue|firebrick|floralwhite|forestgreen|fuchsia|gainsboro|ghostwhite|gold|goldenrod|gray|green|greenyellow|grey|honeydew|hotpink|indianred|indigo|ivory|khaki|lavender|lavenderblush|lawngreen|lemonchiffon|lightblue|lightcoral|lightcyan|lightgoldenrodyellow|lightgray|lightgreen|lightgrey|lightpink|lightsalmon|lightseagreen|lightskyblue|lightslategray|lightslategrey|lightsteelblue|lightyellow|lime|limegreen|linen|magenta|maroon|mediumaquamarine|mediumblue|mediumorchid|mediumpurple|mediumseagreen|mediumslateblue|mediumspringgreen|mediumturquoise|mediumvioletred|midnightblue|mintcream|mistyrose|moccasin|navajowhite|navy|oldlace|olive|olivedrab|orange|orangered|orchid|palegoldenrod|palegreen|paleturquoise|palevioletred|papayawhip|peachpuff|peru|pink|plum|powderblue|purple|rebeccapurple|red|rosybrown|royalblue|saddlebrown|salmon|sandybrown|seagreen|seashell|sienna|silver|skyblue|slateblue|slategray|slategrey|snow|springgreen|steelblue|tan|teal|thistle|tomato|turquoise|violet|wheat|white|whitesmoke|yellow|yellowgreen)(?![\w-])", RegexOptions.IgnoreCase)]
	private static partial Regex NamedColor();

	[GeneratedRegex(@"(?<![\d.])([3-9]|\d{2,})px\b")]
	private static partial Regex LargePixelSize();
}
