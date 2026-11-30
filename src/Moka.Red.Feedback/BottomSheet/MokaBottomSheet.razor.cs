using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Moka.Red.Core.Base;
using Moka.Red.Core.Enums;
using Moka.Red.Core.Media;
using Moka.Red.Core.Utilities;
using Moka.Red.Feedback.Internal;

namespace Moka.Red.Feedback.BottomSheet;

/// <summary>
///     A slide-up panel from the bottom of the screen.
///     Common on mobile, useful for actions and forms.
///     Supports backdrop close, escape close, dragging the handle down to close, and body scroll lock.
///     It is modal: focus moves into the sheet when it opens, Tab stays inside, and focus goes back to
///     where it was when it closes. With <see cref="PaneFrom" /> it is a side pane on a wide window instead.
/// </summary>
public partial class MokaBottomSheet : MokaVisualComponentBase
{
	private const string DismissDragModule = "./_content/Moka.Red.Feedback/BottomSheet/MokaBottomSheet.razor.js";

	// Nothing used to move focus into the sheet, and its Escape handler only hears keys from inside,
	// so Escape did nothing until the user clicked into the sheet.
	private readonly MokaOverlayFocusTrap _focusTrap;
	private readonly string _headerId = $"moka-bottom-sheet-header-{Guid.NewGuid():N}";
	private DotNetObjectReference<MokaBottomSheet>? _dotNetRef;

	// The handle the drag-to-close listener sits on. Each open renders a new handle.
	private string? _dragHandleId;
	private ElementReference _handleRef;
	private IJSObjectReference? _jsModule;
	private Task<IJSObjectReference?>? _jsModuleImport;

	// What is rendered. The sheet closes itself (Escape, the backdrop, the handle), and Open only
	// replaces this when the parent passes a new value, so a parent render that repeats the old
	// value cannot reopen a sheet the user closed.
	private bool _open;
	private bool _openParameter;

	// The media query PaneFrom turns into, and whether it matches: null until the browser has said.
	private string? _paneQuery;
	private bool _scrollLocked;
	private ElementReference _sheetRef;
	private bool? _wide;

	// The trap goes through the module this sheet already imports for the scroll lock.
	/// <summary>Creates the bottom sheet.</summary>
	public MokaBottomSheet() => _focusTrap = new MokaOverlayFocusTrap(TrapFocusAsync, ReleaseFocusAsync);

	/// <summary>The sheet body content.</summary>
	[Parameter]
	public RenderFragment? ChildContent { get; set; }

	/// <summary>Optional header content displayed at the top of the sheet.</summary>
	[Parameter]
	public RenderFragment? Header { get; set; }

	/// <summary>
	///     Whether the bottom sheet is currently visible. Two-way bindable. The sheet can also close
	///     itself and reports that through <see cref="OpenChanged" />; a new value from the parent
	///     replaces that state.
	/// </summary>
	[Parameter]
	public bool Open { get; set; }

	/// <summary>Callback invoked when the open state changes.</summary>
	[Parameter]
	public EventCallback<bool> OpenChanged { get; set; }

	/// <summary>
	///     Whether a click on the backdrop, the area above the sheet, closes it. Defaults to true. The
	///     press and the release must both land on the backdrop, so a drag that starts in the sheet
	///     and ends outside it does not close it.
	/// </summary>
	[Parameter]
	public bool CloseOnBackdrop { get; set; } = true;

	/// <summary>Whether pressing Escape closes the sheet. Defaults to true.</summary>
	[Parameter]
	public bool CloseOnEscape { get; set; } = true;

	/// <summary>Maximum height of the sheet. Defaults to "70vh".</summary>
	[Parameter]
	public string MaxHeight { get; set; } = "70vh";

	/// <summary>
	///     Whether to show a drag handle at the top. Defaults to true. Dragging the handle down past 30%
	///     of the sheet's height, or 120px on a tall sheet, closes the sheet; a shorter drag lets it
	///     slide back. Without the handle the sheet cannot be dragged.
	/// </summary>
	[Parameter]
	public bool ShowHandle { get; set; } = true;

	/// <summary>Whether to expand to full screen height. Defaults to false.</summary>
	[Parameter]
	public bool FullScreen { get; set; }

	/// <summary>Whether to prevent body scrolling when open. Defaults to true.</summary>
	[Parameter]
	public bool PreventScroll { get; set; } = true;

