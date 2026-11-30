using Moka.Red.Core.Media;

namespace Moka.Red.Tests.Shared;

// Media queries a test answers. Each query starts with the answer Set gave it, null when none, and Flip changes it and
// tells every watch on it, as the browser's change event would. Linked into the test projects of the components that
// watch a media query.
internal sealed class FakeMediaQueries : IMokaMediaQueryService
{
	private readonly Dictionary<string, bool?> _answers = new(StringComparer.Ordinal);
	private readonly List<(string Query, Func<bool, Task> Changed)> _watches = [];

	public List<string> Watched { get; } = [];

	public List<string> Stopped { get; } = [];

	public IReadOnlyList<string> Live => [.. _watches.Select(watch => watch.Query)];

	public void Set(string query, bool? matches) => _answers[query] = matches;

	public bool? Matches(string query) => _answers.GetValueOrDefault(query);

	public ValueTask<MokaMediaWatch> WatchAsync(string query, Func<bool, Task> changed)
	{
		(string, Func<bool, Task>) entry = (query, changed);
		_watches.Add(entry);
		Watched.Add(query);
#pragma warning disable CA2000 // The caller owns the watch and disposes it.
		MokaMediaWatch watch = new(query, () => Matches(query), () =>
		{
			_watches.Remove(entry);
			Stopped.Add(query);
			return ValueTask.CompletedTask;
		});
#pragma warning restore CA2000
		return ValueTask.FromResult(watch);
	}

	public async Task Flip(string query, bool matches)
	{
		_answers[query] = matches;
		foreach ((string watched, Func<bool, Task> changed) in _watches.ToArray())
		{
			if (string.Equals(watched, query, StringComparison.Ordinal))
			{
				await changed(matches);
			}
		}
	}
}
