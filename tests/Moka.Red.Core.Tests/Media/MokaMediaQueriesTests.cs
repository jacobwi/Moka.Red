using Microsoft.Extensions.DependencyInjection;
using Moka.Red.Core.Extensions;
using Moka.Red.Core.Media;

namespace Moka.Red.Core.Tests.Media;

public sealed class MokaMediaQueriesTests
{
	[Theory]
	[InlineData("1000px", "(min-width: 1000px)")]
	[InlineData(" 62.5rem ", "(min-width: 62.5rem)")]
	[InlineData("1000", "(min-width: 1000px)")]
	public void MinWidth_WritesAMediaQuery(string width, string query) =>
		Assert.Equal(query, MokaMediaQueries.MinWidth(width));

	[Fact]
	public void MaxWidth_WritesAMediaQuery() =>
		Assert.Equal("(max-width: 45rem)", MokaMediaQueries.MaxWidth("45rem"));

	// A media query has no box to take a percentage of, and anything else could end the query it's written into.
	[Theory]
	[InlineData("50%")]
	[InlineData("wide")]
	[InlineData("1000px) or (min-width: 0")]
	[InlineData("calc(100vw - 2rem)")]
	public void AnythingButAWindowWidth_IsRefused(string width)
	{
		Assert.False(MokaMediaQueries.TryReadWidth(width, out _));
		Assert.Throws<ArgumentException>(() => MokaMediaQueries.MinWidth(width));
	}

	[Fact]
	public void TryReadWidth_OfNull_IsFalse() => Assert.False(MokaMediaQueries.TryReadWidth(null, out _));

	[Fact]
	public void TheService_IsRegisteredOnce_AndAnAppsOwnWins()
	{
		ServiceCollection services = new();
		services.AddSingleton<IMokaMediaQueryService, Moka.Red.Tests.Shared.FakeMediaQueries>();

		services.AddMokaRedCore();
		services.AddMokaMediaQueries();

		ServiceDescriptor registered = Assert.Single(services, service => service.ServiceType == typeof(IMokaMediaQueryService));
		Assert.Equal(typeof(Moka.Red.Tests.Shared.FakeMediaQueries), registered.ImplementationType);
	}

	[Fact]
	public void AddMokaRedCore_RegistersTheService_Scoped()
	{
		ServiceCollection services = new();

		services.AddMokaRedCore();

		ServiceDescriptor registered = Assert.Single(services, service => service.ServiceType == typeof(IMokaMediaQueryService));
		Assert.Equal(ServiceLifetime.Scoped, registered.Lifetime);
		Assert.Equal(typeof(MokaMediaQueryService), registered.ImplementationType);
	}
}
