using System.Text.Json;
using Moka.Red.Tests.Shared;

namespace Moka.Red.Core.Tests.Keys;

/// <summary>
///     moka-keys.js's <c>preventKeys</c> rule <c>unlessEmpty</c>, run in Node.js over stand-in elements
///     (<c>Script/prevent-keys.mjs</c>). A field whose Enter adds what was typed, such as a tag input, cancels Enter
///     only while it holds text, so Enter on an empty one still submits the form around it. Skipped where Node.js isn't
///     installed.
/// </summary>
public sealed class PreventKeysScriptTests
{
	private static readonly Lazy<JsonElement?> Result = new(() => ScriptRunner.Run(
		["tests", "Moka.Red.Core.Tests", "Keys", "Script", "prevent-keys.mjs"],
		["src", "Moka.Red.Core", "wwwroot", "moka-keys.js"]));

	[Theory]
	[InlineData("filled", true)]
	[InlineData("blank", false)]
	[InlineData("empty", false)]
	[InlineData("otherKey", false)]
	[InlineData("composing", false)]
	public void UnlessEmpty_CancelsEnter_OnlyWhileTheFieldHoldsText(string press, bool cancelled)
	{
		JsonElement? result = Result.Value;
		Assert.SkipUnless(result is not null, "Node.js isn't installed, so the key script can't be run.");

		Assert.Equal(cancelled, result!.Value.GetProperty(press).GetBoolean());
	}
}
