using System.Text.RegularExpressions;

namespace Moka.Red.Feedback.Tests.Conventions;

/// <summary>
///     <c>--moka-color-on-surface-quaternary</c> is the color for marks that are off: an unlit star, a hidden series' key, a
///     dashed line. It sits at 1.6 to 2.0:1 on every preset, far under the 4.5:1 WCAG 1.4.3 asks of text, so text takes
///     <c>--moka-color-on-surface-tertiary</c> at the least. Row numbers, line numbers and problem codes were drawn in it.
///     CSS can't say whether an element holds text, so every rule that colors something quaternary is listed here with
///     what it colors, and a new one has to be added on purpose.
/// </summary>
public sealed partial class QuaternaryTextTests
{
	// File name, the rule's selector list, and why it's no text that needs to be read.
	private static readonly (string File, string Selectors, string Why)[] Allowed =
	[
		("MokaChartLegend.razor.css",
			".moka-chart-legend__item[aria-pressed=\"false\"] > .moka-chart-legend__key--icon, .moka-chart-legend__item[data-moka-hidden] > .moka-chart-legend__key--icon",
			"the icon key of a hidden series"),
		("MokaRatingColumn.razor.css", ".moka-rating-cell__stars ::deep .moka-rating-cell__star", "an unlit star icon"),
		("MokaYesNoColumn.razor.css", ".moka-yes-no-cell ::deep .moka-yes-no-cell__no", "the no icon"),
		("MokaTable.razor.css", ".moka-gate .moka-table-sort-icon:not(.moka-table-sort-icon--active)", "an unsorted column's sort icon"),
		("MokaBootScreen.razor.css", ".moka-boot-screen__ascii-rest", "the empty cells of a bar hidden from screen readers"),
		("MokaDatePicker.razor.css", ".moka-gate .moka-datepicker-day--disabled", "a day that can't be picked (WCAG exempts inactive controls)"),
		("MokaDateRangePicker.razor.css", ".moka-gate .moka-daterange__day--disabled", "a day that can't be picked (WCAG exempts inactive controls)"),
		("MokaIpAddressInput.razor.css", ".moka-gate .moka-ip--disabled .moka-ip-separator", "a disabled field's separator"),
		("MokaMacAddressInput.razor.css", ".moka-gate .moka-mac--disabled .moka-mac-separator", "a disabled field's separator"),
		("MokaRating.razor.css", ".moka-gate .moka-rating-star", "an unfilled star icon"),
		("MokaBreadcrumb.razor.css", ".moka-breadcrumb--path ::deep .moka-breadcrumb-item__separator", "a path separator hidden from screen readers"),
		("MokaChainCheck.razor.css", ".moka-chain-check__mark", "the icon in a step that can't be judged yet, hidden from screen readers"),
		("MokaQRScanner.razor.css", ".moka-qr-scanner__cover", "the icon on the camera's cover, hidden from screen readers"),
		("MokaTerminal.razor.css", ".moka-terminal-body ::deep .moka-ansi-f0",
			"text the program asked to print in ANSI black, kept a step below bright black (tertiary) as terminals draw it")
	];

	[Fact]
	public void OnlyMarks_AreColoredInTheQuaternaryColor()
	{
		List<string> found = [];
		List<(string File, string Selectors)> seen = [];
		string src = FindSrc();
		foreach (string file in Directory.EnumerateFiles(src, "*.razor.css", SearchOption.AllDirectories))
		{
			string relative = Path.GetRelativePath(src, file);
			if (IsBuildOutput(relative))
			{
				continue;
			}

			string name = Path.GetFileName(file);
			foreach (Match rule in Rule().Matches(Comment().Replace(File.ReadAllText(file), " ")))
			{
				if (!QuaternaryColor().IsMatch(rule.Groups[2].Value))
				{
					continue;
				}

				string selectors = Squash(rule.Groups[1].Value);
				seen.Add((name, selectors));
				if (!Allowed.Any(a => a.File == name && a.Selectors == selectors))
				{
					found.Add($"{relative}: {selectors}");
				}
			}
		}

		Assert.True(found.Count == 0, "Colored in on-surface-quaternary, which text can't be read in:\n" + string.Join("\n", found));

		string[] stale = [.. Allowed.Where(a => !seen.Contains((a.File, a.Selectors))).Select(a => $"{a.File}: {a.Selectors}")];
		Assert.True(stale.Length == 0, "Listed but no longer in the stylesheets:\n" + string.Join("\n", stale));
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

	// The innermost blocks only, so the rules inside a media or container query are found and the query is not.
	[GeneratedRegex(@"([^{}]+)\{([^{}]*)\}")]
	private static partial Regex Rule();

	// The color property itself, not background-color, border-color or a custom property ending in -color.
	[GeneratedRegex(@"(^|[;{\s])color\s*:\s*var\(--moka-color-on-surface-quaternary\)")]
	private static partial Regex QuaternaryColor();

	[GeneratedRegex(@"\s+")]
	private static partial Regex Space();
}
