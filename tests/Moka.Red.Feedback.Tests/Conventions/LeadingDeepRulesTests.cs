using System.Text.RegularExpressions;

namespace Moka.Red.Feedback.Tests.Conventions;

/// <summary>
///     CSS isolation puts the scope attribute on what sits before <c>::deep</c>, and a rule that starts with it gets the
///     attribute on its own, so <c>::deep .x .y</c> compiles to <c>[b-xyz] .x .y</c> and needs an element of the
///     component's own markup above <c>.x</c>. When the component's outermost node is another component (a field drawn
///     in <c>MokaFieldWrapper</c>), that element is the other component's and carries its scope, so the rule never
///     matches: five fields' error borders never showed this way. Such a component anchors its rules on an element of
///     its own instead.
/// </summary>
public sealed partial class LeadingDeepRulesTests
{
	private const string TemplateMarker = "@template";

	private static readonly string[] DevTools = ["Moka.Red.Diagnostics"];

	// Components that draw no element of their own, so what they hold is the outermost markup.
	private static readonly string[] Transparent = ["CascadingValue", "text"];

	private static readonly HashSet<string> VoidElements = new(StringComparer.OrdinalIgnoreCase)
	{
		"area", "base", "br", "col", "embed", "hr", "img", "input", "link", "meta", "source", "track", "wbr"
	};

	[Fact]
	public void AComponentInsideAnotherComponent_StartsNoRuleWithDeep()
	{
		List<string> found = [];
		foreach ((string file, List<string> roots, string css) in Components())
		{
			if (roots.Count == 0 || !roots.All(IsComponent))
			{
				continue;
			}

			foreach (Match rule in RuleHead().Matches(Comment().Replace(css, " ")))
			{
				found.AddRange(TopLevelSelectors(rule.Groups[1].Value)
					.Where(selector => selector.StartsWith("::deep", StringComparison.Ordinal))
					.Select(selector => $"{file}: {Squash(selector)}"));
			}
		}

		Assert.True(found.Count == 0, string.Join(Environment.NewLine, found));
	}

	// The check reads markup with a small scanner. If it stopped finding the outermost nodes, the test above would pass
	// while checking nothing.
	[Theory]
	[InlineData("MokaCurrencyInput.razor", "MokaFieldWrapper")]
	[InlineData("MokaDatePicker.razor", "MokaFieldWrapper")]
	[InlineData("MokaMenu.razor", "nav")]
	[InlineData("MokaToggleGroupItem.razor", "button")]
	public void TheCheck_FindsTheOutermostNode(string razor, string root)
	{
		(_, List<string> roots, _) = Components().Single(c => Path.GetFileName(c.File) == Path.ChangeExtension(razor, ".razor.css"));

		Assert.Contains(root, roots);
	}

	private static bool IsComponent(string tag) => char.IsUpper(tag[0]);

	private static IEnumerable<(string File, List<string> Roots, string Css)> Components()
	{
		string src = FindSrc();
		foreach (string css in Directory.EnumerateFiles(src, "*.razor.css", SearchOption.AllDirectories))
		{
			string relative = Path.GetRelativePath(src, css);
			string razor = css[..^".css".Length];
			if (DevTools.Any(tool => relative.StartsWith(tool, StringComparison.Ordinal)) || IsBuildOutput(relative) || !File.Exists(razor))
			{
				continue;
			}

			yield return (relative, OutermostNodes(File.ReadAllText(razor)), File.ReadAllText(css));
		}
	}

