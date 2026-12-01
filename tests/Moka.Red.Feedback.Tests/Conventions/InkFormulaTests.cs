using System.Text.RegularExpressions;

namespace Moka.Red.Feedback.Tests.Conventions;

// Black or white ink on a color the app or theme picks (chart marks, heatmap cells, own-color avatars, swatch checks) is
// chosen at CIE lightness 49.4, where both have the same WCAG contrast. Lab's own lightness isn't WCAG's luminance, so
// on a saturated blue it picked white at 4.37:1 where black gave 4.80:1. Every such formula reads the lightness of a
// gray with the color's luminance (Y in XYZ-D65 at the white point), as the chart marks do.
public sealed partial class InkFormulaTests
{
	private const string LuminanceGray = "xyz-d65 calc(y * 0.9505) y calc(y * 1.0891)";

	[Fact]
	public void EveryBlackOrWhiteInk_ReadsTheLuminanceGray()
	{
		string src = FindSrc();
		List<string> wrong = [];
		foreach (string file in Directory.EnumerateFiles(src, "*.css", SearchOption.AllDirectories))
		{
			string relative = Path.GetRelativePath(src, file);
			if (IsBuildOutput(relative))
			{
				continue;
			}

			string css = File.ReadAllText(file).ReplaceLineEndings("\n");
			foreach (Match declaration in Declaration().Matches(css))
			{
				string value = Regex.Replace(declaration.Groups["value"].Value, @"\s+", " ");
				if (value.Contains("clamp(0, (49.4", StringComparison.Ordinal) && !value.Contains(LuminanceGray, StringComparison.Ordinal))
				{
					int line = css.AsSpan(0, declaration.Index).Count('\n') + 1;
					wrong.Add($"{relative}:{line}: {value}");
				}
			}
		}

		Assert.Empty(wrong);
	}

	private static bool IsBuildOutput(string relative) =>
		relative.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal) ||
		relative.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.Ordinal);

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

	[GeneratedRegex(@"(?<![\w-])(?:color|background-color|fill|--[\w-]+)\s*:\s*(?<value>lab\(from[^;{}]*);")]
	private static partial Regex Declaration();
}
