using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Moka.Red.Core.Enums;
using Moka.Red.Core.Media;
using Moka.Red.Feedback.BottomSheet;
using Moka.Red.Feedback.Drawer;
using Moka.Red.Tests.Shared;

namespace Moka.Red.Feedback.Tests.Components;

// A details view beside a list on a wide window and over it on a phone needed an app's own matchMedia module. PaneFrom
// makes a bottom sheet or a drawer a side pane from a window width up: drawn where its markup sits, not modal.
public sealed class PaneFromTests : BunitContext
{
	private const string DialogModule = "./_content/Moka.Red.Feedback/moka-dialog.js";
	private const string DismissDragModule = "./_content/Moka.Red.Feedback/BottomSheet/MokaBottomSheet.razor.js";
	private const string Wide = "(min-width: 1000px)";

	private readonly FakeMediaQueries _media = new();
	private readonly BunitJSModuleInterop _dialog;

	public PaneFromTests()
	{
		Services.AddSingleton<IMokaMediaQueryService>(_media);
		JSInterop.Mode = JSRuntimeMode.Loose;
		_dialog = JSInterop.SetupModule(DialogModule);
		_dialog.Mode = JSRuntimeMode.Loose;
		JSInterop.SetupModule(DismissDragModule).Mode = JSRuntimeMode.Loose;
		SetRendererInfo(new RendererInfo("Server", true));
	}

	private int Calls(string identifier) => _dialog.Invocations.Count(call => call.Identifier == identifier);

	private IRenderedComponent<MokaBottomSheet> Sheet(string? paneFrom, bool open = true, Action<bool>? changed = null) =>
		Render<MokaBottomSheet>(p => p
			.Add(x => x.Open, open)
			.Add(x => x.PaneFrom, paneFrom)
			.Add(x => x.OpenChanged, value => changed?.Invoke(value))
			.Add(x => x.Header, (RenderFragment)(b => b.AddContent(0, "Details")))
			.Add(x => x.ChildContent, (RenderFragment)(b => b.AddContent(0, "Body"))));

	private IRenderedComponent<MokaDrawer> Drawer(string? paneFrom) =>
		Render<MokaDrawer>(p => p
			.Add(x => x.Open, true)
			.Add(x => x.PaneFrom, paneFrom)
			.Add(x => x.Title, "Details")
			.Add(x => x.ChildContent, (RenderFragment)(b => b.AddContent(0, "Body"))));

	[Fact]
	public void WithoutPaneFrom_TheSheetWatchesNothing_AndIsTheModalSheet()
	{
		IRenderedComponent<MokaBottomSheet> cut = Sheet(null);

		Assert.Empty(cut.FindComponents<MokaMediaQuery>());
		Assert.Empty(_media.Watched);
		Assert.Single(cut.FindAll("[role=dialog][aria-modal=true]"));
		Assert.Empty(cut.FindAll(".moka-bottom-sheet--pane"));
	}

	[Theory]
	[InlineData("1000px")]
	[InlineData("1000")]
	public void PaneFrom_WatchesTheWindowWidth(string paneFrom)
	{
		Sheet(paneFrom, open: false);

		Assert.Equal([Wide], _media.Watched);
	}

	[Fact]
	public void OnAWideWindow_TheSheetIsAPane_WithNoBackdropTrapOrLock()
	{
		_media.Set(Wide, true);

		IRenderedComponent<MokaBottomSheet> cut = Sheet("1000px");

		IElement pane = cut.Find("section.moka-bottom-sheet.moka-bottom-sheet--pane");
		Assert.Equal(pane.QuerySelector(".moka-bottom-sheet-header")!.Id, pane.GetAttribute("aria-labelledby"));
		Assert.Contains("--_sheet-pane-width: 22.5rem", pane.GetAttribute("style"), StringComparison.Ordinal);
		Assert.Equal("Body", pane.QuerySelector(".moka-bottom-sheet-body")!.TextContent.Trim());
		Assert.Empty(cut.FindAll("[role=dialog], .moka-bottom-sheet-backdrop, .moka-bottom-sheet-handle-bar"));
		Assert.Equal(0, Calls("lockBodyScroll"));
		Assert.Equal(0, Calls("trapFocus"));
	}

