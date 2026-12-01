using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Moka.Red.Core.Theming;
using Moka.Red.Tests.Shared;

namespace Moka.Red.Core.Tests.Theming;

public class MokaThemeProviderTests : BunitContext
{
	// MokaThemeProvider writes its token styles as text or as markup, depending on the renderer.
	public MokaThemeProviderTests() => SetRendererInfo(new RendererInfo("Server", true));

	[Fact]
	public void Renders_MokaRoot_Div()
	{
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(parameters => parameters
			.AddChildContent("<span>Hello</span>"));

		IElement root = cut.Find(".moka-root");
		Assert.NotNull(root);
	}

	[Fact]
	public void Renders_ChildContent()
	{
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(parameters => parameters
			.AddChildContent("<span id=\"child\">Content</span>"));

		IElement child = cut.Find("#child");
		Assert.Equal("Content", child.TextContent);
	}

	[Fact]
	public void Generates_CssVariables()
	{
		string css = MokaTheme.Light.ToCssVariables();
		Assert.Contains("--moka-color-primary: #bc2828", css, StringComparison.Ordinal);
	}

	// Through HeadContent these were dropped whenever anything else on the page used HeadContent
	// (only the last one reaches the head), and never arrived in a host without a HeadOutlet.
	[Fact]
	public void TheProvider_RendersTheStylesheetAndRootTokensItself()
	{
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(p => p.AddChildContent("<span>Hello</span>"));

		Assert.Empty(cut.FindComponents<HeadContent>());
		Assert.Single(cut.FindAll("link[rel=stylesheet][href='_content/Moka.Red.Core/moka.css']"));
		IElement rootStyle = Assert.Single(cut.FindAll("style"));
		Assert.StartsWith(":root {", rootStyle.TextContent, StringComparison.Ordinal);
		Assert.Contains("--moka-color-primary", rootStyle.TextContent, StringComparison.Ordinal);
	}

	[Fact]
	public void TheProvider_LinksTheFontsByDefault()
	{
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>();

		Assert.Single(cut.FindAll("link[rel=stylesheet][href='_content/Moka.Red.Core/moka-fonts.css']"));
	}

	// The static files are a package of their own, so an app that never prints doesn't ship them.
	[Fact]
	public void StaticFontFiles_LinkTheStaticFontsPackagesStylesheetInstead()
	{
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(p => p.Add(x => x.FontFiles, MokaFontFiles.Static));

		Assert.Single(cut.FindAll("link[rel=stylesheet][href='_content/Moka.Red.StaticFonts/moka-fonts-static.css']"));
		Assert.Empty(cut.FindAll("link[href='_content/Moka.Red.Core/moka-fonts.css']"));
		Assert.Single(cut.FindAll("link[href='_content/Moka.Red.Core/moka-flags.css']"));
	}

	[Fact]
	public void LoadFontsOff_LinksNeitherFontStylesheet()
	{
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(p => p
			.Add(x => x.LoadFonts, false)
			.Add(x => x.FontFiles, MokaFontFiles.Static));

		Assert.Empty(cut.FindAll("link[href*='moka-fonts']"));
	}

	[Fact]
	public void LoadFontsOff_LeavesTheFontsToTheApp()
	{
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(p => p.Add(x => x.LoadFonts, false));

		Assert.Empty(cut.FindAll("link[href='_content/Moka.Red.Core/moka-fonts.css']"));
		Assert.Single(cut.FindAll("link[href='_content/Moka.Red.Core/moka.css']"));
	}

	[Fact]
	public void ANestedProvider_DoesNotLinkTheFontsAgain()
	{
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(p => p
			.AddChildContent<MokaThemeProvider>(inner => inner.AddChildContent("<span>Nested</span>")));

		Assert.Single(cut.FindAll("link[href='_content/Moka.Red.Core/moka-fonts.css']"));
		Assert.Single(cut.FindAll("link[href='_content/Moka.Red.Core/moka-flags.css']"));
	}

	[Fact]
	public void TheProvider_LinksTheFlagFontByDefault()
	{
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>();

		Assert.Single(cut.FindAll("link[rel=stylesheet][href='_content/Moka.Red.Core/moka-flags.css']"));
	}