	// The tags at the top of the markup, with @if and @foreach blocks looked through and components that draw no
	// element of their own (CascadingValue) opened up.
	private static List<string> OutermostNodes(string razor)
	{
		string markup = RazorComment().Replace(razor, " ");
		markup = HtmlComment().Replace(markup, " ");
		markup = Directive().Replace(markup, " ");
		markup = RemoveBlocks(markup, CodeBlock());
		markup = RemoveBlocks(markup, StatementBlock());

		List<string> roots = [];
		Stack<string> open = new();
		for (int i = 0; i < markup.Length; i++)
		{
			if (markup[i] != '<' || i + 1 >= markup.Length)
			{
				continue;
			}

			bool closing = markup[i + 1] == '/';
			int nameStart = closing ? i + 2 : i + 1;
			int nameEnd = nameStart;
			while (nameEnd < markup.Length && (char.IsLetterOrDigit(markup[nameEnd]) || markup[nameEnd] is '.' or '-' or ':'))
			{
				nameEnd++;
			}

			if (nameEnd == nameStart || !char.IsLetter(markup[nameStart]))
			{
				continue;
			}

			string name = markup[nameStart..nameEnd];
			// A Razor template (@<text>...</text>) is a fragment drawn wherever the code puts it, not the outermost markup.
			bool template = i > 0 && markup[i - 1] == '@';
			int end = EndOfTag(markup, nameEnd);
			bool selfClosing = !closing && markup[end - 1] == '/';
			i = end;

			if (closing)
			{
				if (open.Count > 0)
				{
					open.Pop();
				}

				continue;
			}

			bool outermost = !template && open.All(tag => Transparent.Contains(tag, StringComparer.Ordinal));
			if (outermost && !Transparent.Contains(name, StringComparer.Ordinal))
			{
				roots.Add(name);
			}

			if (!selfClosing && !VoidElements.Contains(name))
			{
				open.Push(template ? TemplateMarker : name);
			}
		}

		return roots;
	}

	// The closing '>' of a tag, outside quotes and parentheses, so a lambda in an attribute doesn't end it.
	private static int EndOfTag(string markup, int from)
	{
		char quote = '\0';
		int depth = 0;
		for (int i = from; i < markup.Length; i++)
		{
			char c = markup[i];
			if (quote != '\0')
			{
				if (c == quote)
				{
					quote = '\0';
				}
			}
			else if (c is '"' or '\'')
			{
				quote = c;
			}
			else if (c == '(')
			{
				depth++;
			}
			else if (c == ')')
			{
				depth--;
			}
			else if (c == '>' && depth == 0)
			{
				return i;
			}
		}

		return markup.Length - 1;
	}

	// Removes each block a pattern starts, to its matching brace, since C# in it can look like markup (List<string>).
	private static string RemoveBlocks(string markup, Regex start)
	{
		for (Match match = start.Match(markup); match.Success; match = start.Match(markup))
		{
			int depth = 0;
			int end = markup.Length;
			for (int i = match.Index + match.Length - 1; i < markup.Length; i++)
			{
				if (markup[i] == '{')
				{
					depth++;
				}
				else if (markup[i] == '}' && --depth == 0)
				{
					end = i + 1;
					break;
				}
			}

			markup = markup[..match.Index] + markup[end..];
		}

		return markup;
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

	private static string Squash(string text) => Space().Replace(text, " ").Trim();

	private static bool IsBuildOutput(string relative) =>
		relative.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
		|| relative.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.Ordinal);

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

	[GeneratedRegex(@"@\*.*?\*@", RegexOptions.Singleline)]
	private static partial Regex RazorComment();

	[GeneratedRegex(@"<!--.*?-->", RegexOptions.Singleline)]
	private static partial Regex HtmlComment();

	[GeneratedRegex(@"^\s*@(using|namespace|inherits|implements|inject|attribute|typeparam|page|layout|rendermode|preservewhitespace)\b.*$", RegexOptions.Multiline)]
	private static partial Regex Directive();

	[GeneratedRegex(@"@(code|functions)\s*\{")]
	private static partial Regex CodeBlock();

	[GeneratedRegex(@"@\{")]
	private static partial Regex StatementBlock();

	[GeneratedRegex(@"\s+")]
	private static partial Regex Space();
}
