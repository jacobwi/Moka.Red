using Microsoft.JSInterop;
using Moka.Red.Core.Media;

namespace Moka.Red.Core.Tests.Media;

// What the service asks the browser and when: one watch per query however many components watch it, flips passed on
// once, and the browser let go of a query when its last watch goes.
public sealed class MokaMediaQueryServiceTests
{
	private const string Wide = "(min-width: 1000px)";

	private readonly FakeRuntime _js = new();

	[Fact]
	public async Task AWatch_AnswersWithWhatTheBrowserSays()
	{
		_js.Watcher.Answers[Wide] = true;
		await using MokaMediaQueryService service = new(_js);

		await using MokaMediaWatch watch = await service.WatchAsync(Wide, _ => Task.CompletedTask);

		Assert.True(watch.Matches);
		Assert.True(service.Matches(Wide));
		Assert.Equal(["createWatcher"], _js.Module.Calls);
	}

	[Fact]
	public async Task AQueryNothingWatches_IsUnknown()
	{
		await using MokaMediaQueryService service = new(_js);

		Assert.Null(service.Matches(Wide));
	}

	[Fact]
	public async Task TwoWatchesOnOneQuery_AskTheBrowserOnce()
	{
		_js.Watcher.Answers[Wide] = false;
		await using MokaMediaQueryService service = new(_js);

		await using MokaMediaWatch first = await service.WatchAsync(Wide, _ => Task.CompletedTask);
		await using MokaMediaWatch second = await service.WatchAsync(Wide, _ => Task.CompletedTask);

		Assert.Equal([$"watch {Wide}"], _js.Watcher.Calls);
		Assert.False(second.Matches);
	}

	[Fact]
	public async Task AFlip_ReachesEveryWatch_Once()
	{
		_js.Watcher.Answers[Wide] = false;
		await using MokaMediaQueryService service = new(_js);
		List<string> heard = [];
		await using MokaMediaWatch first = await service.WatchAsync(Wide, matches => Heard(heard, "first", matches));
		await using MokaMediaWatch second = await service.WatchAsync(Wide, matches => Heard(heard, "second", matches));

		await service.OnMediaChanged(Wide, true);
		await service.OnMediaChanged(Wide, true);

		Assert.Equal(["first True", "second True"], heard);
		Assert.True(service.Matches(Wide));
	}

	[Fact]
	public async Task TheBrowserLetsGo_OnlyWhenTheLastWatchGoes()
	{
		_js.Watcher.Answers[Wide] = true;
		await using MokaMediaQueryService service = new(_js);
		MokaMediaWatch first = await service.WatchAsync(Wide, _ => Task.CompletedTask);
		MokaMediaWatch second = await service.WatchAsync(Wide, _ => Task.CompletedTask);

		await first.DisposeAsync();
		Assert.DoesNotContain($"unwatch {Wide}", _js.Watcher.Calls);

		await second.DisposeAsync();
		await second.DisposeAsync();
		Assert.Single(_js.Watcher.Calls, call => call == $"unwatch {Wide}");
		Assert.Null(service.Matches(Wide));
	}

	[Fact]
	public async Task AStoppedWatch_HearsNoMoreFlips()
	{
		_js.Watcher.Answers[Wide] = false;
		await using MokaMediaQueryService service = new(_js);
		List<string> heard = [];
		MokaMediaWatch watch = await service.WatchAsync(Wide, matches => Heard(heard, "watch", matches));

		await watch.DisposeAsync();
		await service.OnMediaChanged(Wide, true);

		Assert.Empty(heard);
	}

	[Fact]
	public async Task Disposing_LetsTheBrowserGoOfEveryQuery()
	{
		_js.Watcher.Answers[Wide] = true;
		MokaMediaQueryService service = new(_js);
		await service.WatchAsync(Wide, _ => Task.CompletedTask);

		await service.DisposeAsync();

		Assert.Contains("dispose", _js.Watcher.Calls);
		Assert.True(_js.Watcher.Disposed);
		await Assert.ThrowsAsync<ObjectDisposedException>(async () => await service.WatchAsync(Wide, _ => Task.CompletedTask));
	}

	private static Task Heard(List<string> heard, string who, bool matches)
	{
		heard.Add($"{who} {matches}");
		return Task.CompletedTask;
	}

	private sealed class FakeRuntime : IJSRuntime
	{
		public FakeRuntime()
		{
			Watcher = new FakeObject();
			Module = new FakeObject { Watcher = Watcher };
		}

		public FakeObject Module { get; }

		public FakeObject Watcher { get; }

		public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) =>
			InvokeAsync<TValue>(identifier, CancellationToken.None, args);

		public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args) =>
			identifier == "import" ? ValueTask.FromResult((TValue)(object)Module) : ValueTask.FromResult(default(TValue)!);
	}

	private sealed class FakeObject : IJSObjectReference
	{
		public Dictionary<string, bool> Answers { get; } = new(StringComparer.Ordinal);

		public List<string> Calls { get; } = [];

		public FakeObject? Watcher { get; init; }

		public bool Disposed { get; private set; }

		public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) =>
			InvokeAsync<TValue>(identifier, CancellationToken.None, args);

		public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
		{
			string? query = args is [string text, ..] ? text : null;
			Calls.Add(query is null ? identifier : $"{identifier} {query}");
			return identifier switch
			{
				"createWatcher" => ValueTask.FromResult((TValue)(object)Watcher!),
				"watch" => ValueTask.FromResult((TValue)(object)Answers[query!]),
				_ => ValueTask.FromResult(default(TValue)!)
			};
		}

		public ValueTask DisposeAsync()
		{
			Disposed = true;
			return ValueTask.CompletedTask;
		}
	}
}
