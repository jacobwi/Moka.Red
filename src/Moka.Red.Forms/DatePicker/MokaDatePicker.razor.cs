using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Moka.Red.Core.Base;
using Moka.Red.Core.Enums;
using Moka.Red.Core.Utilities;
using Moka.Red.Forms.Common;
using Microsoft.JSInterop;

namespace Moka.Red.Forms.DatePicker;

/// <summary>
///     A date input component with an inline calendar dropdown.
/// </summary>
public partial class MokaDatePicker
{
	private const string PopupModule = "./_content/Moka.Red.Core/moka-popup.js";

	private readonly string _generatedId = $"moka-datepicker-{Guid.NewGuid():N}";
	private ElementReference _backdrop;
	private DateTime _displayMonth = new(DateTime.Today.Year, DateTime.Today.Month, 1);
	private bool _isOpen;
	private ElementReference _panel;
	private bool _panelShown;
	private ElementReference _root;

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

	/// <summary>Placeholder text displayed when no date is selected.</summary>
	[Parameter]
	public string Placeholder { get; set; } = "Select date...";

	/// <summary>Display format for the date. Default is "yyyy-MM-dd".</summary>
	[Parameter]
	public string Format { get; set; } = "yyyy-MM-dd";

	/// <summary>Minimum selectable date.</summary>
	[Parameter]
	public DateTime? Min { get; set; }

	/// <summary>Maximum selectable date.</summary>
	[Parameter]
	public DateTime? Max { get; set; }

	/// <summary>First day of the week. Default is Monday.</summary>
	[Parameter]
	public DayOfWeek FirstDayOfWeek { get; set; } = DayOfWeek.Monday;

	/// <summary>Whether to show the Today button. Default is true.</summary>
	[Parameter]
	public bool ShowTodayButton { get; set; } = true;

	/// <summary>Whether to show the Clear button. Default is true.</summary>
	[Parameter]
	public bool ShowClearButton { get; set; } = true;

	/// <summary>Whether the input is read-only.</summary>
	[Parameter]
	public bool ReadOnly { get; set; }

	/// <inheritdoc />
	protected override string RootClass => "moka-datepicker";

	// ErrorText is the explicit override; without one, fall back to whatever the cascaded
	// EditContext reports, so DataAnnotations messages are actually visible.
	private bool HasError => !string.IsNullOrEmpty(ErrorText) || HasValidationError;

	/// <summary>Explicit <see cref="ErrorText" /> when set, otherwise the EditContext validation message.</summary>
	private string? ResolvedErrorText => !string.IsNullOrEmpty(ErrorText) ? ErrorText : ValidationErrorText;

	private string InputCssClass => new CssBuilder("moka-datepicker-input")
		.AddClass($"moka-datepicker-input--{SizeToKebab(Size)}")
		.Build();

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

	private string DisplayValue => CurrentValue?.ToString(Format, CultureInfo.InvariantCulture) ?? "";

	private IEnumerable<string> WeekdayHeaders
	{
		get
		{
			CultureInfo culture = CultureInfo.CurrentCulture;
			int firstDay = (int)FirstDayOfWeek;
			for (int i = 0; i < 7; i++)
			{
				string dayName = culture.DateTimeFormat.AbbreviatedDayNames[(firstDay + i) % 7];
				yield return dayName[..2];
			}
		}
	}

	/// <inheritdoc />
	protected override bool ShouldRender() => true;

	/// <inheritdoc />
	protected override async Task OnAfterRenderAsync(bool firstRender)
	{
		// The calendar goes to the top layer, out of reach of an ancestor's overflow and of later stacking contexts.
		if (_panelShown != _isOpen)
		{
			_panelShown = _isOpen;
			if (_isOpen)
			{
				await SafeModuleInvokeVoidAsync(PopupModule, "open", _generatedId, _panel, _root, _backdrop,
					new Dictionary<string, object?> { ["placement"] = "bottom-start" });
			}
			else
			{
				await SafeModuleInvokeVoidAsync(PopupModule, "close", _generatedId);
			}
		}
	}

	/// <inheritdoc />
	protected override async ValueTask DisposeAsyncCore()
	{
		if (_panelShown)
		{
			_panelShown = false;
			await SafeModuleInvokeVoidAsync(PopupModule, "close", _generatedId);
		}

		await base.DisposeAsyncCore();
	}

