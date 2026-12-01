using System.Text;
using System.Text.RegularExpressions;

namespace Moka.Red.Feedback.Tests.Conventions;

/// <summary>
///     Forced colors (Windows High Contrast) drops every box-shadow, so a control whose only focus mark is a shadow,
///     <c>--moka-focus-ring</c> or any other, and whose outline is <c>none</c> shows no focus there at all. A transparent
///     outline draws nothing otherwise and takes the system's color under forced colors, so a focus rule that draws a
///     shadow declares an outline of its own that isn't <c>none</c>. Leaving it out left the outline to whatever else
///     matched: the page-wide ring or the browser's, drawn beside the ring, or another rule's <c>none</c>.
/// </summary>
public sealed partial class FocusOutlineTests
{
	[Fact]
	public void AFocusRuleThatDrawsAShadow_KeepsAnOutlineForcedColorsCanShow()
	{
		List<string> found = [];
		string src = FindSrc();
		foreach (string file in Directory.EnumerateFiles(src, "*.razor.css", SearchOption.AllDirectories))
		{
			string relative = Path.GetRelativePath(src, file);
			if (relative.StartsWith("Moka.Red.Diagnostics", StringComparison.Ordinal) || IsBuildOutput(relative))
			{
				continue;
			}

			string css = Comment().Replace(File.ReadAllText(file), " ");
			foreach (Match rule in Rule().Matches(css))
			{
				string head = rule.Groups[1].Value;
				string body = rule.Groups[2].Value;
				if (!head.Contains(":focus", StringComparison.Ordinal) || PseudoElement().IsMatch(head))
				{
					continue;
				}

				if (!body.Contains("--moka-focus-ring", StringComparison.Ordinal) && !(IsFocusRule(head) && DrawsAShadow(body)))
				{
					continue;
				}

				if (!Outline().IsMatch(body) || NoOutline().IsMatch(body))
				{
					found.Add($"{relative}: {string.Join(' ', head.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))}");
				}
			}
		}

		Assert.True(found.Count == 0, string.Join(Environment.NewLine, found));
	}

	// Every selector in the list is a focus state. A rule shared with :hover draws the hover look, so its shadow isn't the
	// focus mark, and a :focus inside :not() only rules focus out.
	private static bool IsFocusRule(string head) =>
		TopLevelSelectors(head).All(selector => WithoutNot(selector).Contains(":focus", StringComparison.Ordinal));

	private static bool DrawsAShadow(string body) =>
		BoxShadow().Matches(body).Any(shadow => shadow.Groups[1].Value.Trim() != "none");

	private static string WithoutNot(string selector)
	{
		StringBuilder kept = new();
		for (int i = 0; i < selector.Length; i++)
		{
			if (string.CompareOrdinal(selector, i, ":not(", 0, 5) != 0)
			{
				kept.Append(selector[i]);
				continue;
			}

			int depth = 0;
			for (i += 4; i < selector.Length; i++)
			{
				depth += selector[i] switch { '(' => 1, ')' => -1, _ => 0 };
				if (depth == 0)
				{
					break;
				}
			}
		}

		return kept.ToString();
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

	// The focus width is a token, so a focus outline written as a literal 2px wouldn't follow a theme that changes it.
	[Fact]
	public void AFocusOutline_TakesItsWidthFromTheToken()
	{
		List<string> found = [];
		string src = FindSrc();
		foreach (string file in Directory.EnumerateFiles(src, "*.css", SearchOption.AllDirectories))
		{
			string relative = Path.GetRelativePath(src, file);
			if (IsBuildOutput(relative))
			{
				continue;
			}

			string css = Comment().Replace(File.ReadAllText(file), " ");
			foreach (Match rule in Rule().Matches(css))
			{
				if (rule.Groups[1].Value.Contains(":focus", StringComparison.Ordinal) && LiteralFocusWidth().IsMatch(rule.Groups[2].Value))
				{
					found.Add($"{relative}: {string.Join(' ', rule.Groups[1].Value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))}");
				}
			}
		}

		Assert.True(found.Count == 0, string.Join(Environment.NewLine, found));
	}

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

	[GeneratedRegex(@"([^{}]+)\{([^{}]*)\}")]
	private static partial Regex Rule();

	[GeneratedRegex(@"::(?!deep)")]
	private static partial Regex PseudoElement();

	[GeneratedRegex(@"outline\s*:\s*(none|0)\s*(;|$)")]
	private static partial Regex NoOutline();

	[GeneratedRegex(@"(^|[;{\s])outline(-style|-width|-color)?\s*:")]
	private static partial Regex Outline();

	[GeneratedRegex(@"(?:^|[;{\s])box-shadow\s*:\s*([^;]*)")]
	private static partial Regex BoxShadow();

	[GeneratedRegex(@"(^|[;{\s])outline(-width)?\s*:[^;]*(?<![\w.-])2px")]
	private static partial Regex LiteralFocusWidth();
}
