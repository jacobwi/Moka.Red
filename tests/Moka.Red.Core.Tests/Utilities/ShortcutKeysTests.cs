using Moka.Red.Core.Utilities;

namespace Moka.Red.Core.Tests.Utilities;

// Shortcut hints are drawn as one key cap per key, so the context menu, the command palette and the
// search input all have to read "Ctrl+Shift+P" the same way.
public class ShortcutKeysTests
{
	[Theory]
	[InlineData("Ctrl+C", new[] { "Ctrl", "C" })]
	[InlineData("Ctrl+Shift+W", new[] { "Ctrl", "Shift", "W" })]
	[InlineData("Enter", new[] { "Enter" })]
	// Spaces around the separator are the writer's, not part of a key name.
	[InlineData("Ctrl + Shift + P", new[] { "Ctrl", "Shift", "P" })]
	// The plus key itself, which naive splitting turns into separators and loses.
	[InlineData("Ctrl++", new[] { "Ctrl", "+" })]
	[InlineData("+", new string[0])]
	[InlineData("", new string[0])]
	[InlineData(null, new string[0])]
	public void Split_NamesTheKeys(string? shortcut, string[] expected) =>
		Assert.Equal(expected, ShortcutKeys.Split(shortcut));

	// aria-keyshortcuts typed by hand drifts from the keys an app binds; this writes it from the same string.
	[Theory]
	[InlineData("Mod+B", "Control+B Meta+B")]
	[InlineData("Mod+Shift+P", "Control+Shift+P Meta+Shift+P")]
	[InlineData("Ctrl+Shift+P", "Control+Shift+P")]
	[InlineData("ctrl+k", "Control+K")]
	[InlineData("Cmd+Option+I", "Meta+Alt+I")]
	[InlineData("Alt+Space", "Alt+Space")]
	[InlineData("Ctrl++", "Control+Plus")]
	[InlineData("Esc", "Escape")]
	[InlineData("Shift+Up", "Shift+ArrowUp")]
	[InlineData("F5", "F5")]
	[InlineData("?", "?")]
	[InlineData("Ctrl+.", "Control+.")]
	public void ToAriaKeyShortcuts_WritesTheWaiAriaValue(string shortcut, string expected) =>
		Assert.Equal(expected, ShortcutKeys.ToAriaKeyShortcuts(shortcut));

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("Shift")]
	[InlineData("Ctrl+Mod")]
	[InlineData("Win+K")]
	public void ToAriaKeyShortcuts_IsNull_WhenTheHintBindsNoKey(string? shortcut) =>
		Assert.Null(ShortcutKeys.ToAriaKeyShortcuts(shortcut));
}