	private IEnumerable<DateTime> GetCalendarDays()
	{
		var firstOfMonth = new DateTime(_displayMonth.Year, _displayMonth.Month, 1);
		int firstDayOffset = ((int)firstOfMonth.DayOfWeek - (int)FirstDayOfWeek + 7) % 7;
		DateTime startDate = firstOfMonth.AddDays(-firstDayOffset);

		for (int i = 0; i < 42; i++)
		{
			yield return startDate.AddDays(i);
		}
	}

	private bool IsDayDisabled(DateTime day) =>
		(Min.HasValue && day.Date < Min.Value.Date) ||
		(Max.HasValue && day.Date > Max.Value.Date);

	private string DayCssClass(DateTime day) => new CssBuilder("moka-datepicker-day")
		.AddClass("moka-datepicker-day--other-month", day.Month != _displayMonth.Month)
		.AddClass("moka-datepicker-day--today", day.Date == DateTime.Today)
		.AddClass("moka-datepicker-day--selected", CurrentValue.HasValue && day.Date == CurrentValue.Value.Date)
		.AddClass("moka-datepicker-day--disabled", IsDayDisabled(day))
		.Build();

	private void SelectDate(DateTime day)
	{
		if (IsDayDisabled(day))
		{
			return;
		}

		CurrentValue = day.Date;
		_isOpen = false;
	}

	private void ToggleCalendar()
	{
		if (ReadOnly || Disabled)
		{
			return;
		}

		_isOpen = !_isOpen;
		if (_isOpen && CurrentValue.HasValue)
		{
			_displayMonth = new DateTime(CurrentValue.Value.Year, CurrentValue.Value.Month, 1);
		}
		else if (_isOpen)
		{
			_displayMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
		}
	}

	private void CloseCalendar() => _isOpen = false;

	private void PrevMonth() => _displayMonth = _displayMonth.AddMonths(-1);

	private void NextMonth() => _displayMonth = _displayMonth.AddMonths(1);

	private void SelectToday()
	{
		CurrentValue = DateTime.Today;
		_isOpen = false;
	}

	private void ClearDate() => CurrentValue = null;

	private static void HandleFocusOut(FocusEventArgs e)
	{
		// Focus out is handled by the backdrop click
	}

	// The post carries the value in the hidden input, not this input's formatted text, so a name
	// the consumer set goes there alone.
	private IReadOnlyDictionary<string, object>? DisplayAttributes =>
		MokaAttributes.WithoutDescribedBy(MokaAttributes.Without(AdditionalAttributes, "name"));

	/// <inheritdoc />
	protected override string? PostedValue => CurrentValue?.ToString("s", CultureInfo.InvariantCulture);

	/// <inheritdoc />
	protected override bool TryParseValueFromString(string? value, out DateTime? result,
		out string validationErrorMessage)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			result = null;
			validationErrorMessage = "";
			return true;
		}

		if (DateTime.TryParseExact(value, Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
		{
			result = date;
			validationErrorMessage = "";
			return true;
		}

		result = null;
		validationErrorMessage = $"'{value}' is not a valid date.";
		return false;
	}

	private ElementReference _triggerRef;

	// Escape closes the popup and puts focus back on the field, since the control that had it may
	// have gone with the popup. While open, keys stop at the picker (see the markup), so a MokaDialog
	// around it does not close on the same Escape.
	private async Task HandlePickerKeyDown(KeyboardEventArgs e)
	{
		if (e.Key != "Escape" || !_isOpen)
		{
			return;
		}

		CloseCalendar();
		await FocusTriggerAsync();
	}

	// Down, Alt+Down and Space open the popup from the field, as on a native date input. Enter is
	// left alone: in a text input it submits the surrounding form.
	private void HandleTriggerKeyDown(KeyboardEventArgs e)
	{
		if (!_isOpen && !Disabled && e.Key is "ArrowDown" or " ")
		{
			ToggleCalendar();
		}
	}

	private async Task FocusTriggerAsync()
	{
		try
		{
			await _triggerRef.FocusAsync();
		}
		catch (Exception ex) when (MokaJsInterop.IsCircuitGone(ex))
		{
		}
		catch (InvalidOperationException)
		{
			// Not interactive, or the element is gone.
		}
	}
	private string? DescribedBy => MokaAttributes.DescribedBy(AdditionalAttributes,
		MokaFieldWrapper.HelperIdIfShown(InputId, HelperText, ResolvedErrorText));
}