	/// <summary>
	///     The window width from which the sheet is a side pane instead: drawn where its markup sits, beside the content
	///     around it, with its header and content, and no backdrop, handle, focus trap or scroll lock, so the page stays
	///     usable. <see cref="Open" /> still decides whether it shows, and Escape inside it still closes it. Below that
	///     width it is the modal sheet. A CSS length such as <c>"1000px"</c> or <c>"62.5rem"</c>, a bare number read as
	///     pixels; null, the default, and anything that isn't a length keep it a sheet at every width. Until the browser
	///     has said how wide the window is, while prerendering and on a static page, it's drawn as the pane. Moving
	///     between the two draws the content again, so state the content keeps in its own components starts over.
	/// </summary>
	[Parameter]
	public string? PaneFrom { get; set; }

	/// <summary>The pane's width, once <see cref="PaneFrom" /> applies. Any CSS width. Defaults to "22.5rem".</summary>
	[Parameter]
	public string PaneWidth { get; set; } = "22.5rem";

	/// <summary>
	///     How the pane sits in the row around it, once <see cref="PaneFrom" /> applies: <see cref="MokaPanePlacement.Stretch" />,
	///     the default, is as tall as the row; <see cref="MokaPanePlacement.Start" /> is as tall as its content;
	///     <see cref="MokaPanePlacement.Sticky" /> stays in view while the page scrolls, below a fixed app bar, and its
	///     content scrolls inside it. Start and Sticky need the row's items not to stretch past them, which a flex or grid
	///     row allows.
	/// </summary>
	[Parameter]
	public MokaPanePlacement PanePlacement { get; set; }

	[Inject] private IJSRuntime JsRuntime { get; set; } = default!;

	/// <inheritdoc />
	protected override string RootClass => "moka-bottom-sheet";

	private string SheetCss => new CssBuilder(RootClass)
		.AddClass("moka-bottom-sheet--fullscreen", FullScreen)
		.AddClass(Class)
		.Build();

	// Drawn as the pane while the window is wide enough, and while that isn't known yet.
	private bool ShowsPane => _paneQuery is not null && _wide != false;

	private string PaneCss => new CssBuilder(RootClass)
		.AddClass("moka-bottom-sheet--pane")
		.AddClass("moka-bottom-sheet--pane-start", PanePlacement == MokaPanePlacement.Start)
		.AddClass("moka-bottom-sheet--pane-sticky", PanePlacement == MokaPanePlacement.Sticky)
		.AddClass(Class)
		.Build();

	private string? PaneStyle => SpacingStyle()
		.AddStyle("--_sheet-pane-width", PaneWidth)
		.AddStyle(Style)
		.Build();

	// The sheet is the box the user sees, so it takes the margin, padding and radius. A full-screen
	// sheet stretches to the wrapper in CSS instead of taking 100vh, which a margin would push off
	// the top of the screen.
	private string? SheetStyle => SpacingStyle()
		.AddStyle("max-height", MaxHeight, !FullScreen)
		.AddStyle(Style)
		.Build();

	/// <inheritdoc />
	protected override bool ShouldRender() => true;

	/// <inheritdoc />
	protected override async Task OnParametersSetAsync()
	{
		await base.OnParametersSetAsync();

		string? paneQuery = MokaMediaQueries.TryReadWidth(PaneFrom, out string? width) ? MokaMediaQueries.MinWidth(width) : null;
		if (!string.Equals(paneQuery, _paneQuery, StringComparison.Ordinal))
		{
			_paneQuery = paneQuery;
			_wide = null;
		}

		if (Open == _openParameter)
		{
			return;
		}

		_openParameter = Open;
		if (Open == _open)
		{
			return;
		}

		_open = Open;
		await SyncScrollLockAsync();
	}

	/// <inheritdoc />
	protected override async Task OnAfterRenderAsync(bool firstRender)
	{
		// Every close path (Escape, the backdrop, the handle, the parent) ends in a render without the
		// sheet, and the trap hands focus back after it. A pane is not modal, so it takes neither the trap nor the lock,
		// and a window that turns wide or narrow while the sheet is open moves both.
		await _focusTrap.SyncAsync(() => _open && !ShowsPane, _sheetRef);
		await SyncScrollLockAsync();
		await SyncDismissDragAsync();
	}

	/// <summary>Called from JS when the handle was dragged down far enough to close the sheet.</summary>
	[JSInvokable]
	public async Task OnHandleDraggedDown()
	{
		await CloseAsync();

		// A call from JS is not a UI event, so nothing renders on its own, and an unbound
		// OpenChanged renders nobody.
		StateHasChanged();
	}

