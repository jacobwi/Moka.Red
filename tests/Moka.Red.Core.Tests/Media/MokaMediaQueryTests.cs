using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Moka.Red.Core.Media;
using Moka.Red.Tests.Shared;

namespace Moka.Red.Core.Tests.Media;

// The component in markup: it watches its query once it renders interactively, draws its content with the answer,
// reports flips through MatchesChanged, and lets go of the query when it changes or the component goes.
public sealed class MokaMediaQueryTests : BunitContext
{
	private const string Wide = "(min-width: 1000px)";
	private const string Narrow = "(max-width: 720px)";

	private readonly FakeMediaQueries _media = new();

	public MokaMediaQueryTests()
	{
		Services.AddSingleton<IMokaMediaQueryService>(_media);
		JSInterop.Mode = JSRuntimeMode.Loose;
	}

	private IRenderedComponent<MokaMediaQuery> RenderQuery(string? query, List<bool?>? heard = null) =>
		Render<MokaMediaQuery>(p => p
			.Add(x => x.Query, query)
			.Add(x => x.MatchesChanged, matches => heard?.Add(matches))
			.Add(x => x.ChildContent, (RenderFragment<bool?>)(matches => builder =>
				builder.AddContent(0, matches switch { true => "wide", false => "narrow", null => "unknown" }))));

	[Fact]
	public void WhilePrerendering_ItWatchesNothing_AndDrawsUnknown()
	{
		SetRendererInfo(new RendererInfo("Static", false));

		IRenderedComponent<MokaMediaQuery> cut = RenderQuery(Wide);

		Assert.Equal("unknown", cut.Markup);
		Assert.Empty(_media.Watched);
	}

	[Fact]
	public void Interactive_ItDrawsTheAnswer_AndReportsIt()
	{
		SetRendererInfo(new RendererInfo("Server", true));
		_media.Set(Wide, true);
		List<bool?> heard = [];

		IRenderedComponent<MokaMediaQuery> cut = RenderQuery(Wide, heard);

		Assert.Equal("wide", cut.Markup);
		Assert.Equal([Wide], _media.Watched);
		Assert.Equal([true], heard);
	}

	[Fact]
	public async Task AFlip_RedrawsAndReports()
	{
		SetRendererInfo(new RendererInfo("Server", true));
		_media.Set(Wide, true);
		List<bool?> heard = [];
		IRenderedComponent<MokaMediaQuery> cut = RenderQuery(Wide, heard);

		await cut.InvokeAsync(() => _media.Flip(Wide, false));

		Assert.Equal("narrow", cut.Markup);
		Assert.Equal([true, false], heard);
	}

	[Fact]
	public void ANewQuery_LetsTheOldOneGo()
	{
		SetRendererInfo(new RendererInfo("Server", true));
		_media.Set(Wide, true);
		_media.Set(Narrow, false);
		IRenderedComponent<MokaMediaQuery> cut = RenderQuery(Wide);

		cut.Render(p => p.Add(x => x.Query, Narrow));

		Assert.Equal([Wide, Narrow], _media.Watched);
		Assert.Equal([Wide], _media.Stopped);
		Assert.Equal("narrow", cut.Markup);
	}

	[Fact]
	public void NoQuery_WatchesNothing()
	{
		SetRendererInfo(new RendererInfo("Server", true));

		IRenderedComponent<MokaMediaQuery> cut = RenderQuery(" ");

		Assert.Empty(_media.Watched);
		Assert.Equal("unknown", cut.Markup);
	}

	[Fact]
	public async Task Disposing_LetsTheQueryGo()
	{
		SetRendererInfo(new RendererInfo("Server", true));
		_media.Set(Wide, true);
		IRenderedComponent<MokaMediaQuery> cut = RenderQuery(Wide);

		await cut.Instance.DisposeAsync();

		Assert.Empty(_media.Live);
	}

	[Fact]
	public async Task AFailingHandler_ReachesTheErrorBoundary()
	{
		SetRendererInfo(new RendererInfo("Server", true));
		_media.Set(Wide, true);
		bool fail = false;
		IRenderedComponent<ErrorBoundaryHost> cut = Render<ErrorBoundaryHost>(p => p.Add(x => x.Query, Wide)
			.Add(x => x.Changed, _ => fail ? throw new InvalidOperationException("broken") : Task.CompletedTask));

		fail = true;
		await cut.InvokeAsync(() => _media.Flip(Wide, false));

		Assert.Contains("caught broken", cut.Markup, StringComparison.Ordinal);
	}

	// A MokaMediaQuery inside an error boundary, whose MatchesChanged handler can fail.
	private sealed class ErrorBoundaryHost : ComponentBase
	{
		[Parameter]
		public string? Query { get; set; }

		[Parameter]
		public Func<bool?, Task> Changed { get; set; } = _ => Task.CompletedTask;

		protected override void BuildRenderTree(Microsoft.AspNetCore.Components.Rendering.RenderTreeBuilder builder)
		{
			builder.OpenComponent<Microsoft.AspNetCore.Components.Web.ErrorBoundary>(0);
			builder.AddComponentParameter(1, "ChildContent", (RenderFragment)(inner =>
			{
				inner.OpenComponent<MokaMediaQuery>(0);
				inner.AddComponentParameter(1, nameof(MokaMediaQuery.Query), Query);
				inner.AddComponentParameter(2, nameof(MokaMediaQuery.MatchesChanged), EventCallback.Factory.Create(this, Changed));
				inner.CloseComponent();
			}));
			builder.AddComponentParameter(2, "ErrorContent", (RenderFragment<Exception>)(ex => inner => inner.AddContent(0, $"caught {ex.Message}")));
			builder.CloseComponent();
		}
	}
}
