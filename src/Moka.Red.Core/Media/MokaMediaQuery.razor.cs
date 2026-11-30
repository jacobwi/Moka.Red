using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace Moka.Red.Core.Media;

/// <summary>
///     Whether a CSS media query matches the browser, for markup: <c>@bind-Matches</c> follows it, and
///     <see cref="ChildContent" /> is drawn with it. It renders no element of its own. The answer is null until the
///     browser has said, which is always the case while prerendering and on a static page, so a layout that must look
///     right before then belongs in CSS. Watches go through <see cref="IMokaMediaQueryService" />, so a page of these
///     on one query keeps one listener in the browser, and nothing reaches .NET until the answer flips.
/// </summary>
public sealed partial class MokaMediaQuery : ComponentBase
{
	private bool _disposed;
	private bool? _matches;
	private MokaMediaQueryService? _own;
	private IMokaMediaQueryService? _service;
	private MokaMediaWatch? _watch;
	private string? _watched;

	/// <summary>
	///     The media query, such as <c>(min-width: 1000px)</c> or one from <see cref="MokaMediaQueries" />. Null or blank
	///     watches nothing.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public string? Query { get; set; }

	/// <summary>
	///     Whether the query matches, for <c>@bind-Matches</c>. The component reports it through
	///     <see cref="MatchesChanged" />; a value passed in is only the parent's copy.
	/// </summary>
	[Parameter]
	public bool? Matches { get; set; }

	/// <summary>Raised when the answer changes: once the browser first says, then on each flip.</summary>
	[Parameter]
	public EventCallback<bool?> MatchesChanged { get; set; }

	/// <summary>Drawn with the answer, null until the browser has said.</summary>
	[Parameter]
	public RenderFragment<bool?>? ChildContent { get; set; }

	[Inject] private IServiceProvider Services { get; set; } = default!;

	[Inject] private IJSRuntime JsRuntime { get; set; } = default!;

	// A host that didn't call AddMokaRedCore still gets the query answered, by a service of this component's own.
	private IMokaMediaQueryService Service =>
		_service ??= Services.GetService<IMokaMediaQueryService>() ?? (_own = new MokaMediaQueryService(JsRuntime));

	/// <inheritdoc />
	public async ValueTask DisposeAsync()
	{
		if (_disposed)
		{
			return;
		}

		_disposed = true;
		if (_watch is not null)
		{
			await _watch.DisposeAsync();
			_watch = null;
		}

		if (_own is not null)
		{
			await _own.DisposeAsync();
		}
	}

	/// <inheritdoc />
	protected override async Task OnAfterRenderAsync(bool firstRender)
	{
		string? query = string.IsNullOrWhiteSpace(Query) ? null : Query;
		if (!RendererInfo.IsInteractive || string.Equals(query, _watched, StringComparison.Ordinal))
		{
			return;
		}

		_watched = query;
		if (_watch is not null)
		{
			await _watch.DisposeAsync();
			_watch = null;
		}

		if (query is null)
		{
			await ReportAsync(null);
			return;
		}

		MokaMediaWatch watch = await Service.WatchAsync(query, HearAsync);

		// The query can change, or the component go, while the browser answers.
		if (_disposed || !string.Equals(query, _watched, StringComparison.Ordinal))
		{
			await watch.DisposeAsync();
			return;
		}

		_watch = watch;
		await ReportAsync(watch.Matches);
	}

	// A flip arrives from JS, which swallows what a call from it throws, so a failing handler is handed to the error
	// boundary from here.
	private Task HearAsync(bool matches) => InvokeAsync(async () =>
	{
		try
		{
			await ReportAsync(matches);
		}
		catch (Exception ex) when (!_disposed)
		{
			await DispatchExceptionAsync(ex);
		}
	});

	private async Task ReportAsync(bool? matches)
	{
		if (_disposed || matches == _matches)
		{
			return;
		}

		_matches = matches;
		await MatchesChanged.InvokeAsync(matches);
		if (ChildContent is not null)
		{
			StateHasChanged();
		}
	}
}
