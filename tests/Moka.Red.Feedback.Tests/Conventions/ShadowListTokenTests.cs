using System.Text.RegularExpressions;
using Moka.Red.Core.Theming;

namespace Moka.Red.Feedback.Tests.Conventions;

// `none` is a whole box-shadow value, never one shadow of a list, so `0 0 0 1px red, var(--t)` with --t at none is
// invalid at computed-value time and the browser draws no shadow at all: the color picker's handles lost their ring on
// every dark preset, and under WithElevation(Line) focus rings went with the popup shadow they were listed beside.
public sealed partial class ShadowListTokenTests
{
	private static readonly MokaTheme[] Presets =
	[
		MokaTheme.Red, MokaTheme.RedLight, MokaTheme.Gate, MokaTheme.GateLight, MokaTheme.Crisp, MokaTheme.CrispLight,
		MokaTheme.Matrix, MokaTheme.MatrixLight, MokaTheme.Ember, MokaTheme.EmberLight, MokaTheme.Dark, MokaTheme.Light
	];

	[Fact]
	public void NoShadowList_ReadsATokenThatCanBeNone()
	{
		string src = FindSrc();
		HashSet<string> canBeNone = TokensThatCanBeNone(src);
		List<string> wrong = [];
		foreach (string file in Stylesheets(src))
		{
			string text = File.ReadAllText(file);
			foreach (Match declaration in BoxShadow().Matches(text))
			{
				string value = declaration.Groups["value"].Value;
				if (!HasTopLevelComma(value))
				{
					continue;
				}

				foreach (Match read in TokenRead().Matches(value))
				{
					if (canBeNone.Contains(read.Groups["name"].Value))
					{
						int line = text.AsSpan(0, declaration.Index).Count('\n') + 1;
						wrong.Add($"{Path.GetRelativePath(src, file)}:{line}: {read.Groups["name"].Value}");
					}
				}
			}
		}

		Assert.Empty(wrong);
	}

	[Fact]
	public void NoShadowToken_IsNone_InAnyPresetOrElevation()
	{
		List<string> wrong = [];
		foreach (MokaTheme preset in Presets)
		{
			foreach (MokaElevation elevation in Enum.GetValues<MokaElevation>())
			{
				foreach ((string name, string value) in preset.WithElevation(elevation).ToTokenMap())
				{
					if (name.StartsWith("--moka-shadow-", StringComparison.Ordinal) && name != "--moka-shadow-0" &&
					    value.Trim().Equals("none", StringComparison.OrdinalIgnoreCase))
					{
						wrong.Add($"{(preset.IsDark ? "dark" : "light")} {preset.Look} {elevation}: {name}");
					}
				}
			}
		}

		Assert.Empty(wrong.Distinct());
	}

	private static HashSet<string> TokensThatCanBeNone(string src)
	{
		HashSet<string> names = new(StringComparer.Ordinal);
		foreach (MokaTheme preset in Presets)
		{
			foreach (MokaElevation elevation in Enum.GetValues<MokaElevation>())
			{
				foreach ((string name, string value) in preset.WithElevation(elevation).ToTokenMap())
				{
					if (value.Trim().Equals("none", StringComparison.OrdinalIgnoreCase))
					{
						names.Add(name);
					}
				}
			}
		}

		foreach (string file in Stylesheets(src))
		{
			foreach (Match declaration in NoneDeclaration().Matches(File.ReadAllText(file)))
			{
				names.Add(declaration.Groups["name"].Value);
			}
		}

		return names;
	}

	private static bool HasTopLevelComma(string value)
	{
		int depth = 0;
		foreach (char c in value)
		{
			switch (c)
			{
				case '(':
					depth++;
					break;
				case ')':
					depth--;
					break;
				case ',' when depth == 0:
					return true;
			}
		}

		return false;
	}

	private static IEnumerable<string> Stylesheets(string src) =>
		Directory.EnumerateFiles(src, "*.css", SearchOption.AllDirectories)
			.Where(file => !IsBuildOutput(Path.GetRelativePath(src, file)));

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

	[GeneratedRegex(@"(?<![\w-])box-shadow\s*:\s*(?<value>[^;{}]+);")]
	private static partial Regex BoxShadow();

	[GeneratedRegex(@"var\(\s*(?<name>--moka-[a-z0-9-]+)")]
	private static partial Regex TokenRead();

	[GeneratedRegex(@"(?<name>--moka-[a-z0-9-]+)\s*:\s*none\s*[;}]")]
	private static partial Regex NoneDeclaration();
}
