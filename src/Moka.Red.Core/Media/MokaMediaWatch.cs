namespace Moka.Red.Core.Media;

/// <summary>
///     One watch on a media query, from <see cref="IMokaMediaQueryService.WatchAsync" />. Dispose it to stop: the
///     browser stops listening once the last watch on a query goes.
/// </summary>
/// <param name="query">The media query watched.</param>
/// <param name="matches">Reads the query's answer now, or null while it isn't known.</param>
/// <param name="stop">Stops the watch. Called once, however many times the watch is disposed.</param>
public sealed class MokaMediaWatch(string query, Func<bool?> matches, Func<ValueTask> stop) : IAsyncDisposable
{
	private bool _stopped;

	/// <summary>The media query watched.</summary>
	public string Query { get; } = query;

	/// <summary>Whether the query matches now, or null while the browser hasn't said (a lost connection).</summary>
	public bool? Matches => matches();

	/// <inheritdoc />
	public ValueTask DisposeAsync()
	{
		if (_stopped)
		{
			return ValueTask.CompletedTask;
		}

		_stopped = true;
		return stop();
	}
}