	[Fact]
	public void OnANarrowWindow_TheSheetIsTheModalSheet()
	{
		_media.Set(Wide, false);

		IRenderedComponent<MokaBottomSheet> cut = Sheet("1000px");

		Assert.Single(cut.FindAll("[role=dialog][aria-modal=true]"));
		Assert.Single(cut.FindAll(".moka-bottom-sheet-backdrop"));
		Assert.Empty(cut.FindAll(".moka-bottom-sheet--pane"));
		cut.WaitForAssertion(() => Assert.Equal(1, Calls("lockBodyScroll")));
	}

	[Fact]
	public async Task AWindowThatWidensWhileOpen_TurnsTheSheetIntoAPane_AndGivesTheLockBack()
	{
		_media.Set(Wide, false);
		IRenderedComponent<MokaBottomSheet> cut = Sheet("1000px");
		cut.WaitForAssertion(() => Assert.Equal(1, Calls("lockBodyScroll")));

		await cut.InvokeAsync(() => _media.Flip(Wide, true));

		Assert.Single(cut.FindAll(".moka-bottom-sheet--pane"));
		Assert.Empty(cut.FindAll("[role=dialog]"));
		cut.WaitForAssertion(() => Assert.Equal(1, Calls("unlockBodyScroll")));
	}

	[Fact]
	public void BeforeTheBrowserHasSaid_TheSheetIsDrawnAsThePane()
	{
		SetRendererInfo(new RendererInfo("Static", false));

		IRenderedComponent<MokaBottomSheet> cut = Sheet("1000px");

		Assert.Single(cut.FindAll(".moka-bottom-sheet--pane"));
		Assert.Empty(_media.Watched);
	}

	[Theory]
	[InlineData("50%")]
	[InlineData("wide")]
	public void APaneFromThatIsntAWidth_KeepsTheSheet(string paneFrom)
	{
		IRenderedComponent<MokaBottomSheet> cut = Sheet(paneFrom);

		Assert.Empty(_media.Watched);
		Assert.Single(cut.FindAll("[role=dialog]"));
	}

	[Fact]
	public async Task EscapeInsideThePane_ClosesIt()
	{
		_media.Set(Wide, true);
		List<bool> changes = [];
		IRenderedComponent<MokaBottomSheet> cut = Sheet("1000px", changed: changes.Add);

		await cut.Find(".moka-bottom-sheet--pane").KeyDownAsync(new KeyboardEventArgs { Key = "Escape" });

		Assert.Equal([false], changes);
		Assert.Empty(cut.FindAll(".moka-bottom-sheet--pane"));
	}

	[Fact]
	public void WithoutPaneFrom_TheDrawerWatchesNothing()
	{
		IRenderedComponent<MokaDrawer> cut = Drawer(null);

		Assert.Empty(cut.FindComponents<MokaMediaQuery>());
		Assert.Equal("dialog", cut.Find(".moka-drawer").GetAttribute("role"));
	}

	[Fact]
	public void OnAWideWindow_TheDrawerIsAPane_KeepingItsTitleAndClose()
	{
		_media.Set(Wide, true);

		IRenderedComponent<MokaDrawer> cut = Drawer("1000px");

		IElement pane = cut.Find(".moka-drawer");
		Assert.Contains("moka-drawer--pane", pane.ClassList);
		Assert.Equal("region", pane.GetAttribute("role"));
		Assert.False(pane.HasAttribute("aria-modal"));
		Assert.Equal(pane.QuerySelector(".moka-drawer-title")!.Id, pane.GetAttribute("aria-labelledby"));
		Assert.NotNull(pane.QuerySelector(".moka-drawer-close"));
		Assert.Contains("width: 320px", pane.GetAttribute("style"), StringComparison.Ordinal);
		Assert.Empty(cut.FindAll(".moka-drawer-backdrop"));
		Assert.Equal(0, Calls("lockBodyScroll"));
		Assert.Equal(0, Calls("trapFocus"));
	}

	[Fact]
	public void OnANarrowWindow_TheDrawerIsModal()
	{
		_media.Set(Wide, false);

		IRenderedComponent<MokaDrawer> cut = Drawer("1000px");

		IElement drawer = cut.Find(".moka-drawer");
		Assert.DoesNotContain("moka-drawer--pane", drawer.ClassList);
		Assert.Equal("dialog", drawer.GetAttribute("role"));
		Assert.Equal("true", drawer.GetAttribute("aria-modal"));
		Assert.Single(cut.FindAll(".moka-drawer-backdrop"));
		cut.WaitForAssertion(() => Assert.Equal(1, Calls("lockBodyScroll")));
	}

