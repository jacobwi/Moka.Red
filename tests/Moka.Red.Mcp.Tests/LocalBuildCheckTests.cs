namespace Moka.Red.Mcp.Tests;

// A session keeps the server it started with, so after a newer local build it described an older Moka.Red with no word
// of it: a session asked for a parameter the newer build has and was told there was none.
public sealed class LocalBuildCheckTests
{
	[Fact]
	public void ANewerBuild_IsNamed_WithHowToLoadIt()
	{
		string? note = LocalBuildCheck.Note("0.12.7+1111111aaaa", "0.12.12+c12b6ae9723");

		Assert.Equal("Note: this server describes Moka.Red 0.12.7 (1111111), and a newer local build (0.12.12 (c12b6ae)) exists. "
		             + "Reconnect the moka-red MCP server (/mcp) to load it.", note);
	}

	[Fact]
	public void TheSameVersionFromAnotherCommit_CountsAsNewer()
	{
		Assert.NotNull(LocalBuildCheck.Note("0.12.12+aaaaaaa1", "0.12.12+bbbbbbb2"));
	}

	[Theory]
	[InlineData("0.12.12+c12b6ae", "0.12.12+c12b6ae")]
	[InlineData("0.12.12+c12b6ae", null)]
	[InlineData("", "0.12.12+c12b6ae")]
	public void TheSameBuild_OrNoneToCompare_SaysNothing(string own, string? newest)
	{
		Assert.Null(LocalBuildCheck.Note(own, newest));
	}
}
