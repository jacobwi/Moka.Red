using Microsoft.AspNetCore.Components;
using Moka.Red.Core.Enums;
using Moka.Red.Core.Utilities;
using Moka.Red.Forms.Common;

namespace Moka.Red.Forms.Switch;

/// <summary>
///     A toggle switch input with a track and thumb slider design. The input is a checkbox with
///     <c>role="switch"</c>, so screen readers say "on" and "off" from its checked state. <c>Color</c> tints the
///     track when on and the focus ring; unset, both are the theme's primary color.
/// </summary>
public partial class MokaSwitch
{
	/// <summary>Helper text displayed below the switch.</summary>
	[Parameter]
	public string? HelperText { get; set; }

	/// <summary>
	///     Whether <see cref="HelperText" /> says what the switch is for (<see cref="MokaTextKind.Help" />), so a theme with
	///     descriptions turned off hides it, or what is so (<see cref="MokaTextKind.Fact" />, the default), such as a rule
	///     or a warning. An error always shows.
	/// </summary>
	[Parameter]
	public MokaTextKind HelperKind { get; set; }

	/// <inheritdoc />
	/// <summary>Error text displayed below the control. Overrides any EditContext message.</summary>
	[Parameter]
	public string? ErrorText { get; set; }

	/// <summary>True when an explicit <see cref="ErrorText" /> is set or the EditContext reports one.</summary>
	private bool HasError => !string.IsNullOrEmpty(ErrorText) || HasValidationError;

	/// <summary>Explicit <see cref="ErrorText" /> when set, otherwise the EditContext validation message.</summary>
	private string? ResolvedErrorText => !string.IsNullOrEmpty(ErrorText) ? ErrorText : ValidationErrorText;

	/// <inheritdoc />
	protected override string RootClass => "moka-switch";

	// No class without a Color, so the default switch keeps its markup and reads the accent through the fallback.
	private string ComputedCssClass => new CssBuilder(RootClass)
		.AddClass(Color is { } color ? $"moka-switch--{ColorToKebab(color)}" : null)
		.AddClass("moka-switch--disabled", Disabled)
		.AddClass("moka-switch--loading", Loading)
		.AddClass(CssClass) // InputBase's field classes: modified, valid, invalid
		.AddClass(Class)
		.Build();

	// The field wrapper is the outermost element, so the margin goes there. Padding widens the
	// clickable row. The radius shapes the track, since the row has no outline.

	/// <inheritdoc />
	protected override string? ComponentStyle => new StyleBuilder()
		.AddStyle("padding", ResolvedPadding)
		.AddStyle(Style)
		.Build();

	private string? WrapperStyle => new StyleBuilder()
		.AddStyle("margin", ResolvedMargin)
		.Build();

	private string? TrackStyle => new StyleBuilder()
		.AddStyle("border-radius", ResolvedRounding)
		.Build();

	private readonly string _generatedId = $"moka-switch-{Guid.NewGuid():N}";

	private string FieldId => string.IsNullOrEmpty(Id) ? _generatedId : Id;

	private string? DescribedBy => MokaAttributes.DescribedBy(AdditionalAttributes,
		MokaFieldWrapper.HelperIdIfShown(FieldId, HelperText, ResolvedErrorText));

	private IReadOnlyDictionary<string, object>? ControlAttributes => MokaAttributes.WithoutDescribedBy(AdditionalAttributes);
}
