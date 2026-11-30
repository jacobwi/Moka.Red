using Microsoft.JSInterop;
using Moka.Red.Core.Base;

namespace Moka.Red.Core.Media;

/// <summary>
///     Default <see cref="IMokaMediaQueryService" />, scoped: one per circuit on Blazor Server, one per page on WebAssembly.
///     It imports Core's <c>moka-media.js</c> on the first watch, asks the browser about each query once, and counts the
///     watches on each, so the browser listens to a query while anything watches it and the circuit hears only flips.
/// </summary>
public sealed class MokaMediaQueryService : IMokaMediaQueryService, IAsyncDisposable
{
	private const string ModulePath = "./_content/Moka.Red.Core/moka-media.js";

	private readonly IJSRuntime _js;
	private readonly Dictionary<string, Query> _queries = new(StringComparer.Ordinal);
	private bool _disposed;
	private DotNetObjectReference<MokaMediaQueryService>? _self;
	private Task<IJSObjectReference?>? _watcher;

	/// <summary>Creates the service over the page's JS runtime.</summary>
	/// <param name="js">The JS runtime.</param>
	public MokaMediaQueryService(IJSRuntime js)
	{
		ArgumentNullException.ThrowIfNull(js);
		_js = js;
	}

	/// <inheritdoc />
	public bool? Matches(string query) =>
		query is not null && _queries.TryGetValue(query, out Query? entry) ? entry.Matches : null;

	/// <inheritdoc />
	public async ValueTask<MokaMediaWatch> WatchAsync(string query, Func<bool, Task> changed)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(query);
		ArgumentNullException.ThrowIfNull(changed);
		ObjectDisposedException.ThrowIf(_disposed, this);

		if (!_queries.TryGetValue(query, out Query? entry))
		{
			entry = new Query();
			_queries[query] = entry;
			entry.Started = StartAsync(query, entry);
		}

		Watcher watcher = new(changed);
		entry.Watchers.Add(watcher);
		MokaMediaWatch watch = new(query, () => Matches(query), () => StopAsync(query, entry, watcher));

		// Every watch waits for the first answer, so a second component asking while the browser is still answering
		// gets it too rather than an unknown.
		await entry.Started;
		return watch;
	}

	/// <summary>Called from JS when a watched query's answer flips.</summary>
	/// <param name="query">The media query.</param>
	/// <param name="matches">Whether it matches now.</param>
	/// <returns>A task that completes when every watch on the query has heard.</returns>
	[JSInvokable]
	public async Task OnMediaChanged(string query, bool matches)
	{
		if (!_queries.TryGetValue(query, out Query? entry) || entry.Matches == matches)
		{
			return;
		}

		entry.Matches = matches;
		foreach (Watcher watcher in entry.Watchers.ToArray())
		{
			await watcher.Changed(matches);
		}
	}

	/// <inheritdoc />
	public async ValueTask DisposeAsync()
	{
		if (_disposed)
		{
			return;
		}

		_disposed = true;
		_queries.Clear();
		if (_watcher is not null)
		{
			IJSObjectReference? watcher = await _watcher;
			await watcher.SafeInvokeVoidAsync("dispose");
			await watcher.SafeDisposeAsync();
		}

		_self?.Dispose();
	}

	private async Task StartAsync(string query, Query entry)
	{
		IJSObjectReference? watcher = await (_watcher ??= CreateWatcherAsync());
		if (watcher is null)
		{
			return;
		}

		try
		{
			entry.Matches = await watcher.InvokeAsync<bool>("watch", query);
		}
		catch (Exception ex) when (MokaJsInterop.IsCircuitGone(ex))
		{
		}
	}

	private async Task<IJSObjectReference?> CreateWatcherAsync()
	{
		try
		{
			IJSObjectReference module = await MokaJsModules.Get(_js, ModulePath, out _);
			_self ??= DotNetObjectReference.Create(this);
			return await module.InvokeAsync<IJSObjectReference>("createWatcher", _self);
		}
		catch (Exception ex) when (MokaJsInterop.IsCircuitGone(ex))
		{
			return null;
		}
	}

	private async ValueTask StopAsync(string query, Query entry, Watcher watcher)
	{
		entry.Watchers.Remove(watcher);
		if (entry.Watchers.Count > 0 || _disposed || !_queries.Remove(query))
		{
			return;
		}

		// A watch can go before its query's first answer has come back; the browser listens from that answer on. A new
		// watch on the same query meanwhile shares the browser's listener, which then has to stay.
		await entry.Started;
		if (_watcher is not null && !_queries.ContainsKey(query))
		{
			await (await _watcher).SafeInvokeVoidAsync("unwatch", query);
		}
	}

	private sealed class Query
	{
		public Task Started { get; set; } = Task.CompletedTask;

		public bool? Matches { get; set; }

		public List<Watcher> Watchers { get; } = [];
	}

	// A class rather than the delegate itself, so two watches with the same callback are counted apart.
	private sealed class Watcher(Func<bool, Task> changed)
	{
		public Func<bool, Task> Changed { get; } = changed;
	}
}
