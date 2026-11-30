using System.Text.RegularExpressions;

namespace Moka.Red.Feedback.Tests.Conventions;

/// <summary>
///     A button that closes, dismisses or clears something takes at least a 24 px hit area (WCAG 2.2, 2.5.8) through the
///     <c>moka-hit-target</c> class from moka.css, unless it's listed here with why it doesn't need one. The drawer, alert,
///     callout, notice, cheatsheet, toast, banner, notification and log viewer closes were 16 to 20 px, and the clear buttons
///     inside fields, which sit against the input, so the spacing exception can't excuse them, 16 to 18 px.
/// </summary>
public sealed partial class DismissTargetTests
{
	private static readonly Dictionary<string, string> Exceptions = new(StringComparer.Ordinal)
	{
		["moka-dialog-close"] = "drawn at 24 px or more",
		["moka-lightbox-close"] = "drawn at 36 px",
		["moka-app-shell__close"] = "a 2.25rem bar button",
		["moka-diag-close"] = "the dev-only diagnostics overlay",
		["moka-diag-console-clear"] = "the dev-only diagnostics overlay",
		["moka-diag-log-clear"] = "the dev-only diagnostics overlay",
		["moka-diag-network-clear"] = "the dev-only diagnostics overlay",
		["moka-diag-render-clear"] = "the dev-only diagnostics overlay",
		["moka-tab-close"] = "inside a tab, whose own clicks a bigger hit area would take",
		["moka-dock-tab__close"] = "inside a tab, whose own clicks a bigger hit area would take",
		["moka-chip__close"] = "inside a chip, whose own clicks a bigger hit area would take",
		["moka-taginput-tag-dismiss"] = "inside a tag in a tag input, sized like a chip's",
		["moka-attr-dismiss"] = "inside an attribute, whose own clicks a bigger hit area would take"
	};

	[Fact]
	public void EveryCloseOrDismissButton_HasAHitTarget_OrIsListed()
	{
		string src = Path.Combine(RepositoryRoot(), "src");
		List<string> found = [];
		foreach (string file in Directory.EnumerateFiles(src, "*.razor", SearchOption.AllDirectories)
			         .Where(static file => !file.Split(Path.DirectorySeparatorChar).Any(static part => part is "bin" or "obj")))
		{
			foreach (Match button in DismissButton().Matches(File.ReadAllText(file)))
			{
				string[] classes = button.Groups["classes"].Value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
				if (!classes.Contains("moka-hit-target") && !classes.Any(Exceptions.ContainsKey))
				{
					found.Add($"{Path.GetFileName(file)}: {button.Groups["classes"].Value}");
				}
			}
		}

		Assert.True(found.Count == 0,
			$"These close or dismiss buttons have no moka-hit-target and aren't listed: {string.Join("; ", found)}");
	}

	[Fact]
	public void TheListedExceptions_StillExist()
	{
		string src = Path.Combine(RepositoryRoot(), "src");
		string markup = string.Concat(Directory.EnumerateFiles(src, "*.razor", SearchOption.AllDirectories)
			.Where(static file => !file.Split(Path.DirectorySeparatorChar).Any(static part => part is "bin" or "obj"))
			.Select(File.ReadAllText));

		Assert.All(Exceptions.Keys, key => Assert.Contains(key, markup, StringComparison.Ordinal));
	}

	[Fact]
	public void TheHitTarget_IsAtLeastTheTargetToken_AroundTheControl()
	{
		string css = File.ReadAllText(Path.Combine(RepositoryRoot(), "src", "Moka.Red.Core", "wwwroot", "moka.css")).ReplaceLineEndings("\n");
		int start = css.IndexOf(".moka-hit-target::after {", StringComparison.Ordinal);
		Assert.True(start >= 0, "moka.css has no .moka-hit-target::after rule.");
		string rule = css[start..css.IndexOf('}', start)];

		Assert.Contains("width: max(100%, var(--moka-target-min));", rule, StringComparison.Ordinal);
		Assert.Contains("height: max(100%, var(--moka-target-min));", rule, StringComparison.Ordinal);
		Assert.Contains(":where(.moka-hit-target) {", css, StringComparison.Ordinal);
		Assert.Contains("--moka-target-min: 24px;", css, StringComparison.Ordinal);
	}

	[GeneratedRegex("""<button\b[^>]*\bclass="(?<classes>[^"]*(?:close|dismiss|clear)[^"]*)""", RegexOptions.CultureInvariant)]
	private static partial Regex DismissButton();

	private static string RepositoryRoot()
	{
		for (DirectoryInfo? folder = new(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
		{
			if (File.Exists(Path.Combine(folder.FullName, "Moka.Red.slnx")))
			{
				return folder.FullName;
			}
		}

		Assert.Fail("The tests are not running inside the repository, so there are no source files to read.");
		return "";
	}
}
