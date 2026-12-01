using System.Text.RegularExpressions;

namespace Moka.Red.Navigation.Tests.Components;

// The stylesheet kept a rule for an ellipsis level the breadcrumb stopped writing when the fold became a menu. A
// breadcrumb class the stylesheet styles is one the breadcrumb's markup or code writes, whole or as the start of an
// interpolated name.
public sealed partial class MokaBreadcrumbStylesheetTests
{
	[Fact]
	public void EveryBreadcrumbClassTheStylesheetStyles_IsWrittenByTheBreadcrumb()
	{
		string folder = Path.Combine(FindSrc(), "Moka.Red.Navigation", "Breadcrumb");
		string css = Comment().Replace(File.ReadAllText(Path.Combine(folder, "MokaBreadcrumb.razor.css")), " ");
		string code = string.Concat(Directory.EnumerateFiles(folder)
			.Where(file => file.EndsWith(".razor", StringComparison.Ordinal) || file.EndsWith(".cs", StringComparison.Ordinal))
			.Select(File.ReadAllText));

		List<string> unwritten = BreadcrumbClass().Matches(css)
			.Select(match => match.Groups["name"].Value)
			.Distinct(StringComparer.Ordinal)
			.Where(name => !code.Contains(name, StringComparison.Ordinal) && !IsBuiltFromAPrefix(name, code))
			.ToList();

		Assert.True(unwritten.Count == 0, string.Join(", ", unwritten));
	}

	private static bool IsBuiltFromAPrefix(string name, string code) =>
		Enumerable.Range(1, name.Length - 1)
			.Where(end => name[end - 1] is '-' or '_')
			.Any(end => code.Contains(name[..end] + "{", StringComparison.Ordinal));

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

	[GeneratedRegex(@"\.(?<name>moka-breadcrumb[\w-]*)")]
	private static partial Regex BreadcrumbClass();
}
