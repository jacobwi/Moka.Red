namespace Moka.Red.Core.Media;

/// <summary>
///     Tells .NET whether a CSS media query matches the browser, such as <c>(min-width: 1000px)</c>, and when that flips.
///     The browser keeps one listener per query however many components watch it, and sends nothing until an answer
///     changes. Registered by <c>AddMokaRedCore()</c>, <c>AddMokaRed()</c> and <c>AddMokaFeedback()</c>; in markup,
///     <see cref="MokaMediaQuery" /> does the same for one query.
/// </summary>
public interface IMokaMediaQueryService
{
	/// <summary>
	///     Whether <paramref name="query" /> matched when the browser last said, or null when nothing watches it yet,
	///     which is always the case while prerendering and on a static page.
	/// </summary>
	/// <param name="query">The media query, written as <see cref="WatchAsync" /> was given it.</param>
	/// <returns>The last answer, or null.</returns>
	bool? Matches(string query);

	/// <summary>
	///     Starts watching a media query. The browser can't be asked while prerendering, so call this from
	///     <c>OnAfterRenderAsync</c> of a component that renders interactively.
	/// </summary>
	/// <param name="query">The media query, such as one from <see cref="MokaMediaQueries.MinWidth" />.</param>
	/// <param name="changed">
	///     Called with the new answer each time it flips, never twice with the same one, on the renderer's thread. It
	///     should deal with its own failures: a component hands them to <c>DispatchExceptionAsync</c>.
	/// </param>
	/// <returns>The watch, whose <see cref="MokaMediaWatch.Matches" /> is the answer now. Dispose it to stop.</returns>
	ValueTask<MokaMediaWatch> WatchAsync(string query, Func<bool, Task> changed);
}
