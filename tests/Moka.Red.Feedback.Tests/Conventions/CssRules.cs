using System.Text.RegularExpressions;

namespace Moka.Red.Feedback.Tests.Conventions;

/// <summary>One rule of a stylesheet, innermost block only, so a rule inside a media query is found and the query is not.</summary>
internal sealed record CssRule(
	string File,
	int Index,
	int Line,
	IReadOnlyList<string> Selectors,
	IReadOnlyList<(string Property, string Value)> Declarations,
	bool InGateBlock)
{
	/// <summary>The color the rule gives the whole border, from the last <c>border</c> or <c>border-color</c> it sets.</summary>
	public string? BorderColor =>
		Declarations.LastOrDefault(d => d.Property is "border" or "border-color").Value;
}

/// <summary>
///     Reads the library's stylesheets as rules, for the convention tests that check what the browser would draw.
///     Selector specificity follows Selectors Level 4: <c>:not()</c>, <c>:is()</c> and <c>:has()</c> count as their
///     most specific argument and <c>:where()</c> counts nothing. The scope attribute Blazor adds to every rule of a
///     stylesheet is left out, since it adds the same to all of them.
/// </summary>
internal static partial class CssRules
{
	private const string GateMarker = "/* Gate look.";

	private static readonly string[] DevTools = ["Moka.Red.Diagnostics", "Moka.Red.ThemeGen"];

	public static string Src { get; } = FindSrc();

	/// <summary>Every component stylesheet under src, relative to it, but the dev tools'.</summary>
	public static IEnumerable<string> ComponentStylesheets() =>
		Directory.EnumerateFiles(Src, "*.razor.css", SearchOption.AllDirectories)
			.Select(file => Path.GetRelativePath(Src, file))
			.Where(relative => !IsBuildOutput(relative) && !DevTools.Any(tool => relative.StartsWith(tool, StringComparison.Ordinal)));

	public static bool IsBuildOutput(string relative) =>
		relative.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal) ||
		relative.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.Ordinal);

	public static IReadOnlyList<CssRule> Read(string relative)
	{
		string text = File.ReadAllText(Path.Combine(Src, relative));
		int gate = text.IndexOf(GateMarker, StringComparison.Ordinal);
		string css = Comment().Replace(text, match => Regex.Replace(match.Value, @"[^\n]", " "));

		List<CssRule> rules = [];
		foreach (Match rule in Rule().Matches(css))
		{
			string head = rule.Groups["selectors"].Value;
			int start = rule.Index + (head.Length - head.TrimStart().Length);
			List<(string, string)> declarations = [];
			foreach (string declaration in rule.Groups["body"].Value.Split(';'))
			{
				int colon = declaration.IndexOf(':', StringComparison.Ordinal);
				if (colon > 0)
				{
					declarations.Add((declaration[..colon].Trim(), Normalize(declaration[(colon + 1)..])));
				}
			}

			rules.Add(new CssRule(relative, rules.Count, css[..start].Count(c => c == '\n') + 1,
				[.. SplitSelectors(head).Select(Normalize)], declarations, gate >= 0 && start > gate));
		}

		return rules;
	}

	/// <summary>A selector list split at its own commas, so <c>:is(a, b)</c> stays whole.</summary>
	public static IEnumerable<string> SplitSelectors(string list)
	{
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
					yield return list[start..i].Trim();
					start = i + 1;
					break;
			}
		}

		yield return list[start..].Trim();
	}

	/// <summary>The last compound of a selector, the element the rule styles.</summary>
	public static string Subject(string selector)
	{
		int depth = 0;
		for (int i = selector.Length - 1; i >= 0; i--)
		{
			char c = selector[i];
			if (c == ')')
			{
				depth++;
			}
			else if (c == '(')
			{
				depth--;
			}
			else if (depth == 0 && (c is ' ' or '>' or '+' or '~'))
			{
				return selector[(i + 1)..];
			}
		}

		return selector;
	}

	/// <summary>The classes a compound names outside its functional pseudo-classes.</summary>
	public static IReadOnlyList<string> Classes(string compound) =>
		[.. ClassName().Matches(WithoutArguments(compound)).Select(m => m.Groups[1].Value)];

	/// <summary>The selector without its functional pseudo-classes' arguments, so what they exclude reads as absent.</summary>
	public static string WithoutArguments(string selector)
	{
		System.Text.StringBuilder kept = new();
		int depth = 0;
		foreach (char c in selector)
		{
			if (c == '(')
			{
				depth++;
			}

			if (depth == 0)
			{
				kept.Append(c);
			}

			if (c == ')')
			{
				depth--;
			}
		}

		return kept.ToString();
	}

	public static (int Ids, int Classes, int Types) Specificity(string selector)
	{
		int ids = 0, classes = 0, types = 0;
		int i = 0;
		while (i < selector.Length)
		{
			char c = selector[i];
			if (c == '#')
			{
				ids++;
				i = SkipName(selector, i + 1);
			}
			else if (c == '.')
			{
				classes++;
				i = SkipName(selector, i + 1);
			}
			else if (c == '[')
			{
				classes++;
				i = selector.IndexOf(']', i) + 1;
			}
			else if (c == ':' && i + 1 < selector.Length && selector[i + 1] == ':')
			{
				int end = SkipName(selector, i + 2);
				if (selector[(i + 2)..end] != "deep")
				{
					types++;
				}

				i = end < selector.Length && selector[end] == '(' ? Close(selector, end) + 1 : end;
			}
			else if (c == ':')
			{
				int end = SkipName(selector, i + 1);
				string name = selector[(i + 1)..end];
				if (end < selector.Length && selector[end] == '(')
				{
					int close = Close(selector, end);
					string arguments = selector[(end + 1)..close];
					if (name is "not" or "is" or "has" or "matches")
					{
						(int, int, int) most = SplitSelectors(arguments).Select(Specificity).Max();
						ids += most.Item1;
						classes += most.Item2;
						types += most.Item3;
					}
					else if (name != "where")
					{
						classes++;
					}

					i = close + 1;
				}
				else
				{
					classes++;
					i = end;
				}
			}
			else if (char.IsLetter(c))
			{
				types++;
				i = SkipName(selector, i);
			}
			else
			{
				i++;
			}
		}

		return (ids, classes, types);
	}

	private static int SkipName(string text, int i)
	{
		while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] is '-' or '_' or '\\'))
		{
			i++;
		}

		return i;
	}

	private static int Close(string text, int open)
	{
		int depth = 0;
		for (int i = open; i < text.Length; i++)
		{
			if (text[i] == '(')
			{
				depth++;
			}
			else if (text[i] == ')' && --depth == 0)
			{
				return i;
			}
		}

		return text.Length - 1;
	}

	private static string Normalize(string text) => Whitespace().Replace(text.Trim(), " ");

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

	[GeneratedRegex(@"(?<selectors>[^{}]+)\{(?<body>[^{}]*)\}")]
	private static partial Regex Rule();

	[GeneratedRegex(@"\s+")]
	private static partial Regex Whitespace();

	[GeneratedRegex(@"\.([\w-]+)")]
	private static partial Regex ClassName();
}
