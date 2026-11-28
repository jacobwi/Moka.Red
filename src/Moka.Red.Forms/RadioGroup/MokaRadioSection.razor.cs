using Microsoft.AspNetCore.Components;
using Moka.Red.Core.Utilities;

namespace Moka.Red.Forms.RadioGroup;

/// <summary>
///     A run of <see cref="MokaRadioItem{TValue}" /> cards under a heading, inside a <see cref="MokaRadioGroup{TValue}" />
///     with <c>Cards</c>, such as light and dark themes in one picker. The cards keep the group's columns, and a new section
///     starts a new row. In a <c>Browse</c> group the sections stay one list with one tab stop: each is a labelled
///     <c>role="group"</c> of its options, and the arrow keys cross from one section to the next.
/// </summary>
public partial class MokaRadioSection
{
	private readonly string _labelId = $"moka-radio-section-{Guid.NewGuid():N}";

	/// <summary>The heading over the section's cards. It names the section for screen readers in a <c>Browse</c> group.</summary>
	[Parameter]
	public string? Label { get; set; }

	/// <summary>
	///     A number after the heading, as in "Dark pages 6", drawn muted in the mono font with tabular figures, as
	///     <c>MokaSegment.Count</c> is. It sits inside the heading, so it is part of the section's name in a <c>Browse</c>
	///     group.
	/// </summary>
	[Parameter]
	public int? Count { get; set; }

	/// <summary>The section's <see cref="MokaRadioItem{TValue}" />s.</summary>
	[Parameter]
	public RenderFragment? ChildContent { get; set; }

	[CascadingParameter]
	private IRadioSectionHost? Group { get; set; }

	/// <inheritdoc />
	protected override string RootClass => "moka-radio-section";

	/// <inheritdoc />
	protected override string CssClass => new CssBuilder(RootClass)
		.AddClass(Class)
		.Build();

	private bool Browses => Group?.Browses ?? false;

	private bool HasLabel => !string.IsNullOrEmpty(Label) || Count is not null;

	private string LabelId => $"{_labelId}-label";

	// A listbox may hold groups of options. A radio group holds radios, so there the heading is only drawn.
	private string? Role => Browses ? "group" : null;

	private string? LabelledBy => Browses && HasLabel ? LabelId : null;
}
