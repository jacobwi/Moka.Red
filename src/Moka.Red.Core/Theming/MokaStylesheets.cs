namespace Moka.Red.Core.Theming;

/// <summary>
///     The paths of the stylesheets Moka.Red ships, the ones the outermost <see cref="MokaThemeProvider" /> links. A page
///     that renders without a provider, such as a print layout or an HTML page rendered for a PDF, links them itself
///     through <c>@Assets[MokaStylesheets.Base]</c>, so the path follows the package rather than a string in the app.
///     Properties rather than constants, so a path that moves in a later version reaches code compiled against this one.
/// </summary>
public static class MokaStylesheets
{
	/// <summary><c>moka.css</c>: the reset, the fallback values of every token and the shared utility classes.</summary>
	public static string Base => "_content/Moka.Red.Core/moka.css";

	/// <summary><c>moka-fonts.css</c>: Inter, Space Grotesk and JetBrains Mono as variable files, the default.</summary>
	public static string Fonts => "_content/Moka.Red.Core/moka-fonts.css";

	/// <summary>
	///     <c>moka-fonts-static.css</c>: the same fonts as a file per weight, for pages that print or save as PDFs. It ships in
	///     the <c>Moka.Red.StaticFonts</c> package, so the app references that package to link it.
	/// </summary>
	public static string StaticFonts => "_content/Moka.Red.StaticFonts/moka-fonts-static.css";

	/// <summary><c>moka-flags.css</c>: the Twemoji Country Flags font, fetched only once a flag is on screen.</summary>
	public static string Flags => "_content/Moka.Red.Core/moka-flags.css";

	/// <summary><c>moka-boot.css</c>: the self-contained splash a host page shows before Blazor starts.</summary>
	public static string Boot => "_content/Moka.Red.Core/moka-boot.css";
}
