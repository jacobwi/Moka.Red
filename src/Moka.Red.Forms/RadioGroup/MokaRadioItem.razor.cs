using System.Globalization;
using Microsoft.AspNetCore.Components;
using Moka.Red.Core.Base;
using Moka.Red.Core.Enums;
using Moka.Red.Core.Utilities;

namespace Moka.Red.Forms.RadioGroup;

/// <summary>
///     A single radio button item within a <see cref="MokaRadioGroup{TValue}" />.
///     Reads the selection from the parent group, which it gets as a cascading parameter.
/// </summary>
/// <typeparam name="TValue">The type of the value this radio item represents.</typeparam>
public partial class MokaRadioItem<TValue> : MokaComponentBase
{
	[CascadingParameter] private MokaRadioGroup<TValue>? ParentGroup { get; set; }

	/// <summary>The value this radio item represents. Required.</summary>
	[Parameter]
	[EditorRequired]
	public TValue Value { get; set; } = default!;

	/// <summary>Label text for this radio item.</summary>
	[Parameter]
	public string? Label { get; set; }

	/// <summary>Custom label content. Overrides <see cref="Label" />.</summary>
	[Parameter]
	public RenderFragment? ChildContent { get; set; }

	/// <summary>Whether this radio item is disabled.</summary>
	[Parameter]
	public bool Disabled { get; set; }

	/// <summary>
	///     The picture above the name, when the group has <see cref="MokaRadioGroup{TValue}.Cards" />. Hidden from
	///     screen readers, because the name says what it shows.
	/// </summary>
	[Parameter]
	public RenderFragment? Preview { get; set; }

	/// <summary>A line under the name, on a plain radio and on a card. It's part of what the radio is called.</summary>
	[Parameter]
	public string? Hint { get; set; }

	/// <summary>
	///     Whether <see cref="Hint" /> says what the choice is for (<see cref="MokaTextKind.Help" />), so a theme with
	///     descriptions turned off hides it, or what is so (<see cref="MokaTextKind.Fact" />, the default).
	/// </summary>
	[Parameter]
	public MokaTextKind HintKind { get; set; }

	/// <inheritdoc />
	protected override string RootClass => "moka-radio-item";

	private bool IsSelected => ParentGroup?.IsSelected(Value) ?? false;

	private string? PostedValue => Convert.ToString(Value, CultureInfo.InvariantCulture);

	internal bool IsDisabled => Disabled || (ParentGroup?.Disabled ?? false);

	private bool IsCard => ParentGroup?.Cards ?? false;

	private bool InBrowse => ParentGroup?.Browses ?? false;

	private bool OneLineHint => ParentGroup is { WrapHints: false };

	private string HintCssClass => new CssBuilder("moka-radio-item__hint")
		.AddClass("moka-radio-item__hint--one-line", OneLineHint)
		.AddClass("moka-about", HintKind == MokaTextKind.Help)
		.Build();

	private string? HintTitle => OneLineHint ? Hint : null;

	private readonly string _key = Guid.NewGuid().ToString("N");

	private string OptionId => string.IsNullOrEmpty(Id) ? $"moka-radio-option-{_key}" : Id;

	/// <inheritdoc />
	protected override void OnInitialized() => ParentGroup?.AddOption(_key, this);

	/// <inheritdoc />
	protected override ValueTask DisposeAsyncCore()
	{
		ParentGroup?.RemoveOption(_key);
		return base.DisposeAsyncCore();
	}

	/// <inheritdoc />
	protected override string CssClass => new CssBuilder(RootClass)
		.AddClass("moka-radio-item--selected", IsSelected)
		.AddClass("moka-radio-item--disabled", IsDisabled)
		.AddClass("moka-radio-item--card", IsCard)
		.AddClass("moka-radio-item--option", InBrowse)
		.AddClass("moka-radio-item--hinted", !IsCard && Hint is not null)
		.AddClass(Class)
		.Build();

	/// <summary>Radio item checks selection state each render.</summary>
	protected override bool ShouldRender() => true;

	// A radio only raises change when it becomes checked, by a click on the row or an arrow key.
	private void HandleChange(ChangeEventArgs e)
	{
		if (!IsDisabled)
		{
			ParentGroup?.SelectValue(Value);
		}
	}
}
