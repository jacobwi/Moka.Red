using Moka.Red.Tests.Shared;

namespace Moka.Red.Forms.Tests.Components;

// States the new design's base rules outweighed: the upload zone kept its resting border with focus inside it, the emoji
// picker's button lost its open fill, and a field with an error turned the accent color while focused.
public sealed class GateStateRulesTests
{
	[Fact]
	public void TheUploadZone_TakesTheAccentBorder_WithFocusInside() =>
		Assert.Equal("var(--moka-color-primary)",
			ScopedCss.Declarations("MokaFileUpload.razor.css", ".moka-gate .moka-fileupload-dropzone:has(:focus-visible)").GetValueOrDefault("border-color"));

	[Fact]
	public void TheEmojiPickersButton_StaysFilledWhileOpen() =>
		Assert.Equal("var(--moka-color-surface-raised)",
			ScopedCss.Declarations("MokaEmojiPicker.razor.css", ".moka-gate .moka-emoji-picker__button[aria-expanded=\"true\"]").GetValueOrDefault("background"));

	[Theory]
	[InlineData("MokaDatePicker.razor.css", ".moka-gate .moka-field--error .moka-datepicker-input:focus")]
	[InlineData("MokaTimePicker.razor.css", ".moka-gate .moka-field--error .moka-timepicker-input:focus")]
	[InlineData("MokaColorPicker.razor.css", ".moka-gate .moka-field--error .moka-colorpicker-input:focus")]
	public void AFieldWithAnError_KeepsItsBorderWhileFocused(string css, string selector)
	{
		IReadOnlyDictionary<string, string> focused = ScopedCss.Declarations(css, selector);

		Assert.Equal("var(--moka-color-error)", focused.GetValueOrDefault("border-color"));
		Assert.Equal("var(--moka-focus-ring-error)", focused.GetValueOrDefault("box-shadow"));
	}
}
