using System.Text;
using System.Text.RegularExpressions;

namespace Moka.Red.Feedback.Tests.Conventions;

// moka.css declares every theme token on :root, so a fallback in var(--moka-token, fallback) only draws on a page
// without moka.css, and there it should draw what the token would have. The code colors kept their pre-0.6 values,
// chart axes fell back to the outline instead of the outline variant, and the mono font fell back to the body font.
// A fallback agrees when it resolves, through the :root table, to what the token resolves to.
public sealed partial class TokenFallbackTests
{
	[Fact]
	public void EveryTokenFallback_MatchesTheTokensRootValue()
	{
		string src = FindSrc();
		string mokaCss = Path.Combine(src, "Moka.Red.Core", "wwwroot", "moka.css");
		Dictionary<string, string> root = RootTokens(mokaCss);
		List<string> found = [];
		foreach (string file in Directory.EnumerateFiles(src, "*.css", SearchOption.AllDirectories))
		{
			string relative = Path.GetRelativePath(src, file);
			if (IsBuildOutput(relative))
			{
				continue;
			}

			string css = Comment().Replace(File.ReadAllText(file), comment => new string(comment.Value.Where(c => c == '\n').ToArray()));
			foreach (VarCall call in VarCalls(css))
			{
				if (call.Fallback is null || !root.TryGetValue(call.Name, out string? value))
				{
					continue;
				}

				// moka.css declares the tokens itself, so a fallback in it can never draw and only misleads.
				if (file == mokaCss)
				{
					int at = css[..call.Start].Count(c => c == '\n') + 1;
					found.Add($"{relative}:{at}: {call.Name} has a fallback, though moka.css declares it");
				}
				else if (Normalise(Resolve(call.Fallback, root)) != Normalise(Resolve(value, root)))
				{
					int line = css[..call.Start].Count(c => c == '\n') + 1;
					found.Add($"{relative}:{line}: {call.Name} falls back to {call.Fallback}, its :root value is {value}");
				}
			}
		}

		Assert.True(found.Count == 0, string.Join(Environment.NewLine, found));
	}

	private static Dictionary<string, string> RootTokens(string mokaCss)
	{
		string css = Comment().Replace(File.ReadAllText(mokaCss), " ");
		Dictionary<string, string> tokens = new(StringComparer.Ordinal);
		foreach (Match rule in Rule().Matches(css))
		{
			if (!rule.Groups["selectors"].Value.Split(',').Any(selector => selector.Trim() == ":root"))
			{
				continue;
			}

			foreach (string declaration in rule.Groups["body"].Value.Split(';'))
			{
				int colon = declaration.IndexOf(':', StringComparison.Ordinal);
				string name = colon > 0 ? declaration[..colon].Trim() : "";
				if (name.StartsWith("--moka-", StringComparison.Ordinal))
				{
					tokens[name] = declaration[(colon + 1)..].Trim();
				}
			}
		}

		return tokens;
	}

	private static string Resolve(string value, IReadOnlyDictionary<string, string> root, int depth = 0)
	{
		if (depth > 20)
		{
			return value;
		}

		StringBuilder resolved = new();
		int last = 0;
		foreach (VarCall call in VarCalls(value).Where(call => call.Depth == 0))
		{
			resolved.Append(value, last, call.Start - last);
			if (root.TryGetValue(call.Name, out string? token))
			{
				resolved.Append(Resolve(token, root, depth + 1));
			}
			else if (call.Fallback is not null)
			{
				resolved.Append(Resolve(call.Fallback, root, depth + 1));
			}
			else
			{
				resolved.Append(value, call.Start, call.End - call.Start);
			}

			last = call.End;
		}

		resolved.Append(value, last, value.Length - last);
		return resolved.ToString();
	}

	// Every var( ) with its depth among var( ) calls, so a resolver can take the outer ones and leave the inner ones
	// to the recursion.
	private static List<VarCall> VarCalls(string text)
	{
		List<VarCall> calls = [];
		foreach (Match start in VarStart().Matches(text))
		{
			int parens = 0;
			int comma = -1;
			int end = start.Index + 3;
			for (; end < text.Length; end++)
			{
				char c = text[end];
				if (c == '(')
				{
					parens++;
				}
				else if (c == ')' && --parens == 0)
				{
					break;
				}
				else if (c == ',' && parens == 1 && comma < 0)
				{
					comma = end;
				}
			}

			int depth = calls.Count(outer => outer.Start < start.Index && start.Index < outer.End);
			string name = text[(start.Index + 4)..(comma >= 0 ? comma : end)].Trim();
			string? fallback = comma >= 0 ? text[(comma + 1)..end].Trim() : null;
			calls.Add(new VarCall(start.Index, end + 1, name, fallback, depth));
		}

		return calls;
	}

	// Case, whitespace, quotes, a leading zero and a unit on zero don't change a value.
	private static string Normalise(string value)
	{
		string normalised = Space().Replace(value.Trim().ToUpperInvariant(), " ");
		normalised = Punctuation().Replace(normalised, "$1");
		normalised = ZeroUnit().Replace(normalised, "0");
		normalised = LeadingZero().Replace(normalised, ".");
		return normalised.Replace('\'', '"');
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

	private sealed record VarCall(int Start, int End, string Name, string? Fallback, int Depth);

	[GeneratedRegex(@"/\*.*?\*/", RegexOptions.Singleline)]
	private static partial Regex Comment();

	[GeneratedRegex(@"(?<selectors>[^{}]+)\{(?<body>[^{}]*)\}")]
	private static partial Regex Rule();

	[GeneratedRegex(@"(?<![\w-])var\(")]
	private static partial Regex VarStart();

	[GeneratedRegex(@"\s+")]
	private static partial Regex Space();

	[GeneratedRegex(@"\s*([(),/])\s*")]
	private static partial Regex Punctuation();

	[GeneratedRegex(@"(?<![\w.#-])0(PX|REM|EM|%)(?![\w%])")]
	private static partial Regex ZeroUnit();

	[GeneratedRegex(@"(?<![\w.])0\.(?=\d)")]
	private static partial Regex LeadingZero();
}
