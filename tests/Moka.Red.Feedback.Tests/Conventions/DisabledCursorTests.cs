using System.Text.RegularExpressions;

namespace Moka.Red.Feedback.Tests.Conventions;

// An element with pointer-events: none is never under the pointer, so the browser draws the cursor of whatever is
// beneath it and a not-allowed cursor beside it never shows.
public sealed partial class DisabledCursorTests
{
	[Fact]
	public void NoRule_SetsANotAllowedCursorOnAnElementThePointerPassesThrough()
	{
		string src = FindSrc();
		List<string> found = [];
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
				string body = rule.Groups["body"].Value;
				if (NotAllowed().IsMatch(body) && NoPointerEvents().IsMatch(body))
				{
					found.Add($"{relative}: {string.Join(' ', rule.Groups["selectors"].Value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))}");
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

	[GeneratedRegex(@"(?<selectors>[^{}]+)\{(?<body>[^{}]*)\}")]
	private static partial Regex Rule();

	[GeneratedRegex(@"(^|[;\s])cursor\s*:\s*not-allowed")]
	private static partial Regex NotAllowed();

	[GeneratedRegex(@"(^|[;\s])pointer-events\s*:\s*none")]
	private static partial Regex NoPointerEvents();
}
