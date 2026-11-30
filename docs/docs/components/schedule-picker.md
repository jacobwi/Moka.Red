---
title: Schedule Picker
description: Weekly time-slot grid for selecting recurring availability windows.
order: 79
---

# Schedule Picker

`MokaSchedulePicker` renders an interactive weekly grid where users click or drag to select time slots. Use it for meeting schedulers, availability planners, or recurring task configuration.

## Parameters

| Name | Type | Default | Description |
|------|------|---------|-------------|
| `SelectedSlots` | `IList<MokaTimeSlot>` | `[]` | Currently selected time slots (two-way bindable). The picker never edits the list you pass |
| `SelectedSlotsChanged` | `EventCallback<IList<MokaTimeSlot>>` | -- | Receives a new list when the selection changes. Passing `SelectedSlots` and listening makes you the owner: a selection you don't take goes back ([Binding](forms.md#binding)) |
| `StartHour` | `int` | `8` | First visible hour (0-23) |
| `EndHour` | `int` | `18` | The hour the last row ends at (1-24) |
| `SlotDuration` | `int` | `60` | Slot duration in minutes (30 or 60) |
| `Days` | `IReadOnlyList<DayOfWeek>?` | Mon-Fri | Days to display |
| `ReadOnly` | `bool` | `false` | Disables interaction |
| `Dense` | `bool` | `false` | Short rows, so a whole day fits. See [A whole day in a dialog](#a-whole-day-in-a-dialog) |
| `MaxHeight` | `string?` | -- | The tallest the grid gets, as a CSS length. Past it the slots scroll under the day names. A value that isn't a length is ignored |
| `Color` | `MokaColor` | `Primary` | Selected slot color theme |
| `Class` | `string?` | -- | Additional CSS classes |
| `Style` | `string?` | -- | Additional inline styles |

### MokaTimeSlot

| Property | Type | Description |
|----------|------|-------------|
| `Day` | `DayOfWeek` | Day of the week |
| `StartHour` | `int` | Hour the slot starts (0-23) |
| `StartMinute` | `int` | Minute the slot starts (0 or 30) |
| `DurationMinutes` | `int` | Length of the slot in minutes |

## Basic Weekday 9-5

```blazor-preview
<MokaSchedulePicker />
```

## Full Week

```blazor-preview
<MokaSchedulePicker Days="@_fullWeek" StartHour="8" EndHour="20" />

@code {
    private IReadOnlyList<DayOfWeek> _fullWeek = new[]
    {
        DayOfWeek.Sunday, DayOfWeek.Monday, DayOfWeek.Tuesday,
        DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday
    };
}
```

## 30-Minute Slots

```blazor-preview
<MokaSchedulePicker SlotDuration="30" StartHour="9" EndHour="12" Color="MokaColor.Success" />
```

## A whole day in a dialog

Every hour of a day is 24 rows, about 700 px at the default height. `Dense` makes each row as tall as an extra-small
control, with the time on one tight line, and `MaxHeight` caps the grid: past it the slots scroll and the day names
stay at the top. A drag goes on while the grid scrolls under the pointer, so a stretch longer than the view can still
be swept.

```blazor-preview
<MokaSchedulePicker Dense="true" MaxHeight="18rem" StartHour="0" EndHour="24" Days="@_week" />

@code {
    private IReadOnlyList<DayOfWeek> _week =
    [
        DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday,
        DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
    ];
}
```

`MaxHeight` takes any CSS length, `calc()`, `min()`, `max()`, `clamp()` or `var()` included, such as
`min(50vh, 24rem)` to keep a dialog's footer on screen. A bare number counts as pixels. Neither option changes the
grid when it's left out.
