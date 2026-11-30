using System.Text.Json;
using Moka.Red.Tests.Shared;

namespace Moka.Red.Core.Tests.Overlays;

/// <summary>
///     What moka-scroll-lock.js does to the page, run in Node.js over a stand-in document
///     (<c>Script/scroll-lock.mjs</c>). Hiding the overflow took the page's scrollbar away, so every layout widened by
///     its width while a dialog, drawer or sheet was open. Skipped where Node.js isn't installed.
/// </summary>
public sealed class ScrollLockScriptTests
{
	private static readonly Lazy<JsonElement?> Result = new(() => ScriptRunner.Run(
		["tests", "Moka.Red.Core.Tests", "Overlays", "Script", "scroll-lock.mjs"],
		["src", "Moka.Red.Core", "wwwroot", "moka-scroll-lock.js"]));

	[Fact]
	public void WithAScrollbar_TheLockKeepsItsGutter_AndGivesItBack()
	{
		JsonElement[] steps = Case("scrollbar");

		Assert.Equal(("stable", "hidden"), State(steps[0]));
		Assert.Equal(("", ""), State(steps[1]));
	}

	[Fact]
	public void StackedLocks_KeepTheGutter_UntilTheLastOneGoes()
	{
		JsonElement[] steps = Case("stacked");

		Assert.Equal(("stable", "hidden"), State(steps[2]));
		Assert.Equal(("", ""), State(steps[3]));
	}

	[Fact]
	public void WithoutAScrollbar_NoGutterIsAdded()
	{
		JsonElement[] steps = Case("noScrollbar");

		Assert.Equal(("", "hidden"), State(steps[0]));
		Assert.Equal(("", ""), State(steps[1]));
	}

	[Fact]
	public void APageThatKeepsItsOwnGutter_IsLeftAlone()
	{
		Assert.Equal(("", "hidden"), State(Case("appKeepsGutter")[0]));
	}

	[Fact]
	public void ThePagesOwnValues_ComeBack()
	{
		Assert.Equal(("auto", ""), State(Case("inlineGutter")[1]));
		Assert.Equal(("", "clip"), State(Case("bodyOverflow")[1]));
	}

	[Fact]
	public void AnUnlockWithoutALock_ChangesNothing()
	{
		JsonElement[] steps = Case("extraUnlock");

		Assert.Equal(("", ""), State(steps[0]));
		Assert.Equal(("stable", "hidden"), State(steps[1]));
		Assert.Equal(("", ""), State(steps[2]));
	}

	private static (string Gutter, string Overflow) State(JsonElement step) =>
		(step.GetProperty("gutter").GetString()!, step.GetProperty("overflow").GetString()!);

	private static JsonElement[] Case(string name)
	{
		JsonElement? result = Result.Value;
		Assert.SkipUnless(result is not null, "Node.js isn't installed, so the scroll lock script can't be run.");
		return [.. result!.Value.GetProperty(name).EnumerateArray()];
	}
}
