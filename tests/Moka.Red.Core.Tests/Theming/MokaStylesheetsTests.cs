using System.Reflection;
using Bunit;
using Microsoft.AspNetCore.Components;
using Moka.Red.Core.Theming;

namespace Moka.Red.Core.Tests.Theming;

// A print page outside the provider kept the old path of the static fonts after they moved to their own package, and
// got a 404. Apps link these paths instead of writing their own, so each one has to name a file that ships.
public sealed class MokaStylesheetsTests : BunitContext
{
	public static TheoryData<string> Paths()
	{
		TheoryData<string> paths = [];
		foreach (PropertyInfo property in typeof(MokaStylesheets).GetProperties(BindingFlags.Public | BindingFlags.Static))
		{
			paths.Add(property.Name);
		}

		return paths;
	}

	[Theory]
	[MemberData(nameof(Paths))]
	public void EveryPath_NamesAStylesheetAPackageShips(string name)
	{
		string path = (string)typeof(MokaStylesheets).GetProperty(name)!.GetValue(null)!;

		string[] parts = path.Split('/');
		Assert.Equal(3, parts.Length);
		Assert.Equal("_content", parts[0]);
		Assert.True(File.Exists(Path.Combine(RepositoryRoot(), "src", parts[1], "wwwroot", parts[2])), $"{path} does not ship.");
	}

	[Theory]
	[InlineData(MokaFontFiles.Variable)]
	[InlineData(MokaFontFiles.Static)]
	public void TheProvider_LinksThePathsAppsAreGiven(MokaFontFiles fonts)
	{
		SetRendererInfo(new RendererInfo("Server", true));
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(p => p.Add(x => x.FontFiles, fonts));

		string[] links = [.. cut.FindAll("link[rel=stylesheet]").Select(link => link.GetAttribute("href")!)];
		string fontStylesheet = fonts == MokaFontFiles.Static ? MokaStylesheets.StaticFonts : MokaStylesheets.Fonts;
		Assert.Equal([fontStylesheet, MokaStylesheets.Flags, MokaStylesheets.Base], links);
	}

	private static string RepositoryRoot()
	{
		for (DirectoryInfo? folder = new(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
		{
			if (File.Exists(Path.Combine(folder.FullName, "Moka.Red.slnx")))
			{
				return folder.FullName;
			}
		}

		throw new InvalidOperationException("The repository root was not found.");
	}
}