	[Fact]
	public void ThePanesRules_PutItInThePagesFlow()
	{
		IReadOnlyDictionary<string, string> sheet = ScopedCss.Declarations("MokaBottomSheet.razor.css", ".moka-bottom-sheet--pane");
		IReadOnlyDictionary<string, string> drawer = ScopedCss.Declarations("MokaDrawer.razor.css", ".moka-drawer.moka-drawer--pane");

		Assert.Equal("var(--_sheet-pane-width)", sheet["width"]);
		Assert.Equal("none", sheet["animation"]);
		Assert.Equal("relative", drawer["position"]);
		Assert.Equal("auto", drawer["z-index"]);
		Assert.Equal("none", drawer["box-shadow"]);
	}

	[Fact]
	public void ByDefault_ThePaneStretches_AndCarriesNoPlacementClass()
	{
		_media.Set(Wide, true);

		IElement sheet = Sheet("1000px").Find(".moka-bottom-sheet--pane");
		IElement drawer = Drawer("1000px").Find(".moka-drawer--pane");

		Assert.DoesNotContain("moka-bottom-sheet--pane-", sheet.ClassName, StringComparison.Ordinal);
		Assert.DoesNotContain("moka-drawer--pane-", drawer.ClassName, StringComparison.Ordinal);
	}

	[Theory]
	[InlineData(MokaPanePlacement.Start, "start")]
	[InlineData(MokaPanePlacement.Sticky, "sticky")]
	public void PanePlacement_MarksThePane(MokaPanePlacement placement, string name)
	{
		_media.Set(Wide, true);

		IRenderedComponent<MokaBottomSheet> sheet = Sheet("1000px");
		sheet.Render(p => p.Add(x => x.PanePlacement, placement));
		IRenderedComponent<MokaDrawer> drawer = Drawer("1000px");
		drawer.Render(p => p.Add(x => x.PanePlacement, placement));

		Assert.Contains($"moka-bottom-sheet--pane-{name}", sheet.Find(".moka-bottom-sheet--pane").ClassName, StringComparison.Ordinal);
		Assert.Contains($"moka-drawer--pane-{name}", drawer.Find(".moka-drawer--pane").ClassName, StringComparison.Ordinal);
	}

	[Fact]
	public void PanePlacement_LeavesTheModalSheetAndDrawerAlone()
	{
		_media.Set(Wide, false);

		IRenderedComponent<MokaBottomSheet> sheet = Sheet("1000px");
		sheet.Render(p => p.Add(x => x.PanePlacement, MokaPanePlacement.Sticky));
		IRenderedComponent<MokaDrawer> drawer = Drawer("1000px");
		drawer.Render(p => p.Add(x => x.PanePlacement, MokaPanePlacement.Sticky));

		Assert.Empty(sheet.FindAll("[class*=pane-sticky]"));
		Assert.Empty(drawer.FindAll("[class*=pane-sticky]"));
	}

	[Fact]
	public void ATopOrBottomDrawerPane_IgnoresThePlacement()
	{
		_media.Set(Wide, true);

		IRenderedComponent<MokaDrawer> drawer = Drawer("1000px");
		drawer.Render(p => p
			.Add(x => x.Position, MokaDrawerPosition.Bottom)
			.Add(x => x.PanePlacement, MokaPanePlacement.Sticky));

		Assert.DoesNotContain("moka-drawer--pane-sticky", drawer.Find(".moka-drawer--pane").ClassName, StringComparison.Ordinal);
	}

	[Fact]
	public void AStickyPane_StaysBelowTheAppBar_AndInsideTheWindow()
	{
		IReadOnlyDictionary<string, string> sheet = ScopedCss.Declarations("MokaBottomSheet.razor.css", ".moka-bottom-sheet--pane-sticky");
		IReadOnlyDictionary<string, string> drawer = ScopedCss.Declarations("MokaDrawer.razor.css", ".moka-drawer.moka-drawer--pane-sticky");

		foreach (IReadOnlyDictionary<string, string> rule in new[] { sheet, drawer })
		{
			Assert.Equal("sticky", rule["position"]);
			Assert.Equal("start", rule["align-self"]);
			Assert.Contains("--moka-appbar-space", rule["--_pane-top"], StringComparison.Ordinal);
			Assert.Contains("--moka-action-bar-space", rule["max-height"], StringComparison.Ordinal);
		}
	}
}
