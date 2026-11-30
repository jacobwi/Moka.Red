using System.Text.Json;
using Moka.Red.Tests.Shared;

namespace Moka.Red.Core.Tests.Media;

/// <summary>
///     What moka-media.js does in a browser, run in Node.js over a stand-in <c>matchMedia</c> (<c>Script/media.mjs</c>):
///     one listener per query, .NET told only of flips, and every listener gone once the watcher lets go. Skipped where
///     Node.js isn't installed.
/// </summary>
public sealed class MediaScriptTests
{
	private static readonly Lazy<JsonElement?> Result = new(() => ScriptRunner.Run(
		["tests", "Moka.Red.Core.Tests", "Media", "Script", "media.mjs"],
		["src", "Moka.Red.Core", "wwwroot", "moka-media.js"]));

	[Fact]
	public void AWatch_AnswersWithTheQueryNow()
	{
		Assert.True(Step("firstAnswer").GetBoolean());
		Assert.False(Step("narrowAnswer").GetBoolean());
	}

	[Fact]
	public void AQueryWatchedTwice_HasOneListener()
	{
		Assert.True(Step("secondAnswer").GetBoolean());
		Assert.Equal(1, Step("listenersAfterTwoWatches").GetInt32());
	}

	[Fact]
	public void AFlip_IsSentToDotNet_WithTheQueryAndTheAnswer()
	{
		JsonElement heard = Assert.Single(Step("heardAfterFlip").EnumerateArray());
		Assert.Equal(["OnMediaChanged", "(min-width: 1000px)", "False"],
			heard.EnumerateArray().Select(part => part.ValueKind == JsonValueKind.String ? part.GetString()! : part.GetBoolean().ToString()));
	}

	[Fact]
	public void Unwatching_RemovesTheListener_AndDisposingRemovesTheRest()
	{
		Assert.Equal(0, Step("listenersAfterUnwatch").GetInt32());
		Assert.Equal(1, Step("heardAfterUnwatchedFlip").GetInt32());
		Assert.Equal(0, Step("listenersAfterDispose").GetInt32());
	}

	private static JsonElement Step(string name)
	{
		JsonElement? result = Result.Value;
		Assert.SkipUnless(result is not null, "Node.js isn't installed, so the media script can't be run.");
		return result!.Value.GetProperty(name);
	}
}
