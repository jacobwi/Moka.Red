using Microsoft.AspNetCore.Components;
using Moka.Red.Core.Enums;
using Moka.Red.Core.Utilities;
using Moka.Red.Forms.Common;

namespace Moka.Red.Forms.PasswordField;

/// <summary>
///     A password input field with an optional visibility toggle button.
///     Shows eye/eye-off icon to reveal or hide the password.
/// </summary>
public partial class MokaPasswordField
{
	private readonly string _generatedId = $"moka-passwordfield-{Guid.NewGuid():N}";

	private bool _showPassword;

	// Id goes on the input, not a wrapper, so a label's for and getElementById reach the control.
	private string InputId => string.IsNullOrEmpty(Id) ? _generatedId : Id;

	/// <summary>Label text displayed above the input.</summary>
	[Parameter]
	public string? Label { get; set; }

	/// <summary>Helper text displayed below the input.</summary>
	[Parameter]
	public string? HelperText { get; set; }

	/// <summary>
	///     Whether <see cref="HelperText" /> says what the field is for (<see cref="MokaTextKind.Help" />), so a theme with
	///     descriptions turned off hides it, or what is so (<see cref="MokaTextKind.Fact" />, the default), such as a rule
	///     or a warning. An error always shows.
	/// </summary>
	[Parameter]
	public MokaTextKind HelperKind { get; set; }

	/// <summary>
	///     Content beside the field's box, in its row, such as a button that acts on the value. The label stays above
	///     and the helper text below, and on the new design a button here is as tall as the box.
	/// </summary>
	[Parameter]
	public RenderFragment? Actions { get; set; }

	/// <summary>Error text displayed below the input when in error state.</summary>
	[Parameter]
	public string? ErrorText { get; set; }

	/// <summary>Whether the field is required.</summary>
	[Parameter]
	public bool Required { get; set; }

	/// <summary>Whether the field can be left empty. Shows a quiet word beside the label. <see cref="Required" /> wins.</summary>
	[Parameter]
	public bool Optional { get; set; }

	/// <summary>Whether to show the visibility toggle button. Default true.</summary>
	[Parameter]
	public bool ShowToggle { get; set; } = true;

	/// <inheritdoc />
	protected override string RootClass => "moka-passwordfield";

	// ErrorText is the explicit override; without one, fall back to whatever the cascaded
	// EditContext reports, so DataAnnotations messages are actually visible.
	private bool HasError => !string.IsNullOrEmpty(ErrorText) || HasValidationError;

	/// <summary>Explicit <see cref="ErrorText" /> when set, otherwise the EditContext validation message.</summary>
	private string? ResolvedErrorText => !string.IsNullOrEmpty(ErrorText) ? ErrorText : ValidationErrorText;

	private string ResolvedInputType => _showPassword ? "text" : "password";

	private string ComputedCssClass { get; set; } = "";

	// The field wrapper is the outermost element, so the margin goes there. The input draws the
	// field's border, so it takes the padding and the radius.

	/// <inheritdoc />
	protected override string? ComponentStyle => Style;

	private string? WrapperStyle => new StyleBuilder()
		.AddStyle("margin", ResolvedMargin)
		.Build();

	private string? InputStyle => new StyleBuilder()
		.AddStyle("padding", ResolvedPadding)
		.AddStyle("border-radius", ResolvedRounding)
		.Build();

	private string InputCssClass { get; set; } = "";

	/// <inheritdoc />
	protected override void OnParametersSet()
	{
		base.OnParametersSet();
		ComputedCssClass = new CssBuilder(RootClass)
			.AddClass("moka-passwordfield--error", HasError)
			.AddClass(CssClass)
			.AddClass(Class)
			.Build();
		InputCssClass = new CssBuilder("moka-passwordfield-input")
			.AddClass($"moka-passwordfield-input--{SizeToKebab(Size)}")
			.AddClass("moka-passwordfield-input--has-end-icon", ShowToggle)
			.Build();
	}

	/// <inheritdoc />
	protected override bool TryParseValueFromString(string? value, out string result, out string validationErrorMessage)
	{
		result = value ?? string.Empty;
		validationErrorMessage = string.Empty;
		return true;
	}

	private void ToggleVisibility() => _showPassword = !_showPassword;

	private string? DescribedBy => MokaAttributes.DescribedBy(AdditionalAttributes,
		MokaFieldWrapper.HelperIdIfShown(InputId, HelperText, ResolvedErrorText));

	private IReadOnlyDictionary<string, object>? ControlAttributes => MokaAttributes.WithoutDescribedBy(AdditionalAttributes);
}