	// The listener goes away with the handle element, when the sheet closes or the handle is hidden,
	// so only a new handle needs setting up.
	private async Task SyncDismissDragAsync()
	{
		string? handle = _open && ShowHandle && !ShowsPane ? _handleRef.Id : null;
		if (string.Equals(handle, _dragHandleId, StringComparison.Ordinal))
		{
			return;
		}

		_dragHandleId = handle;
		if (handle is null)
		{
			return;
		}

		_dotNetRef ??= DotNetObjectReference.Create(this);
		await SafeModuleInvokeVoidAsync(DismissDragModule, "bindDismissDrag", _dotNetRef, _sheetRef, _handleRef);
	}

	private async ValueTask<int> TrapFocusAsync(ElementReference sheet)
	{
		await EnsureJsModuleAsync();

		if (_jsModule is null)
		{
			return 0;
		}

		try
		{
			return await _jsModule.InvokeAsync<int>("trapFocus", sheet);
		}
		catch (Exception ex) when (MokaJsInterop.IsCircuitGone(ex))
		{
			return 0;
		}
	}

	private async ValueTask ReleaseFocusAsync(int handle) =>
		await _jsModule.SafeInvokeVoidAsync("releaseFocus", handle);

	// lockBodyScroll is reference counted on the JS side, so every lock this component
	// takes must be released exactly once - hence the _scrollLocked guard on both sides.
	private Task SyncScrollLockAsync() => _open && PreventScroll && !ShowsPane ? LockScrollAsync() : UnlockScrollAsync();

	private async Task LockScrollAsync()
	{
		if (_scrollLocked)
		{
			return;
		}

		// Claimed before the await: a sheet created open gets here from OnParametersSetAsync and
		// again from its first render while the import is still running, and a second lock would
		// keep the page locked after the sheet closes.
		_scrollLocked = true;

		await EnsureJsModuleAsync();

		if (!await _jsModule.SafeInvokeVoidAsync("lockBodyScroll"))
		{
			_scrollLocked = false;
		}
	}

	private async Task UnlockScrollAsync()
	{
		if (!_scrollLocked)
		{
			return;
		}

		_scrollLocked = false;
		await _jsModule.SafeInvokeVoidAsync("unlockBodyScroll");
	}

	private async Task HandleBackdropClick()
	{
		if (CloseOnBackdrop)
		{
			await CloseAsync();
		}
	}

	private async Task HandleKeyDown(KeyboardEventArgs e)
	{
		if (CloseOnEscape && e.Key == "Escape")
		{
			await CloseAsync();
		}
	}

	private async Task CloseAsync()
	{
		// A second Escape or click can arrive before the render that removes the sheet.
		if (!_open)
		{
			return;
		}

		_open = false;
		await UnlockScrollAsync();

		if (OpenChanged.HasDelegate)
		{
			await OpenChanged.InvokeAsync(false);
		}
	}

	// OnParametersSetAsync and OnAfterRenderAsync can both ask for the module while an import is
	// still in flight, so they share one import instead of racing two.
	private async ValueTask EnsureJsModuleAsync()
	{
		if (_jsModule is not null)
		{
			return;
		}

		_jsModuleImport ??= ImportJsModuleAsync();
		_jsModule = await _jsModuleImport;

		if (_jsModule is null)
		{
			// Prerendering or a lost circuit: let a later call try again.
			_jsModuleImport = null;
		}
	}

	private async Task<IJSObjectReference?> ImportJsModuleAsync()
	{
		try
		{
			return await JsRuntime.InvokeAsync<IJSObjectReference>(
				"import", "./_content/Moka.Red.Feedback/moka-dialog.js");
		}
		catch (Exception ex) when (MokaJsInterop.IsCircuitGone(ex))
		{
			// The circuit ended before the import came back. Disposal awaits this task, so it must not throw.
			return null;
		}
		catch (InvalidOperationException)
		{
			// JS interop attempted during prerendering
			return null;
		}
	}

	/// <inheritdoc />
	protected override async ValueTask DisposeAsyncCore()
	{
		// An import still in flight is awaited, so its module is disposed below instead of leaking.
		if (_jsModule is null && _jsModuleImport is not null)
		{
			_jsModule = await _jsModuleImport;
		}

		await _focusTrap.ReleaseAsync();
		await UnlockScrollAsync();

		await _jsModule.SafeDisposeAsync();
		_jsModule = null;

		_dotNetRef?.Dispose();
		await base.DisposeAsyncCore();
	}
}
