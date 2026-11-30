using System.Text.RegularExpressions;

namespace Moka.Red.Feedback.Tests.Conventions;

/// <summary>
///     A script that places or clamps something in the window reads the root's client box
///     (<c>document.documentElement.clientWidth</c> and <c>clientHeight</c>), which leaves out the page's scrollbars.
///     <c>window.innerWidth</c> and <c>innerHeight</c> count them, so a context menu clamped to them ended under the
///     scrollbar. Only the uses listed here, where the scrollbar belongs in the number, and a fallback for a root that
///     reports no size, may read them.
/// </summary>
public sealed partial class ViewportSizeTests
{
	private static readonly (string File, string Line, string Why)[] Allowed =
	[
		("Moka.Red.Core/wwwroot/moka-drag.js", "const width = window.innerWidth;", "vw units count the scrollbar"),
		("Moka.Red.Core/wwwroot/moka-drag.js", "const height = window.innerHeight;", "vh units count the scrollbar"),
		("Moka.Red.Core/wwwroot/moka-scroll-lock.js",
			"_keptGutter = window.innerWidth > root.clientWidth && getComputedStyle(root).scrollbarGutter === 'auto';",
			"the difference is the scrollbar's width")
	];

	[Fact]
	public void PlacingScripts_ReadTheRootsClientBox()
	{
		string src = Path.Combine(RepositoryRoot(), "src");
		List<string> found = [];
		foreach (string file in Directory.EnumerateFiles(src, "*.js", SearchOption.AllDirectories))
		{
			string relative = Path.GetRelativePath(src, file).Replace(Path.DirectorySeparatorChar, '/');
			if (relative.Split('/').Any(static part => part is "bin" or "obj") || relative.EndsWith("/jsqr.js", StringComparison.Ordinal))
			{
				continue;
			}

			foreach (string line in File.ReadLines(file).Select(static line => line.Trim()))
			{
				if (InnerSize().IsMatch(line) && !Fallback().IsMatch(line)
				    && !Allowed.Any(allowed => allowed.File == relative && allowed.Line == line))
				{
					found.Add($"{relative}: {line}");
				}
			}
		}

		Assert.True(found.Count == 0,
			$"These read the window's inner size, which counts the page's scrollbars; read document.documentElement.clientWidth or clientHeight: {string.Join("; ", found)}");
	}

	[Fact]
	public void TheAllowedUses_StillExist()
	{
		string src = Path.Combine(RepositoryRoot(), "src");

		Assert.All(Allowed, allowed =>
			Assert.Contains(allowed.Line, File.ReadLines(Path.Combine(src, allowed.File)).Select(static line => line.Trim())));
	}

	[GeneratedRegex(@"window\.inner(Width|Height)", RegexOptions.CultureInvariant)]
	private static partial Regex InnerSize();

	// A root that reports no size (no layout yet) falls back to the window's.
	[GeneratedRegex(@"client(Width|Height) \|\| window\.inner\1", RegexOptions.CultureInvariant)]
	private static partial Regex Fallback();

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
