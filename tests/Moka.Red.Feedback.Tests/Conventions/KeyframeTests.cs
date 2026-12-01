using System.Text.RegularExpressions;

namespace Moka.Red.Feedback.Tests.Conventions;

// An animation is declared once, in moka.css when more than one stylesheet draws it. CSS isolation renames only the
// keyframes a scoped stylesheet declares itself, so a scoped rule reaches a moka.css keyframe by its plain name.
// Fourteen stylesheets each declared the same fade, and six declared moka.css's turn again under names of their own.
public sealed partial class KeyframeTests
{
	[Fact]
	public void NoTwoKeyframes_DrawTheSameAnimation()
	{
		List<string> found = [];
		foreach (IGrouping<string, Keyframe> same in AllKeyframes().GroupBy(keyframe => keyframe.Body, StringComparer.Ordinal))
		{
			List<Keyframe> copies = [.. same];
			if (copies.Count > 1 && !IsRestartPair(copies))
			{
				found.Add(string.Join(", ", copies.Select(copy => $"{copy.File} {copy.Name}")));
			}
		}

		Assert.True(found.Count == 0, string.Join(Environment.NewLine, found));
	}

	[Fact]
	public void EveryAnimationName_IsDeclaredInItsOwnStylesheetOrInMokaCss()
	{
		string src = FindSrc();
		HashSet<string> shared = [.. KeyframesIn(Path.Combine(src, "Moka.Red.Core", "wwwroot", "moka.css"), "moka.css").Select(keyframe => keyframe.Name)];
		List<string> missing = [];
		foreach (string file in Stylesheets(src).Where(file => file.EndsWith(".razor.css", StringComparison.Ordinal)))
		{
			string relative = Path.GetRelativePath(src, file);
			HashSet<string> own = [.. KeyframesIn(file, relative).Select(keyframe => keyframe.Name)];
			string css = Comment().Replace(File.ReadAllText(file), " ");
			foreach (Match animation in Animation().Matches(css))
			{
				string value = VarCall().Replace(animation.Groups["value"].Value, " ");
				missing.AddRange(LibraryName().Matches(value)
					.Select(name => name.Value)
					.Where(name => !own.Contains(name) && !shared.Contains(name))
					.Select(name => $"{relative}: {name}"));
			}
		}

		Assert.True(missing.Count == 0, string.Join(Environment.NewLine, missing));
	}

	// A rule that switches between two copies under different names restarts the animation, so a pair named x-a and
	// x-b in one stylesheet is on purpose.
	private static bool IsRestartPair(List<Keyframe> copies) =>
		copies is [var first, var second]
		&& first.File == second.File
		&& first.Name.EndsWith("-a", StringComparison.Ordinal)
		&& second.Name == first.Name[..^2] + "-b";

	private static IEnumerable<Keyframe> AllKeyframes()
	{
		string src = FindSrc();
		return Stylesheets(src).SelectMany(file => KeyframesIn(file, Path.GetRelativePath(src, file)));
	}

	// Diagnostics keeps a look of its own apart from the theme, and moka-boot.css draws before Blazor or any other
	// stylesheet has loaded, so both keep their own copies.
	private static IEnumerable<string> Stylesheets(string src) =>
		Directory.EnumerateFiles(src, "*.css", SearchOption.AllDirectories)
			.Where(file =>
			{
				string relative = Path.GetRelativePath(src, file);
				return !IsBuildOutput(relative)
					&& !relative.StartsWith("Moka.Red.Diagnostics", StringComparison.Ordinal)
					&& Path.GetFileName(file) != "moka-boot.css";
			});

	private static IEnumerable<Keyframe> KeyframesIn(string file, string relative)
	{
		string css = Comment().Replace(File.ReadAllText(file), " ");
		foreach (Match start in KeyframesStart().Matches(css))
		{
			int depth = 1;
			int end = start.Index + start.Length;
			while (depth > 0)
			{
				depth += css[end] switch { '{' => 1, '}' => -1, _ => 0 };
				end++;
			}

			yield return new Keyframe(relative, start.Groups["name"].Value, Normalise(css[(start.Index + start.Length)..(end - 1)]));
		}
	}

	// Frames in offset order, each with its offsets and its declarations sorted, so whitespace, from and to against
	// 0% and 100%, and the order things are written in don't hide a copy.
	private static string Normalise(string body) =>
		string.Join(' ', Frame().Matches(body)
			.Select(frame =>
			{
				IEnumerable<string> offsets = frame.Groups["offsets"].Value.Split(',')
					.Select(offset => offset.Trim() switch { "from" => "0%", "to" => "100%", var other => other })
					.Order(StringComparer.Ordinal);
				IEnumerable<string> declarations = frame.Groups["body"].Value.Split(';')
					.Select(declaration => Space().Replace(declaration, " ").Trim())
					.Where(declaration => declaration.Length > 0)
					.Select(declaration => Colon().Replace(declaration, ":"))
					.Order(StringComparer.Ordinal);
				return $"{string.Join(',', offsets)}{{{string.Join(';', declarations)}}}";
			})
			.Order(StringComparer.Ordinal));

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

	private sealed record Keyframe(string File, string Name, string Body);

	[GeneratedRegex(@"/\*.*?\*/", RegexOptions.Singleline)]
	private static partial Regex Comment();

	[GeneratedRegex(@"@keyframes\s+(?<name>[\w-]+)\s*\{")]
	private static partial Regex KeyframesStart();

	[GeneratedRegex(@"(?<offsets>[^{}]+)\{(?<body>[^{}]*)\}")]
	private static partial Regex Frame();

	[GeneratedRegex(@"\s+")]
	private static partial Regex Space();

	[GeneratedRegex(@"\s*:\s*")]
	private static partial Regex Colon();

	[GeneratedRegex(@"(?<![\w-])animation(-name)?\s*:\s*(?<value>[^;{}]+)")]
	private static partial Regex Animation();

	[GeneratedRegex(@"var\((?:[^()]|\((?:[^()]|\([^()]*\))*\))*\)")]
	private static partial Regex VarCall();

	[GeneratedRegex(@"(?<![\w-])moka-[\w-]+")]
	private static partial Regex LibraryName();
}