	// An app that serves its own text fonts turns LoadFonts off and still needs the flag face for a country select.
	[Fact]
	public void LoadFontsOff_StillLinksTheFlagFont()
	{
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(p => p.Add(x => x.LoadFonts, false));

		Assert.Empty(cut.FindAll("link[href='_content/Moka.Red.Core/moka-fonts.css']"));
		Assert.Single(cut.FindAll("link[rel=stylesheet][href='_content/Moka.Red.Core/moka-flags.css']"));
	}

	[Fact]
	public void LoadFlagFontOff_LeavesTheFlagsToTheApp()
	{
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(p => p.Add(x => x.LoadFlagFont, false));

		Assert.Empty(cut.FindAll("link[href='_content/Moka.Red.Core/moka-flags.css']"));
		Assert.Single(cut.FindAll("link[href='_content/Moka.Red.Core/moka-fonts.css']"));
	}

	[Theory]
	[InlineData(true, "dark")]
	[InlineData(false, "light")]
	public void TheGateLook_DrawsThePageBehindTheRoot(bool isDark, string scheme)
	{
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(p => p
			.Add(x => x.Theme, isDark ? MokaTheme.Gate : MokaTheme.GateLight));

		string style = cut.Find("style").TextContent;

		Assert.Contains("moka-gate", cut.Find(".moka-root").ClassName, StringComparison.Ordinal);
		Assert.Contains("background: var(--moka-color-background);", style, StringComparison.Ordinal);
		Assert.Contains($"color-scheme: {scheme};", style, StringComparison.Ordinal);
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public void TheMatrixLook_LeavesThePageToTheApp(bool isDark)
	{
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(p => p
			.Add(x => x.Theme, isDark ? MokaTheme.Dark : MokaTheme.Light));

		string style = cut.Find("style").TextContent;

		Assert.DoesNotContain("moka-gate", cut.Find(".moka-root").ClassName, StringComparison.Ordinal);
		Assert.DoesNotContain("background: var(--moka-color-background);", style, StringComparison.Ordinal);
		Assert.DoesNotContain("color-scheme:", style, StringComparison.Ordinal);
	}

	[Fact]
	public void SwitchingToTheGateLook_UpdatesTheRootAndThePage()
	{
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(p => p.Add(x => x.Theme, MokaTheme.Dark));

		cut.Render(p => p.Add(x => x.Theme, MokaTheme.GateLight));

		string rootClass = cut.Find(".moka-root").ClassName!;
		Assert.Contains("moka-gate", rootClass, StringComparison.Ordinal);
		Assert.DoesNotContain("moka-dark", rootClass, StringComparison.Ordinal);
		Assert.Contains("color-scheme: light;", cut.Find("style").TextContent, StringComparison.Ordinal);
	}

	// A nested provider draws its part of the page in its own scheme, through its root's class alone.
	[Fact]
	public void ANestedGateProvider_ScopesTheLookToItsSubtree()
	{
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(p => p
			.Add(x => x.Theme, MokaTheme.Dark)
			.AddChildContent<MokaThemeProvider>(inner => inner.Add(x => x.Theme, MokaTheme.GateLight)));

		IReadOnlyList<IElement> roots = cut.FindAll(".moka-root");

		Assert.DoesNotContain("moka-gate", roots[0].ClassName, StringComparison.Ordinal);
		Assert.Contains("moka-gate", roots[1].ClassName, StringComparison.Ordinal);
		Assert.DoesNotContain("color-scheme:", cut.Find("style").TextContent, StringComparison.Ordinal);
	}

	// Popup looks are variables, so every provider writes its own and the nearest wins. Button looks are rules hung off
	// a class, so only the outermost writes one.
	[Fact]
	public void TheLookClasses_PopupsOnEveryNewDesignRoot_ButtonsOnTheOutermost()
	{
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(p => p
			.Add(x => x.Theme, MokaTheme.Red.WithPopups(MokaPopupLook.AccentTint).WithButtons(MokaButtonLook.Raised))
			.AddChildContent<MokaThemeProvider>(inner => inner.Add(x => x.Theme, MokaTheme.Red)));

		IReadOnlyList<IElement> roots = cut.FindAll(".moka-root");

		Assert.Contains("moka-popups-accent-tint", roots[0].ClassList);
		Assert.Contains("moka-buttons-raised", roots[0].ClassList);
		Assert.Contains("moka-popups-standard", roots[1].ClassList);
		Assert.DoesNotContain(roots[1].ClassList, c => c.StartsWith("moka-buttons-", StringComparison.Ordinal));
	}

	[Fact]
	public void TheOriginalDesign_WritesNoLookClasses()
	{
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(p => p.Add(x => x.Theme, MokaTheme.Dark));

		Assert.DoesNotContain(cut.Find(".moka-root").ClassList, c => c.StartsWith("moka-popups-", StringComparison.Ordinal)
			|| c.StartsWith("moka-buttons-", StringComparison.Ordinal));
	}

	// A nested provider themes its own subtree. Its tokens must not replace the page-wide ones.
	[Fact]
	public void ANestedProvider_LeavesThePageWideStylesToTheOutermost()
	{
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(p => p
			.Add(x => x.Theme, MokaTheme.Light)
			.AddChildContent<MokaThemeProvider>(inner => inner
				.Add(x => x.Theme, MokaTheme.Dark)
				.AddChildContent("<span id=\"inner\">Dark</span>")));

		Assert.Single(cut.FindAll("link[href='_content/Moka.Red.Core/moka.css']"));
		IElement rootStyle = Assert.Single(cut.FindAll("style"));
		Assert.Contains(MokaTheme.Light.ToCssVariables(), rootStyle.TextContent, StringComparison.Ordinal);

		IReadOnlyList<IElement> roots = cut.FindAll(".moka-root");
		Assert.Equal(2, roots.Count);
		Assert.Contains("moka-dark", roots[1].ClassName, StringComparison.Ordinal);

		// The nested root declares only what neither the outer root nor moka.css's dark rules give it; ProviderCascadeTests
		// works out that every token lands.
		IReadOnlyDictionary<string, string> dark = MokaTheme.Dark.ToTokenMap();
		foreach (string declaration in (roots[1].GetAttribute("style") ?? "").Split("; ", StringSplitOptions.RemoveEmptyEntries))
		{
			string[] pair = declaration.TrimEnd(';').Split(": ", 2);
			Assert.Equal(dark[pair[0]], pair[1]);
		}
	}

	[Fact]
	public void DarkTheme_Adds_DarkClass()
	{
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(parameters => parameters
			.Add(p => p.Theme, MokaTheme.Dark));

		IElement root = cut.Find(".moka-root");
		Assert.Contains("moka-dark", root.ClassName, StringComparison.Ordinal);
	}

	[Fact]
	public void LightTheme_NoDarkClass()
	{
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(parameters => parameters
			.Add(p => p.Theme, MokaTheme.Light));

		IElement root = cut.Find(".moka-root");
		Assert.DoesNotContain("moka-dark", root.ClassName ?? string.Empty, StringComparison.Ordinal);
	}

	[Fact]
	public void Cascades_Theme_ToChildren()
	{
		MokaTheme? receivedTheme = null;

		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(parameters => parameters
			.Add(p => p.Theme, MokaTheme.Dark)
			.AddChildContent<ThemeReceiver>(child => child
				.Add(p => p.OnThemeReceived, t => receivedTheme = t)));

		Assert.NotNull(receivedTheme);
		Assert.True(receivedTheme!.IsDark);
	}

	// A strict content security policy blocks inline style attributes and un-nonced style elements.
	[Fact]
	public void Nonce_MovesTheTokensIntoANoncedStyle_ScopedToTheRoot()
	{
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(p => p
			.Add(x => x.Nonce, "abc123")
			.AddChildContent("<span>Hello</span>"));

		IElement root = cut.Find(".moka-root");
		string? scope = root.GetAttribute("data-moka-theme");
		Assert.False(root.HasAttribute("style"));
		Assert.False(string.IsNullOrEmpty(scope));

		// Every style element carries the nonce: the page-wide :root one and the one for this subtree.
		IReadOnlyList<IElement> styles = cut.FindAll("style");
		Assert.Equal(2, styles.Count);
		Assert.All(styles, style => Assert.Equal("abc123", style.GetAttribute("nonce")));
		IElement scoped = Assert.Single(styles, style => style.TextContent.Contains($"[data-moka-theme=\"{scope}\"]", StringComparison.Ordinal));
		Assert.Contains("--moka-color-primary", scoped.TextContent, StringComparison.Ordinal);
	}

	// The static renderer HTML-encodes text, and a style element never decodes it, so a prerendered or static page lost
	// every token with a quote in it (the font families) or a plus sign (the calc() heights), and with a nonce the
	// quoted scope in the root's selector too.
	[Theory]
	[InlineData(null)]
	[InlineData("abc123")]
	public async Task AStaticRender_WritesEveryTokenStyleAsWritten(string? nonce)
	{
		RenderFragment nested = builder =>
		{
			builder.OpenComponent<MokaThemeProvider>(0);
			builder.AddComponentParameter(1, nameof(MokaThemeProvider.Theme), MokaTheme.Light);
			builder.AddComponentParameter(2, nameof(MokaThemeProvider.Nonce), nonce);
			builder.CloseComponent();
		};

		string html = await StaticProviderHtml.RenderAsync(new()
		{
			[nameof(MokaThemeProvider.Theme)] = MokaTheme.Red,
			[nameof(MokaThemeProvider.Nonce)] = nonce,
			[nameof(MokaThemeProvider.ChildContent)] = nested
		});

		IReadOnlyList<string> styles = StaticProviderHtml.Styles(html);
		Assert.Equal(nonce is null ? 1 : 3, styles.Count);
		Assert.Contains("--moka-font-family-mono: 'JetBrains Mono',", styles[0], StringComparison.Ordinal);
		Assert.Contains("calc(var(--moka-control-height) + var(--moka-spacing-md))", styles[0], StringComparison.Ordinal);
		foreach (string css in styles)
		{
			Assert.DoesNotContain("&#x27;", css, StringComparison.Ordinal);
			Assert.DoesNotContain("&#x2B;", css, StringComparison.Ordinal);
			Assert.DoesNotContain("&quot;", css, StringComparison.Ordinal);
			Assert.DoesNotContain("&amp;", css, StringComparison.Ordinal);
		}

		foreach (string scoped in styles.Skip(1))
		{
			Assert.Matches("^\\.moka-root\\[data-moka-theme=\"moka-theme-[0-9a-f]{32}\"\\] \\{ --moka-", scoped);
		}
	}

	[Fact]
	public void WithoutANonce_TheTokensStayOnTheRoot()
	{
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(p => p.AddChildContent("<span>Hello</span>"));

		IElement root = cut.Find(".moka-root");
		Assert.Contains("--moka-color-primary", root.GetAttribute("style"), StringComparison.Ordinal);
		Assert.False(root.HasAttribute("data-moka-theme"));
	}

	[Fact]
	public void Nonce_PutsANestedRootsTokensInAScopedStyle()
	{
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(p => p
			.Add(x => x.Nonce, "abc123")
			.AddChildContent<MokaThemeProvider>(nested => nested
				.Add(x => x.Nonce, "abc123")
				.Add(x => x.Theme, MokaTheme.Gate)
				.AddChildContent("<span>Hello</span>")));

		IElement nested = cut.FindAll(".moka-root")[1];
		string? scope = nested.GetAttribute("data-moka-theme");
		Assert.False(nested.HasAttribute("style"));
		IElement scoped = Assert.Single(cut.FindAll("style"), style => style.TextContent.Contains($"[data-moka-theme=\"{scope}\"]", StringComparison.Ordinal));
		Assert.Equal("abc123", scoped.GetAttribute("nonce"));
		Assert.Contains("--moka-color-primary", scoped.TextContent, StringComparison.Ordinal);
	}

	// The detected theme used to be written into the Theme parameter, so the next parent render put
	// the parent's theme back. Detection also went through eval.
	[Fact]
	public void AutoDetect_KeepsTheDetectedThemeWhenTheParentRendersAgain()
	{
		BunitJSModuleInterop module = SetupThemeModule(prefersDark: true);

		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(p => p
			.Add(x => x.AutoDetectColorScheme, true)
			.Add(x => x.Theme, MokaTheme.Light));
		cut.WaitForAssertion(() => Assert.Contains("moka-dark", cut.Find(".moka-root").ClassName, StringComparison.Ordinal));

		cut.Render(p => p.Add(x => x.Theme, MokaTheme.Light));

		Assert.Contains("moka-dark", cut.Find(".moka-root").ClassName, StringComparison.Ordinal);
		module.VerifyInvoke("watchColorScheme");
		Assert.DoesNotContain(JSInterop.Invocations, i => i.Identifier == "eval");
	}

	[Fact]
	public async Task AutoDetect_FollowsTheOsWhenItChanges()
	{
		SetupThemeModule(prefersDark: true);
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(p => p.Add(x => x.AutoDetectColorScheme, true));
		cut.WaitForAssertion(() => Assert.Contains("moka-dark", cut.Find(".moka-root").ClassName, StringComparison.Ordinal));

		await cut.Instance.OnColorSchemeChanged(false);

		Assert.DoesNotContain("moka-dark", cut.Find(".moka-root").ClassName ?? string.Empty, StringComparison.Ordinal);
	}

	// The watch used to start on the first render only, so turning detection on later did nothing.
	[Fact]
	public void TurningAutoDetectOnLater_StartsWatchingTheOs()
	{
		BunitJSModuleInterop module = SetupThemeModule(prefersDark: true);
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(p => p.Add(x => x.Theme, MokaTheme.Light));
		Assert.DoesNotContain(module.Invocations, i => i.Identifier == "watchColorScheme");

		cut.Render(p => p.Add(x => x.Theme, MokaTheme.Light).Add(x => x.AutoDetectColorScheme, true));

		cut.WaitForAssertion(() => Assert.Contains("moka-dark", cut.Find(".moka-root").ClassName, StringComparison.Ordinal));
		module.VerifyInvoke("watchColorScheme");
	}

	[Fact]
	public void TurningAutoDetectOff_StopsTheWatch_AndShowsTheTheme()
	{
		BunitJSModuleInterop module = SetupThemeModule(prefersDark: true);
		module.SetupVoid("unwatchColorScheme", _ => true).SetVoidResult();
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(p => p
			.Add(x => x.Theme, MokaTheme.Light)
			.Add(x => x.AutoDetectColorScheme, true));
		cut.WaitForAssertion(() => Assert.Contains("moka-dark", cut.Find(".moka-root").ClassName, StringComparison.Ordinal));

		cut.Render(p => p.Add(x => x.Theme, MokaTheme.Light).Add(x => x.AutoDetectColorScheme, false));

		cut.WaitForAssertion(() => Assert.Equal(1, module.VerifyInvoke("unwatchColorScheme").Arguments[0]));
		Assert.DoesNotContain("moka-dark", cut.Find(".moka-root").ClassName ?? string.Empty, StringComparison.Ordinal);
	}

	// The :root tokens are written into a <style> element, so a theme value with a brace ended the rule
	// and styled the whole page.
	[Fact]
	public void AThemeValueThatCouldEndTheRule_StaysOutOfTheStyleElement()
	{
		MokaTheme theme = MokaTheme.Dark with
		{
			Palette = MokaPalette.Dark with { Surface = "#0c0c10} body { display: none } :root { --x: 1" }
		};

		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(p => p.Add(x => x.Theme, theme));

		string css = Assert.Single(cut.FindAll("style")).TextContent;
		Assert.Equal(1, css.Count(c => c == '{'));
		Assert.Equal(1, css.Count(c => c == '}'));
		Assert.DoesNotContain("body", css, StringComparison.Ordinal);
		Assert.Contains("--moka-color-surface: #0c0c10;", css, StringComparison.Ordinal);
	}

	private BunitJSModuleInterop SetupThemeModule(bool prefersDark)
	{
		BunitJSModuleInterop module = JSInterop.SetupModule("./_content/Moka.Red.Core/moka-theme.js");
		module.Setup<bool>("prefersDarkColorScheme", _ => true).SetResult(prefersDark);
		module.Setup<int>("watchColorScheme", _ => true).SetResult(1);
		return module;
	}

	/// <summary>Helper component that captures the cascaded theme.</summary>
	private sealed class ThemeReceiver : ComponentBase
	{
		[CascadingParameter] public MokaTheme? Theme { get; set; }

		[Parameter] public Action<MokaTheme?>? OnThemeReceived { get; set; }

		protected override void OnParametersSet() => OnThemeReceived?.Invoke(Theme);
	}

	// Every provider took the window's height, so a theme preview in a small card overflowed it.
	[Fact]
	public void OnlyTheOutermostProvider_FillsTheWindow()
	{
		IRenderedComponent<MokaThemeProvider> cut = Render<MokaThemeProvider>(p => p
			.AddChildContent<MokaThemeProvider>(inner => inner.AddChildContent("<b>Preview</b>")));

		IReadOnlyList<IElement> roots = cut.FindAll(".moka-root");
		Assert.DoesNotContain("moka-root--nested", roots[0].ClassList);
		Assert.Contains("moka-root--nested", roots[1].ClassList);
		Assert.Equal("100vh", ScopedCss.Declarations("MokaThemeProvider.razor.css", ".moka-root")["min-height"]);
		Assert.Equal("0", ScopedCss.Declarations("MokaThemeProvider.razor.css", ".moka-root--nested")["min-height"]);
	}
}
