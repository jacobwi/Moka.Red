# Changelog

All notable changes to Moka.Red will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.14.4] - 2026-12-11

### Fixed
- `MokaTable` on a phone and in the List look: a secondary cell with nothing in it (a null or empty value, or a
  `CellTemplate` that draws nothing) takes no dot, so a missing value no longer leaves "Running ·" or a line that
  starts with a dot. The List look also puts a dot between two secondary cells with a trailing cell between them in
  the markup, as the phone list did.

### Security
- ASP.NET Core packages moved from 10.0.15 to 10.0.16: `Microsoft.AspNetCore.Components.Web` 10.0.15 brings in
  `Microsoft.Extensions.Validation` 10.0.15, which has a high severity advisory (GHSA-rqwp-67g9-2w53). The library,
  the templates and the docs preview host reference 10.0.16.

## [0.14.3] - 2026-12-02

### Fixed
- `MokaJobList`: a job name written right to left, such as an Arabic file name, sits beside its status dot on a
  left-to-right page, and a left-to-right name does the same on a right-to-left page. The name grew to fill the row and
  `dir="auto"` aligned its text to its own start, so a short name sat against the actions with an empty gap before it.
  The name is now as wide as its text, whatever follows it takes the free room, and a long name still ends in its
  ellipsis and gives way before the `EndContent` slot does.

## [0.14.2] - 2026-12-02

### Added
- `MokaJob.Timestamp` (`DateTimeOffset?`): when a job started, or whatever moment tells it apart from another job
  with the same name. It ends the job's second line after the separator, "To Archive, 48 MB, Done, 3 minutes ago", and
  follows a failed job's reason in the line's quieter color. It's a `MokaRelativeTime`, so it keeps itself current
  with the date and time in a tooltip, and a row whose job didn't change still skips its render.
  `MokaJobListText.TimestampWords` writes the words in another language.
- `MokaListItem.Timestamp` (`DateTimeOffset?`) and `TimestampWords`: the same time at the end of a row's second line,
  after `SecondaryText` and a dot. On one line the description gives way to its ellipsis and the time stays whole; when
  descriptions wrap, the time follows the last word. A `Help` description and its dot hide with descriptions turned
  off, and the time stays.

### Fixed
- `MokaText` with `Truncate` and `Lines`: a word longer than the box, such as a machine name, breaks inside it, so the
  last line ends in its ellipsis. It ran past the box's edge and was cut off there with no ellipsis.

## [0.14.1] - 2026-12-01

### Fixed
- `CheckContrast()` no longer fails `MokaTheme.Dark` and `Light` on their own button and key cap edges
  (`--moka-color-outline-strong`): the 3:1 for control edges is the new design's, and the original design's strong edge
  is its field border, so the report holds it where it holds field borders, as informational unless a seed asks for
  more. `Dark` and `Light` now pass their own report; nothing renders differently.

## [0.14.0] - 2026-12-01

### Changed
- Every preset now meets WCAG 2.2 AA for text (4.5:1) on the surfaces it sits on, and on the new design for the edges
  and states of controls (3:1). This changes how some defaults look:
  - `MokaTheme.Dark`: text on the accent and the error color is the page's dark ink (`#060608`, 5.8:1) instead of
    white (3.49:1); captions and timestamps (`--moka-color-on-surface-tertiary`) are `#82828c` (was `#6a6a74`, 3.2:1).
  - `MokaTheme.Light`: the accent is `#bc2828` (was `#d32f2f`) and success `#2a732e`, warning `#9d4f00`, info
    `#0269a2` (warning and info were 2.7 and 3.9:1 as text and under white), so each reads on white and on its own soft
    tint; links and accent text (`--moka-color-primary-light`) are `#ba2727` (was `#ff6659`, 2.9:1); captions are
    `#6c6c6c`; placeholders read in the caption color (were on-surface at 40%, 2.5:1).
  - The new design's presets: the edges of fields, buttons and key caps (`--moka-color-outline-strong`), their hover
    edge and the marks of what is off (an unchecked box, an off switch: `--moka-color-on-surface-quaternary`) reach 3:1,
    and every field rests on the strong edge (was 1.1 to 1.3:1); Gate and Crisp's captions are lighter. Dark's
    placeholders read in the caption color too. Near black's
    control edges are greys at 3:1 rather than the accent at a low alpha; its dividers keep the accent's tint.
  - High contrast raises those edges and marks further (3.6:1 at rest, 4.5:1 on hover).
  - An app that wants a value back pins the token with `WithToken`, for example
    `MokaTheme.Dark.WithToken("--moka-color-on-primary", "#ffffff")`.
- `WithAccent` on the original design picks white or the dark ink, whichever reads better on the accent, and on the
  light scheme darkens the link shade until it reads (it mixed toward white).
- `--moka-focus-ring` reads `--moka-focus-color`, which is the accent, or the text color where an accent doesn't reach
  3:1 on the surface and the page (a near-black accent on the original dark design drew the ring at 1.01:1).
- `CheckContrast()` checks more pairs: text on a hovered row, code comments and punctuation as text, and on the new
  design a field's edge against its fill, the marks of what is off and the focus ring at 3:1. A theme built by hand
  that passed before can fail these.
- Seeds (`FromSeed`, `WithSeed`) solve their text against a hovered row too and their marks of what is off to 3:1.

### Fixed
- Shadow tokens never hold `none` any more: no shadow is `0 0 transparent`. `none` is a whole `box-shadow` value, so a
  rule listing a token beside a ring of its own drew nothing: the color picker's handle and range thumbs lost their
  ring on every dark new-design preset, and under `WithElevation(Line)` or Flat popups focus and error rings listed
  beside the popup shadow disappeared.
- The docked flyout and, on the new design, the cascader panel animate again: a transition token in
  `animation-duration` is invalid and computed to 0s.
- On the original design `WithAccent` puts the page's dark ink on an accent white falls under 3:1 on (a yellow gave
  white at 1.32:1); white stays on every accent it reads on.
- `WithSurfaces` then `WithDark` keeps the accent the theme showed, rather than the new surfaces' own.
- Near black's borders (`Matrix`, `Ember` and their light partners) follow the accent, as the original design's do;
  with their own red they are unchanged.
- High contrast raises the hover border and the marks of what is off (an unchecked box's edge, an off switch) to 3:1;
  the hover border was fainter than the resting one.
- A grey accent no longer turns the Standard chart series into four greys: an accent that reads like the secondary
  grey or the text color takes the reference hues.
- Values printed inside chart marks (bar values, stacked segment labels, waterfall steps) and donut shares read in black
  or white by the mark's own color, worked out with CSS relative color, with today's ink where the browser can't. White
  on the Reference palette's orange and teal was 3.1:1, on the original light design's grey 3.5:1, and donut shares were
  in the accent's text color on every segment (1.67:1 on the original dark design's green).
- A pressed Soft button's label reads in the color for text on the accent's tint (4.29:1 on RedLight before).
- `MokaHeatmap`'s Auto label ink, `MokaAvatar` initials on an own color and `MokaColorSwatch`'s check and dot pick black
  or white by the color's WCAG luminance, as chart marks do; reading lab's lightness picked the worse ink near the tie
  on saturated blues (white at 4.49:1 on `rgb(0 110 255)`, where black gives 4.67).
- A `MokaTheme.Dark` or `Light` provider inside a new-design one no longer takes the outer provider's popup, tooltip
  and control height looks.
- The new design's page-wide keyboard outline reads `--moka-focus-color`.
- A token value refused as unsafe is written as its default for the theme's color scheme, so a dark theme no longer
  gets the light default for it. `ToTokenMap()` lists it with that default.
- `MokaCurrencyInput`, `MokaPhoneInput`, `MokaDatePicker`, `MokaTimePicker` and `MokaColorPicker` draw the error border
  their rules always meant to (the rules started with `::deep`, which never matched there).
- New design: `MokaSegmentedControl` dims disabled segments and draws `Size="Lg"` large; the pagination's page size
  select shows keyboard focus; disabled `MokaMenu` items get no hover; the table's search and filter boxes and the file
  upload zone turn the border to the accent on focus; a docked drop target, an open emoji picker, soft button and chip
  presses and the theme toggle switch's hover show their states.
- Text drawn in the color for marks that are off now uses the tertiary text color: table row numbers, diff line
  numbers, the code editor's gutter, punctuation and problem codes, the slash menu's category tag.
- `MokaStepper` on the original light design: pending step numbers read at 9.8:1 (were white on light grey, 1.74:1).
- `MokaOrganizationChart` draws the bar between siblings (it was 0 px wide).
- 61 focus rules that showed focus only through a box shadow draw a transparent outline, so Windows High Contrast
  shows focus there too.

## [0.13.5] - 2026-11-30

### Added
- `MokaSchemaForm.Layout` (`MokaSchemaFormLayout`): `Settings`, the default, is today's settings section; `Fields` draws
  only the fields, for a host form such as a dialog that sends an action's input once. It has no header, group title,
  Save footer, Unsaved tag, Put back or prompt before leaving, and shows a refusal above the fields.
- `MokaSchemaForm.SubmitAsync()`: checks every field, raises `OnSave` and reads back `Problems` and `Refusal`, as Save
  does, and returns whether the values went through, so a dialog's submit can call it and close.
- `MokaSchemaFormText.Fields`: the fields layout's words, which speak of fields rather than settings.
- `MokaSettingsGroup.Title` is optional: a group without one draws no heading.

## [0.13.4] - 2026-11-30

### Added
- `MokaRadioGroup.KeepEmptyColumns` (on by default, as before): off, two or three cards share the whole row, as a
  `MokaGrid` with `MinColumn` does, rather than keeping the width a full row of cards would give them.
- `MokaStat.TintValue` (`bool?`): true lets `Color` tint the value of a stat that isn't a tile, for a figure in the
  accent; false keeps a tile's value in the text color. Null keeps today's behavior: a tile's value takes `Color`, a
  plain stat's doesn't.

### Fixed
- `MokaDockLayout`: a splitter moved with the arrow keys reported its size only on key up, so a move that sent no key
  up (focus leaving first, or key presses sent by a script) never raised `SizeChanged` or `StateChanged`, and quick
  presses lost steps to the redraw between them. A run of presses now reports once, with the last size, after 300 ms
  of quiet or as soon as focus leaves the splitter.

## [0.13.3] - 2026-11-30

### Fixed
- A `moka-settings-help` or `moka-settings-said` line placed among a `MokaSettingsGroup`'s fields takes the whole row.
  In a group of two or more columns it took one cell beside a field, and the next field dropped a row.

## [0.13.2] - 2026-11-30

### Added
- `MokaTextKind` (`Fact`, `Help`): whether a line under a name says what a thing is for, so a theme with descriptions
  turned off (`MokaTheme.WithDescriptions(false)`) hides it, or what is so, such as a state, a rule or a warning. `Help`
  carries the `moka-about` class. Lines that can say either take one, `Fact` by default, so nothing changes until an
  app says a line is help:
  - `HelperKind` on every field in `Moka.Red.Forms` with helper text. An error always shows.
  - `MokaRadioItem.HintKind`, `MokaListItem.SecondaryKind`, `MokaCard.SubtitleKind`, `MokaGlassCard.SubtitleKind`,
    `MokaBentoItem.DescriptionKind`, `MokaStat.HelpTextKind`, `MokaCommand.DescriptionKind`,
    `MokaAppearanceRow.HintKind`, and `MokaAppearancePanel.HintKind` for the lines under its palette cards and System
    color mode.
  - `MokaSchemaForm.DescriptionKind`, `Help` by default, since JSON Schema's `description` says what a setting is for
    and the form's lead, from the schema's own `description`, already hid. A setting with
    `"x-always-show-description": true` keeps its description showing (`MokaFormSchema.AlwaysShowDescriptionKeyword`,
    `MokaSchemaField.AlwaysShowDescription`).

### Changed
- `MokaSchemaForm` hides its settings' descriptions under a theme with descriptions turned off. Set
  `DescriptionKind="MokaTextKind.Fact"` to keep them all, or mark one setting with `x-always-show-description`.

## [0.13.1] - 2026-11-30

### Added
- `MokaStylesheets` (`Base`, `Fonts`, `StaticFonts`, `Flags`, `Boot`): the paths of the stylesheets Moka.Red ships, for
  a page that renders without `MokaThemeProvider` (a print layout, an HTML page rendered for a PDF) and links them
  itself, as in `<link rel="stylesheet" href="@Assets[MokaStylesheets.StaticFonts]" />`. They are properties, so a
  path that moves in a later version reaches code compiled against this one. The provider links the same values.

## [0.13.0] - 2026-11-30

### Changed (breaking)
- The static font files, Inter, Space Grotesk and JetBrains Mono as a file per weight with `moka-fonts-static.css`, move
  from `Moka.Red.Core` to a new package, `Moka.Red.StaticFonts`. Every app published those 30 files (about 600 KB)
  whether it used them or not, since a package's static web assets all go out with the app. An app that sets
  `FontFiles="MokaFontFiles.Static"` on `MokaThemeProvider` adds the package:
  `dotnet add package Moka.Red.StaticFonts`. The provider now links
  `_content/Moka.Red.StaticFonts/moka-fonts-static.css`; without the package that link finds nothing and the text
  falls back to the system fonts. Apps on the default variable fonts change nothing and publish 600 KB less. A page
  that links the stylesheet itself, outside the provider (a print layout, an HTML page rendered for a PDF), changes
  `_content/Moka.Red.Core/moka-fonts-static.css` to `_content/Moka.Red.StaticFonts/moka-fonts-static.css`, or from
  0.13.1 to `@Assets[MokaStylesheets.StaticFonts]`.

### Fixed
- Since 0.10.2 `Moka.Red.Core`'s stylesheets (`moka.css`, `moka-fonts.css`, `moka-flags.css`, `moka-boot.css`) were
  also packed as NuGet content files, so every project referencing the package took them as `wwwroot` files of its
  own: a Razor class library published a second copy under its own `_content/` folder, and an app served one from its
  root. Only the static web asset copies ship now. CI checks that no package carries content files.

## [0.12.16] - 2026-11-30

### Fixed
- Chart event markers, the buttons under a plot that name a deploy or an incident, were 17 px targets. They reach
  `--moka-target-min` (24 px) through `.moka-hit-target` without moving.

## [0.12.15] - 2026-11-30

### Added
- `MokaSortableHandle`: the grip a sortable item is dragged by, placed where an `ItemTemplate` wants it, such as in a
  card's header. With `DragHandle` on it starts a drag like the list's own grip, and an item whose template places one
  gets no grip from the list. 14 px with a 24 px hit area; `Icon` changes its glyph. The list draws its own grip with
  the same component.
- `MokaSortable.ItemLook` (`MokaSortableItemLook`: `Framed`, `Plain`): `Plain` draws no border, padding or
  background round an item, so a template that is a card isn't framed twice, and the template fills the item's width.
  `Framed`, the default, is today's row.

## [0.12.14] - 2026-11-30

### Added
- `PanePlacement` (`MokaPanePlacement`: `Stretch`, `Start`, `Sticky`) on `MokaBottomSheet` and `MokaDrawer`: how a
  side pane sits in its row. `Stretch`, the default, is as tall as the row as before; `Start` is as tall as its
  content; `Sticky` stays in view while the page scrolls, below a fixed app bar and above an action bar, never taller
  than the window, with its content scrolling inside. On the drawer it applies to left and right panes.
- `MokaTagInput.AddOnBlur`: text typed but not added becomes a tag when the input loses focus, as Enter would add it.
  Off by default, where the text stays in the box.
- `MokaHeatmap.MinGridValue` and `MinValue`: where a grid's or a calendar's ramp starts, so values in a narrow band
  spread over every step instead of crowding the deepest. Temperatures of 28, 33, 37 and 45 on a scale to 50 take steps
  1, 2, 3 and 4 from a floor of 25, against 3, 4, 4 and 5 from zero. On a grid every known value then takes a step, the
  lightest at or below the floor; a calendar keeps a day with nothing empty. The key, the tooltip's key, the table view
  and the cell labels follow the same steps. Without them the ramp starts at zero, as before.
- `MokaSparkline.Width` and `FullWidth`: a width as `Height` takes one (any CSS length or length expression), or the
  container's whole width, so a sparkline fills a grid cell or a card. `Width` wins over `FullWidth`. Without them
  `Size` sets the width, as before.
- `MokaTable.PhoneListBy` (`MokaTablePhoneListBy`): `Container` turns the table into its phone list below 720 px of
  its own width, through a container query on its root, so a table in a narrow panel, a side sheet or a dashboard
  column of a wide window is a list too; the `List` look switches its spacing the same way. The table then fills the
  width it is given. `Window`, the default, is unchanged.
- `MokaSortable` moves from the keyboard: Space picks the focused item up, the arrow keys and Home and End move where
  it would land (Left and Right in a `Horizontal` row, swapped right to left), Space or Enter drops it, Escape or Tab
  puts it back. A bar marks the spot and a status region speaks each step; only the drop reaches .NET, which raises
  `OnReorder` once and gives focus back to the moved item. `Text` (`MokaSortableText`) holds the words and
  `ItemLabel` names items. `Disabled` now stops dragging and keyboard moves.
- `MokaLogEntry.Key`: identifies an entry, such as its sequence number or a log store's id. The log viewer keys each row
  by it, else by the entry's timestamp, level, source and message, and lines that match go unkeyed.
- `MokaListItem.WrapSecondaryText` and `MokaList.WrapSecondaryText`: a row's second line wraps rather than ending in an
  ellipsis, a word longer than the row breaking inside it. Set on the list for every row; a row's own setting wins.
- `MokaIcons.Status.WifiZero`, `WifiLow`, `WifiHigh`, `SignalZero`, `SignalLow`, `SignalMedium`, `SignalHigh` and
  `SignalFull`, Lucide's signal-strength scales: each step draws the one before it and one more mark.

### Changed
- `MokaLink` writes a font size only when `Size` or `SizeValue` is passed, so a link takes the size of the text around
  it, a heading's, a caption's or a table cell's, as inline links do elsewhere. It wrote the base size before.
  `Size="MokaSize.Md"` written out still gives the base size.
- `MokaTimePicker.Format24` (`bool`, 24 hours by default) is now `Hour12` (`bool?`): null follows the current
  culture's short time pattern, as the charts' and the log viewer's `Hour12` do, true is a 12-hour clock with AM and
  PM, false is 24 hours. A page that passed `Format24="false"` passes `Hour12="true"`; one that relied on the default
  in a 12-hour culture such as en-US now shows a 12-hour clock, so pass `Hour12="false"` to keep 24 hours.

### Fixed
- Charts: a click or a tap acted only on a point that a pointer move had lit first, so the first tap on a phone, or a
  click with no move before it, did nothing. The chart script now finds the point a click landed on itself, as the
  pointer does; on a line it fetches the points once first.
- Charts: the keyboard grid could hold the focus with nothing lit, so Enter and Space did nothing, after a click focused
  the grid and the pointer left, and for any focus in the first 400 ms after the page loaded. Tabbing in now lights the
  point the keys or a click last lit, else the first, as the WAI-ARIA grid pattern asks. With nothing lit, the first
  Enter or Space lights a point and the next acts on it.
- `MokaSortable` items couldn't be reordered without a pointer (WCAG 2.1.1, 2.5.7). Items are now list items and
  tab stops, described by how to move them; a disabled item isn't. A failing `OnReorder` handler reaches the error
  boundary instead of being lost in the browser.
- `MokaSortable`'s drag handle (14 px) and `MokaRowMenuColumn`'s button (20 px) reach `--moka-target-min` without
  moving.
- A table's facet panel stayed beside the rows however narrow the table got: its stacking rule named the query
  container itself, which a container query can't style. It now stacks over the rows below 40rem.
- `MokaLogViewer`: a new line rewrote every row in view, each now showing its neighbour's entry. Rows are keyed now, so
  a line adds one row and moves the rest: 123 DOM mutations became 12 for a provider's newest-first log, and 135 became
  13 for a virtualized log following new lines. A burst bigger than the rows in view replaces them.
- `MokaLogViewer`: the row detail toggle and the search button under `OnSubmit` take a 24 px hit area, with no change
  to the rows.
- `.moka-icon-slot`: a box bigger than the icon, such as a `MokaAvatar` in a list row's `IconContent`, spilled over the
  row's text. It widens the slot now; text, pictures and the `span` or `i` an emoji or icon font comes in keep the
  icon's box, so rows of icons, emoji and pictures don't move.
- `MokaDataList` with `Orientation="Row"`: a value with a long unbroken run, such as a path or a key, broke a few
  characters at a time beside its term. It moves under the term when the run doesn't fit beside it, and still breaks
  under it when the run is longer than the row.
- `MokaIcons.Status.Wifi` takes Lucide's exact arc values, so it lines up with `WifiHigh` and `WifiLow`.
- Toasts at the bottom positions rise above a `MokaActionBar` while it shows, so they no longer cover its buttons.
- The time picker's and password field's toggles reach `--moka-target-min` (24 px) without moving.
- A closed `MokaContextMenu` no longer renders again for new parameters, such as a trigger with no host passing its
  items on every render; the render that closes it still runs.

## [0.12.13] - 2026-11-30

### Added
- `MokaWizard.FinishColor`, `FinishIcon` and `FinishContent`: the finish button's color (`Error` for a flow that ends
  in something that can't be undone) and an icon before its text, or the app's own control in its place, drawn from a
  `MokaWizardFinishContext` that finishes the wizard, says whether the last step is valid, and gives the text and the
  size the wizard's buttons use there.
- `MokaContextMenuItem.Hint`: a muted second line under an item's text, such as why a disabled item can't be picked
  now. It stays readable while the item is disabled, the label, icon and shortcut dimming instead, and screen readers
  hear it as the item's description.
- `MokaTable.RowSelectable`, `UnselectableReason` and `UnselectableBox` (`MokaUnselectableBox`): rows the app won't
  let the person pick. Such a row keeps whatever `SelectedItems` says; the person can neither tick nor untick it, and
  select-all, the header box, Shift runs, Space and a click under `SelectOnRowClick` pass it by. Its box is dimmed and
  stays a tab stop (`Disabled`, the default), with the reason in its tooltip and description, or isn't drawn
  (`Hidden`). The header box is disabled while no row on screen can be picked. Under `SelectAllMatching` rows never
  loaded can't be asked, so the selection still covers them; leave them out where the request is answered.
- `MokaSchedulePicker.Dense` and `MaxHeight`: short rows sized from the control height tokens, and a height limit
  (any CSS length) past which the slots scroll under day names that stay at the top. A drag keeps working while the
  grid scrolls. Without them the grid is unchanged.
- `MokaDialog` form mode: `OnSubmit` makes the body and the footer one form, so a `MokaButton Type="submit"` in
  `Actions` and Enter in a field both submit it. `Model` or `EditContext`, with `OnValidSubmit` and
  `OnInvalidSubmit`, make it an `EditForm` whose context cascades to the body, so `DataAnnotationsValidator` and
  `MokaValidationSummary` work inside the dialog. The form draws no box, so the layout and every look stay the same,
  and a submit while `Busy` is ignored. `MokaDialogOptions.Form` does the same for service dialogs: the confirm button
  becomes the submit button, and a component's `MokaDialogActions` buttons share its form. Without these the dialog
  has no form, as before.

### Fixed
- `MokaTagInput`: Enter that adds a tag also submitted a form around the input. It's cancelled now while the box holds
  text, so Enter in an empty box still submits. `preventKeys` in `moka-keys.js` gained the rule behind it,
  `unlessEmpty`.
- On the new design the table's checkbox style reached only the header's box: row boxes are written in code, carry no
  scope attribute, and drew as the browser's own 13 px box. The rules now reach them.
- Targets under 24 px for a finger now reach `--moka-target-min` without moving anything: the table's row box in the
  phone list and the `List` look (a label at least 24 px across; desktop rows don't change), a tag input's remove
  button (`.moka-hit-target`), a settings group's heading link (the padding grows it and a negative margin gives the
  room back), and on the new design the file browser's crumbs and column headings (the crumb row and the head already
  had the room; the head grows by under a pixel).

## [0.12.12] - 2026-11-30

### Added
- `MokaJobState.Paused`: a job stopped part of the way through, to go on later. `MokaJobList` gives it its own word
  (`MokaJobListText.Paused`), a status dot in the warning color, its progress bar held where it stopped (when it has a
  percent), and Cancel and Remove. `MokaJobCounts.Paused` counts them (an init property, so the record's constructor
  doesn't change), and the summary says "1 paused".
- `MokaList.EndFit` (`MokaListEndFit`): how a narrow row shares its width between the text and `EndContent`. `Keep`, the
  default, keeps the end content whole and cuts the text as before; `Wrap` puts the text first, the end content
  wrapping down to its longest word before the text is cut; `Share` cuts both in proportion to their widths.
- `MokaPageHeader.TitleSize` (`MokaTitleSize?`): this header's title size, `Display` or `Compact` (a dialog title's
  size), for a header used as a status line inside a page. Null keeps the theme's. Works on both designs.
- `MokaHeatmap.CellLabel`, `CellTemplate` and `LabelInk`: text or a template inside each grid cell, such as a drive's
  name and temperature in a map of drive bays, in black or white ink by the cell's color (`Auto`, the default), the
  theme's text on a halo (`Halo`), or fixed `Light` or `Dark` ink. Labelled cells are 2.5rem to 4rem unless `CellSize`
  or `Fill` sizes them, a labelled grid scrolls rather than turning on its side, and the table view lists the labels.
  `MokaHeatmapCellContext` carries the cell's row, column, value, written value and label. Without labels the markup is
  unchanged. `MokaChartText.Label` names the table's new column.
- `IMokaMediaQueryService` and `MokaMediaQuery` (`Moka.Red.Core.Media`): whether a CSS media query matches the browser,
  and when that flips. The browser keeps one listener per query however many components watch it, and .NET hears only
  flips. The answer is null until the browser has said, so while prerendering and on a static page. `MokaMediaQueries`
  writes common queries (`MinWidth`, `MaxWidth`, reduced motion, dark scheme, coarse pointer, hover). `AddMokaRedCore()`,
  `AddMokaRed()` and `AddMokaFeedback()` register the service through `AddMokaMediaQueries()`, and an app's own
  registration wins.
- `MokaBottomSheet.PaneFrom` and `PaneWidth`, and `MokaDrawer.PaneFrom`: from that window width up the sheet or drawer
  is a side pane where its markup sits, with its header or title and content, and no backdrop, focus trap or scroll
  lock. `Open` still decides whether it shows. Below that width it's the modal sheet or drawer, and without `PaneFrom`
  nothing changes. A window that crosses the width while it's open moves the trap and the lock with it.

## [0.12.11] - 2026-11-30

### Fixed
- Controls under the 24 px target size (WCAG 2.2 2.5.8) now take clicks in at least 24 by 24 px through
  `moka-hit-target`, drawn as before: `MokaCopyButton` (22 px tall, 22 px square when quiet), the `MokaPageHeader`
  eyebrow back link (18 px tall), and the clear buttons of the text field, search input, select, autocomplete, tag
  input, cascader, emoji picker, date, date range and time pickers, signature pad, selection bar and table (16 to 18 px).
  A clear button sits against its field's input, which is a target too, so the spacing exception couldn't excuse it.
  The select's and cascader's chevrons no longer take clicks, which go to the field under them as before, so the clear
  button's area beside them stays whole.
- `MokaColorSwatch` swatches under 20 px (the standard look at Xs, the Terminal look at Sm and Xs) stood 20 px apart,
  closer than the spacing exception allows a target under 24 px. Their gap now widens so they stand at least
  `--moka-target-min` apart. Larger swatches keep their gap; the Strip look stays one joined bar.

## [0.12.10] - 2026-11-30

### Added
- `MokaFileBrowser.TimeZone`, `DateFormat` and `DateTimeFormat`: the zone the browser writes dates in (the Modified
  column, cards, the preview and the terminal look) and whose days decide the date groups, and the formats of the
  list's and the preview's dates. Null keeps today's zone, a registered `TimeProvider`'s, else the process's.
- `MokaTextFold.StartsAWord` and `FoldedStartsAWord`: whether a typed word starts a word of a text, folded.

### Changed
- `MokaSettingsLayout`'s search matches the start of words: every word typed has to start a word of an entry's label,
  keywords or section, with case, accents and apostrophes folded. A word inside another no longer matches, so "ups"
  stops finding "popups" and "port" stops finding "support".

### Fixed
- In `MokaTable`'s phone list, and the `List` look, every cell on the second line gave way alike when the line ran out
  of room, so a `MokaStatusColumn` beside a long tag could shrink to its dot and an ellipsis. A status, a yes or no
  (`MokaYesNoColumn`) and a figure (number, money, bytes and progress columns) now keep their width there, and the
  text beside them is cut first. Text cells are cut as before.

## [0.12.9] - 2026-11-29

### Added
- `--moka-target-min` (24px, WCAG 2.2 2.5.8): the smallest width and height of something to click or tap. It doesn't
  follow density.
- The `moka-hit-target` class in moka.css gives a small control a hit area of `--moka-target-min`, centred on it,
  without changing its box or how it looks. For a control that stands apart from other targets.

### Fixed
- A context menu opened by the right edge of a page with a scrollbar ended under the scrollbar: it was clamped to the
  window's inner width, which counts the scrollbar. Context menus, the radial menu, the tab strip's menu, the onboarding
  card, dragged windows and the table's and bento grid's page-relative measures now use the window inside its
  scrollbars (`document.documentElement.clientWidth` and `clientHeight`).
- Opening a dialog, drawer, bottom sheet, cheatsheet or lightbox hid the page's scrollbar, so every layout widened by
  the scrollbar's width and moved sideways. The shared scroll lock now keeps that room with `scrollbar-gutter: stable`
  on the root while it holds, and only where a scrollbar takes room, so a page without one, overlay scrollbars and a
  page that sets its own gutter are left alone. Fixed elements stay put too.
- The close and dismiss buttons of the drawer, alert, callout, notice, cheatsheet, toast, banner, notification center
  and log viewer were 16 to 20 px targets. Each now takes clicks in at least 24 by 24 px through `moka-hit-target`,
  drawn as before. Chip, attribute, tag input and tab close buttons sit inside another target or tag and keep their size.

## [0.12.8] - 2026-11-29

### Added
- `MokaPagination.FullWidth`: the pager fills its box and leaves out page buttons to fit it, as 0.12.7 did for every
  pager. `MokaTable`'s numbered pager is full width.

### Fixed
- 0.12.7 made every `MokaPagination` fill its box, so one in a flex row, such as a compact pager in a `MokaToolbar`,
  took the whole row and pushed the controls beside it onto lines of their own. A pager is as wide as its controls
  again unless it's `FullWidth`, since reading its own width needs a size container, which can't take its width from
  its content. A pager that isn't full width wraps its buttons onto another line when its box is narrower than they
  are, rather than running past it.

### Changed
- A standalone numbered `MokaPagination` no longer leaves out page buttons on its own, as it did in 0.12.7; set
  `FullWidth` for that.

## [0.12.7] - 2026-11-29

### Fixed
- The numbered pager (`MokaPagination`, and `MokaTable`'s default pager) kept every button on one row, about 424 px on
  the new design, so in a narrow card or on a phone Next and Last ran past the edge. It now fits its own width: it's a
  CSS container that fills its box, and as it narrows it leaves out First and Last, then the pages more than one away
  from the current page, then the first and last page numbers and the ellipses, then the current page's neighbours.
  Previous, the current page and Next always stay, and the buttons wrap rather than overflow if even that doesn't fit.
  The pager now fills the width of its box in a flex row as well, as a container must.
- A `MokaChip` with long text grew past its box, so its ellipsis never applied. The chip now shrinks to its box, the
  text ends in an ellipsis with the whole text as its `title`, and a remove button stays in view.

## [0.12.6] - 2026-11-28

### Added
- `MokaRadioSection.Count` (`int?`): a number after the section's heading, as in "Dark pages 6", drawn muted in the mono
  font with tabular figures as `MokaSegment.Count` is. It sits inside the heading, so it is part of the section's name in
  a `Browse` group.

## [0.12.5] - 2026-11-28

Tagged but not published: the publish run stopped on a timing test that measured under a changing load. 0.12.6 carries
this fix.

### Fixed
- `MokaCommandPaletteService` has its parameterless constructor again. 0.12.3 replaced it with one taking an optional
  `IOptions<MokaFeedbackOptions>`, and an optional parameter only fills in at compile time, so a library or plugin built
  against 0.12.2 or earlier that creates the service with `new MokaCommandPaletteService()` failed at run time with a
  `MissingMethodException`. Both constructors are there now; dependency injection still uses the one with the options.

## [0.12.4] - 2026-11-28

### Added
- `MokaRadioSection`: cards under a heading inside one `MokaRadioGroup` with `Cards`, such as light and dark themes in
  one picker. The cards keep the group's columns through a CSS subgrid and each section starts a new row. In a `Browse`
  group the sections stay one listbox with one tab stop, each a `role="group"` named by its heading; in a radio group the
  heading is drawn and the radios stay one radio group.
- `MokaRadioGroup.WrapHints` (true): false keeps each card's `Hint` on one line, ending in an ellipsis, with the whole
  hint as its `title`.

### Changed
- In a `Browse` group, Up and Down go to the nearest card in the row above or below as the cards sit on screen, so they
  cross sections and short rows; they moved a fixed number of cards.

### Fixed
- Escape in a `Browse` group takes the highlight back to the chosen card and reports it through `HighlightChanged`,
  ending a preview. With the highlight already there, Escape goes on, so a dialog around the cards still closes.
- `MokaInlineEdit` with `Trigger="Manual"`: when the element that opened the field is gone, such as a link in the field's
  own text, Enter or Escape gives focus to the first control in the text drawn again. Focus fell to the page.

## [0.12.3] - 2026-11-28

### Added
- `IMokaCommandPaletteService.AddSource`: a page adds an async source the palette asks for commands each time it opens,
  for commands built from what the page shows now. The palette lists the registered commands at once and the sources'
  after them as they arrive, with a loading row, keeps the highlight where it was, cancels the token when it closes
  first, and says when a source failed. The registration removes the source when disposed. `Sources` lists them; both
  have default interface bodies. `MokaCommandPaletteText.Loading` and `SourcesFailed` hold the new words.
- `MokaFeedbackOptions.RecentCommandLimit`: how many ids `IMokaCommandPaletteService.Recent` keeps, applied when a
  command runs and in `SetRecent`. Default 20; null keeps every id.
- `ShortcutKeys.ToAriaKeyShortcuts` writes a shortcut as an `aria-keyshortcuts` value from the string the app binds:
  `"Mod+B"` is `"Control+B Meta+B"`, `"Ctrl+Shift+P"` is `"Control+Shift+P"`, with the WAI-ARIA names for modifiers
  and for Space, Plus, Escape and the arrows.

### Changed
- The command palette's shortcut no longer opens it while another dialog is open, as no page hotkey fires then;
  pressed inside the open palette it closes it. `Open()` from code still opens it anywhere. The hotkey it registers with
  `IMokaHotkeyService` no longer sets `AllowInModal`.
- `IMokaCommandPaletteService.Recent` keeps the 20 most recent ids by default; it kept every id.

### Fixed
- The command palette's Recent group listed disabled commands. They're left out and show in their own groups.

## [0.12.2] - 2026-11-28

### Added
- `MokaRadioGroup.Browse`: with `Cards`, people can look through the cards before choosing. The cards become a
  WAI-ARIA listbox whose highlight moves with the arrow keys (across the columns), Home, End and the pointer without
  changing the value, and Enter, Space or a click chooses. `HighlightChanged` reports the highlighted card's value, for
  a live preview, and the chosen value again once the pointer and focus have left the cards; it's raised only when the
  card changes. On a static page and until the group renders interactively the cards stay native radios, so a form
  still posts a choice. Without `Browse` the markup is unchanged.
- `MokaCommandPalette.Matching` (`MokaCommandMatching`): `Contains`, the default, matches as before; `Fuzzy` finds the
  typed letters in order and ranks the results, preferring word starts, runs of letters and the title. `Filter` takes
  the app's own score (`Func<MokaCommand, string, int?>`, null for no match) and wins over `Matching`.
- `MokaCommandPalette.GroupOrder` lists the named groups first, in that order. `ShowRecent` and `RecentCount` (5) put
  the commands run last in a Recent group at the top while nothing is typed. `IMokaCommandPaletteService.Recent`,
  `SetRecent` and `RecentChanged` let an app store and restore that list; they have default interface bodies.
- `MokaCommand.Children`: a command that opens a level of commands of its own, such as a theme picker. The box clears,
  the parent's name shows before it and the search covers that level; Escape, or Backspace in an empty box, goes back.
- `MokaCommandPalette.Text` (`MokaCommandPaletteText`) holds the footer words, the Recent heading, the words announced
  when a level opens and the shortcut's description.
- With a `MokaHotkeyHost` in the layout, the command palette registers its `Shortcut` with `IMokaHotkeyService`, so it
  shares the one listener and shows in `MokaCheatsheet`; without a host it keeps its own listener.
  `IMokaHotkeyService.IsListening`, `ListeningChanged` and `AddListener` say whether a host is listening, with default
  interface bodies.
- `MokaKbd.Key` names a key as a shortcut names it. `"Mod"` reads Ctrl, and Cmd on a Mac, iPhone or iPad: the library's
  JavaScript initializer marks the page with `data-moka-platform="apple"` there (again after an enhanced page update),
  and the key cap switches by CSS. Every key cap the library draws for a shortcut uses it: the context menu, the menu
  bar, the command palette, the cheatsheet, the slash menu and tooltips.
- `MokaDropdownItem.Shortcut`: a shortcut hint drawn as key caps at the end of the row, as the context menu and the
  menu bar draw theirs.

### Changed
- Every `MokaRelativeTime` on a clock now shares one timer, set for whichever instance's text changes first, in place
  of one timer each. A page of a thousand runs one timer, and only the instances whose text changes redraw, each on its
  own renderer. The text, the markup and when it changes are the same as before.

### Fixed
- A shortcut named by a punctuation mark or symbol, such as `"?"`, never fired, since typing it takes Shift and the
  shortcut didn't name Shift. It's now matched by the character typed, with Shift counted only when the shortcut names
  it, so `"?"` and `"/"` work on any keyboard layout. Letters and digits match as before.
- The hotkey registry cancels the browser's own action for every repeat of a held shortcut, not only the first press;
  the hotkey still runs once per press.
- The command palette scrolls the highlighted command into view as the arrow keys move it, and goes back to the top
  when the search changes.
- Key caps for a shortcut written with `Mod` showed the word "Mod".
- `MokaInlineEdit` with `Trigger="Manual"`: Enter or Escape gives focus back to whatever had it when the field opened,
  such as the button that opened it. Focus used to fall to the page.

## [0.12.1] - 2026-11-28

### Added
- `MokaTextField.Suggestions` (`IReadOnlyList<string>?`): a text field that takes any text can suggest values while
  the person types, such as the model names a server knows. It's a WAI-ARIA editable combobox with list autocomplete:
  the list shows the suggestions that contain the text, whatever the case (all of them while the box is empty), up to
  `MaxSuggestions` (10). Down or Up open it and move the highlight, Alt+Down opens it in place, Enter or a click picks,
  and Escape or Tab closes it. The value is always what's in the box, and a pick goes through the typing path. It's
  drawn as `MokaAutoComplete` draws its suggestions, with `Look` and the hint words. Without `Suggestions` the field's
  markup is unchanged and it loads no scripts.
- Static font files for PDFs. `MokaThemeProvider.FontFiles` (`MokaFontFiles`): `Variable`, the default, links
  `moka-fonts.css` as before; `Static` links the new `moka-fonts-static.css`, Inter, Space Grotesk and JetBrains Mono as
  a file per weight from 300 to 700 (Fontsource 5.3.0, SIL OFL 1.1) under the same font names. Chromium can't embed a
  variable font in a PDF, so a printed or saved page held its text as Type 3 glyphs; with the static files the PDF
  embeds ordinary TrueType fonts that PDF tools, text extractors and applicant tracking systems read, and a test page
  printed in headless Edge went from 60 KB to 20 KB. The static set adds about 570 KB to `Moka.Red.Core`; the browser
  fetches only the files the page's text uses.

## [0.12.0] - 2026-11-28

### Changed
- **Breaking:** `MokaHotkey.AllowInInput` is replaced by `InFields` (`MokaHotkeyFields`), which says what a hotkey does
  while focus is in an editable field. `UnlessTyping`, the default, is what `AllowInInput = false` did: a shortcut that
  types a character is skipped there and the rest fire. `Always` is what `AllowInInput = true` did. Replace
  `AllowInInput = true` with `InFields = MokaHotkeyFields.Always`.

### Added
- `MokaHotkeyFields.Never`: a hotkey that never fires while focus is in an editable field, so the field keeps its own
  keys. An app-wide Ctrl+Z, Ctrl+Shift+Z or Ctrl+Y for undo and redo no longer takes a text box's own undo. A shortcut
  with Ctrl, Cmd or Alt used to fire in every field.
- `MokaDropdownItem.Radio`: a `Checked` item that is one choice of several, such as which version of a document is
  open, is a `menuitemradio` with `aria-checked` and the same check. The arrow keys reach it.

### Fixed
- A checked `MokaContextMenuItem` drew a check, but screen readers heard a plain menu item. It is now a
  `menuitemcheckbox` with `aria-checked="true"`. An item with children or an address stays a plain menu item.

## [0.11.6] - 2026-11-28

### Added
- Toggle buttons. `MokaButton.Pressed` (`bool?`) makes a button a toggle: it writes `aria-pressed` and draws the pressed
  look while on, in the tone of its `Color`, on every variant and on both designs. `PressedChanged` makes
  `@bind-Pressed` work; the button keeps no state of its own, so a parent that doesn't take the change keeps the toggle
  as it was. Null, the default, writes nothing, and an `aria-pressed` passed through the button's attributes is written
  as given with no look. A link ignores it. Under forced colors a pressed button keeps a thin ring in the system color.
- Pressed looks, new design only: `MokaPressedButtonLook` for `Quiet` buttons (`Tint`, the default, `Raised`,
  `AccentIcon`, `Ring`, `Bar`) and `MokaPressedButtonFill` for the other variants (`Tinted`, the default, `Solid`). Set
  them for the app with `MokaTheme.WithPressedButtons` and `WithPressedButtonFill` (classes on the outermost theme root,
  as with `WithDisabledButtons`), or on one button with `PressedLook` and `PressedFill`. A pressed button keeps its
  `Look`'s shape, and a disabled one is drawn by its disabled look. The theme preview shows two toggles in the
  previewed theme's choices, and the theme serializer carries both.

## [0.11.5] - 2026-11-28

### Added
- `MokaDropdownItem.Checked` (`bool?`): an item that is on or off, such as "Show grid", is a `menuitemcheckbox` with
  `aria-checked`, and a check in the accent color takes the icon's place while it's on. Off, it shows its `Icon` or
  keeps the check's width, so the names line up. The app keeps the state (flip it in `OnClick`). Null, the default,
  keeps today's markup, and a link item ignores it. The arrow keys reach checkable items.
- `MokaTextArea.MaxRows`: with `AutoResize`, the most lines the box grows to before its text scrolls, never fewer than
  `Rows`. The docs listed it before it existed.

### Fixed
- `MokaTextArea.AutoResize` never grew: it hid the overflow and the resize handle, so long text was cut off. The box
  now grows and shrinks with its text through the CSS `field-sizing` property, from `Rows` lines up (`Rows="1"` is one
  line; the 60 px floor no longer applies with `AutoResize`), and keeps its width while text is typed. In a browser
  without `field-sizing` (Safari before 26.2, Firefox before 152) it shows `Rows` lines that scroll and can be
  resized, so nothing is cut off. `MokaSchemaForm`'s multi-line fields get the fix too.

## [0.11.4] - 2026-11-21

### Added
- `MokaCommandPalette` follows the WAI-ARIA combobox pattern with a listbox popup: the palette is a modal dialog named by
  the new `Label` ("Command palette"), the search box a combobox named by the new `SearchLabel` ("Search commands")
  whose `aria-activedescendant` follows the highlight, the commands a listbox of options with `aria-selected` on the
  highlighted one, groups labelled by their headings, and a polite live region that says `NoResultsText` when nothing
  matches. Tab now stays inside the open palette, and focus goes back where it was when it closes, as with
  `MokaDialog`.
- `MokaGlassCard.Href`, `Target`, `NewTabText` and `ActionLabel`: a card that is a link, built as `MokaCard`'s is (one
  link stretched over the card, the card's one tab stop).
- `MokaBlockquote.CitationTarget` and `NewTabText` for the citation link; `MokaBanner.Target` and
  `MokaNotification.Target` (init properties), with the words in `MokaBannerText.NewTab` and
  `MokaNotificationCenterText.NewTab`. A link that opens another tab gets `rel="noopener noreferrer"` and words for
  screen readers.

### Fixed
- `MokaAvatarGroup.Max` never hid anything and its "+N" never showed, since no avatar registered with the group. Now
  avatars past `Max` aren't drawn and "+N" counts them, so a page that sets `Max` below its avatar count shows fewer
  avatars and the count. The "+N" is a `MokaAvatar` and sizes like the others.
- `MokaAvatarGroup.Size` and `SizeValue` reach the avatars inside it; an avatar's own `Size` or `SizeValue` wins.
- On the new design a `MokaSplitButton`'s label follows the letter case setting (`WithLetterCase`) as `MokaButton`'s
  does; under Uppercase and Controls it stayed as written. Sentence case and the original design draw as before.

## [0.11.3] - 2026-11-21

### Added
- `MokaSplitButton.Href` and `Target`: the main part becomes a link (`<a class="moka-split-btn__primary">`), so a
  middle click, Ctrl+click and copy link work. `OnClick` still runs, and a disabled or busy link loses its address.
- `Href` and `Target` on `MokaChip` (the chip's main action), `MokaFloatingActionButton` and `MokaMenuBarItem` (an
  `a role="menuitem"`, as in WAI-ARIA's navigation menubar). Enter or Space on a menubar link opens another tab before
  `OnClick` runs and follows an in-page address after it, as the context menu does.
- `Target` on `MokaListItem`, `MokaCard`, `MokaBentoItem` (its Open link), `MokaLightboxAction` and `MokaAccountItem`
  (an init property; the constructor is unchanged).
- Every link above that opens another tab gets `rel="noopener noreferrer"` and ", opens in a new tab" for screen
  readers, set by a `NewTabText` parameter on the component (on `MokaAccountCard` for its items). Rows (list items,
  account card items, menubar and dropdown items) also show an external-link mark; buttons, chips and cards don't, since
  they have icons of their own. A component without an address renders as before.
- `MokaLink.NewTabText`: an `External` link now tells screen readers it opens a new tab.

### Fixed
- `MokaButton`'s link no longer carries `role="button"`, so screen readers announce it as the link it is; a disabled or
  busy link is `role="link"`. It also gets `rel` with its `Target`, which it never rendered.
- `MokaDropdownItem` links with a `Target` get `rel="noopener noreferrer"`, the mark and the words; an app's own `rel`
  on a same-tab link is kept.

### Changed
- A component that gained `Target` takes a lowercase `target` attribute as that parameter (Blazor matches parameter
  names without regard to case), so one already passing `target="_blank"` through its extra attributes, such as a
  `MokaCard`, now also gets `rel` and the words.

## [0.11.2] - 2026-11-20

### Added
- `MokaContextMenuItem.Href` and `Target`. An item with an address is a link (`<a role="menuitem">`), so a middle click,
  Ctrl+click and the browser's "copy link" work on it; focus stays on the menu, so it isn't a tab stop. With a `Target`
  that opens another tab it gets `rel="noopener noreferrer"`, an external-link mark and ", opens in a new tab" for
  screen readers (`NewTabText` on `MokaContextMenu`, `MokaContextMenuHost` and `MokaContextMenuTrigger`). Enter or Space
  opens the tab before `OnClick` runs, as the command palette does; an item for the app's own pages is followed after
  `OnClick`. An item with `Children` ignores its address, and items without one are drawn as before.

### Changed
- The command palette's `openTab` lives in Core's new `moka-links.js`, which the palette and the context menu share.

## [0.11.1] - 2026-11-20

### Added
- `MokaMenuItem.Target` and `MokaNavEntry.Target` open a link in another tab (`_blank` or a window's name), for a page
  outside the app such as another service's own web page. The link gets `rel="noopener noreferrer"`, an external-link
  mark after its text (hidden on a rail of icons), and ", opens in a new tab" for screen readers (`NewTabText` on the
  item and on `MokaAppShell`). A click on a group's link that opens another tab always opens it. `_self`, `_parent` and
  `_top` render as given and change nothing else.
- `MokaCommand.Target` does the same in the command palette. Such a command's row is a link, so a click, Ctrl+click
  and a middle click are the browser's own, and Enter opens the tab as soon as the palette hears the key, before the
  command's action runs: browsers let a page open a tab for five seconds after a key press, in Chromium, Firefox and
  WebKit alike. `MokaCommandPalette.NewTabText` sets the words screen readers hear. Commands without a `Target` are
  drawn and run as before.
- `UrlValues.OpensNewTab(target)` and `UrlValues.RelFor(target)`, the rule the menu and the palette share.

## [0.11.0] - 2026-11-20

### Changed (breaking)
- Ten types now use the namespace of the package that ships them, and the type forwards that kept their old names are
  gone, so code built against 0.10.x must be rebuilt. Each had moved to a lower package and kept its old namespace,
  which left namespaces naming the wrong package. To move:
  - `MokaTooltip`, `MokaTooltipPosition`: replace `@using Moka.Red.Feedback.Tooltip` with
    `@using Moka.Red.Primitives.Tooltip`.
  - `MokaSkeleton`, `MokaSkeletonShape`, `MokaSkeletonAnimation`: add `@using Moka.Red.Primitives.Skeleton`
    (`Moka.Red.Feedback.Loading` still holds `MokaSpinner` and `MokaLoadingOverlay`).
  - `MokaSparkline`: add `@using Moka.Red.Primitives.Sparkline` (`Moka.Red.Data.Chart` still holds the charts).
  - `MokaColorMode`, `MokaTableLook`, `MokaTableDensity`: `@using Moka.Red.Core.Theming`.
  - `MokaByteUnits`: `@using Moka.Red.Core.Utilities`.
- The theme generator's C# export writes `MokaTableLook` and `MokaTableDensity` by their short names. An export made
  before 0.11.0 that names them as `Moka.Red.Data.Table.MokaTableLook` needs that prefix removed.

### Added
- `MokaGrid.KeepEmptyColumns` keeps the empty columns `MinColumn` makes room for (`auto-fill` in place of `auto-fit`),
  so a few items keep the width they have in a full row instead of stretching across it.

### Fixed
- `MokaAvatar` with a length `SizeValue` scales its initials and icon with the box, by the share they have at each
  `Size` step, and a tile's icon scales with the tile; every `Size` step renders as before. Large initials read
  `--moka-font-size-xl` in place of a literal 20 px, so they follow the theme's text size and font scale. So
  `MokaAccountCard`'s avatar, 1.75rem at the Xs step, draws its initials at 12.8 px where they were 11 px.

### Docs
- Installation lists what `AddMokaRed()` registers and which components need each service, for an app that references
  individual packages, with measured CSS sizes per package set: an app's styles.css imports the scoped bundle of every
  referenced package, so referencing only the packages in use cuts the CSS each page loads.

## [0.10.2] - 2026-11-19

### Changed
- The packages ship minified CSS. In Release builds the scoped style bundles and `moka.css`, `moka-fonts.css`,
  `moka-flags.css` and `moka-boot.css` lose their comments and extra whitespace: about a third less CSS on an app's
  first page (scoped styles 277 KB to 184 KB gzipped). Rules, paths and URLs are unchanged; fingerprints, integrity and
  compressed copies are made from the minified files. Building the library from source, `-p:MokaMinifyCss=false` turns
  it off, and Debug builds keep the stylesheets as written.

### Added
- `MokaBentoItem.IconContent` draws anything in the icon's place (a picture, an identicon), hidden from screen readers
  and winning over `Icon`, and `MokaBentoItem.EndContent` puts content at the end of the head, before the Open link. On
  a clickable item a control in `EndContent` takes its own click.

### Fixed
- `MokaLogViewer`'s search box shrinks to fit a narrow toolbar instead of pushing past it, so under
  `SearchMode="OnSubmit"` its button no longer covers the level filter.

## [0.10.1] - 2026-11-19

### Added
- `MokaSchemaForm` reads an `anyOf` of formats on a text property, such as `[ { "format": "hostname" }, { "format":
  "ipv4" }, { "format": "ipv6" } ]`, as one text field that takes any one of them, with a message naming what it
  accepts; `MokaFormSchema.Check` applies the same rule. An `anyOf` of labelled constants stays a choice, and `oneOf` of
  formats is refused with a problem that suggests `anyOf`, since formats overlap (an all-digit host name).
  `MokaSchemaField.Formats` lists every format a text setting may take, `MokaFormSchema.MaxFormats` (8) bounds them,
  and `MokaSchemaFormText` gains `NotAnyFormat` and a name for each format.
- `MokaBentoGrid.Flow` (`MokaBoardFlow` Dense, Rows). Rows keeps a board's cards in their order: each card starts from
  its size's share of the row and the cards of a row grow to fill it, so a hidden card, or a wide one that doesn't fit,
  leaves no hole and moves no card ahead of another. Dense, the default, is today's grid. In Rows the drag bar shows
  the row the card will land in: beside a card it will join, or between rows.
- `MokaGauge.WarnAt`, `CriticalAt`, `LowIsBad`, `WarnText` and `CriticalText`, as on `MokaMeter`. Past a limit the arc
  and number take the warning or error color, and a word with an icon says "Nearly full" or "Full", or "Low" or "Empty"
  with `LowIsBad`. With no limit reached the markup is unchanged.
- `MokaLogViewer.TimestampFormat`, `TimestampFormatter`, `Hour12` and `TimeZone`: dates, a 12-hour clock and a time
  zone for timestamps, written in a `time` element when set. `Utc` and `Local` times move into the zone; `Unspecified`
  times are read as already in it. Unset, the timestamps and markup are as before.
- `MokaLogViewer.Order` (`MokaLogOrder` OldestFirst, NewestFirst) with `HasOlder` and `OnLoadOlder`: newest first, and
  older lines paged in from the old end by a busy button while the reader keeps their place. With `OnLoadOlder`,
  `MaxEntries` applies only when set.
- `MokaLogViewer.LevelFilter` (`MokaLogLevelFilter` Toggles, AtLeast) with a two-way `MinimumLevel`: one level and every
  worse one, as `journalctl -p` does, picked from a native select.
- `MokaLogViewer.SearchMode` (`MokaLogSearchMode` Live, OnSubmit) and `SearchDebounce`. `SearchTextChanged` reports
  only the text searched for.
- `MokaLogViewerText` gains `SearchButton`, `MinimumLevelLabel`, `AtLeast`, `ShowOlder` and `LoadingOlder`.
- `MokaTimeTicks.WithClock` is public, so a component can write times by the chart axes' clock rules.

### Fixed
- On a narrow `MokaLogViewer` a long source no longer squeezes the message to a few characters: plain rows give the
  message its own line when it would have less than 16em, and virtual rows cut the source with an ellipsis, its full
  name in `title`. Wide rows look as before.
- `MokaTabs` with `Overflow="Menu"` no longer paints a tab cut off at the row's edge before its first measure. Until
  the measure runs (after an interactive render or a prerender) the row shows whole tabs only and keeps the more
  button's room; static pages scroll as before.

### Changed
- bUnit tests that render `MokaTabs` with `Overflow="Menu"` need `SetRendererInfo`, since the tabs read
  `RendererInfo` and `AssignedRenderMode` to mark the state before the measure.

## [0.10.0] - 2026-11-19

### Changed (breaking)
- `MokaSegmentedControl` and `MokaSegment` are generic, `MokaSegmentedControl<TValue>` and `MokaSegment<TValue>`, so
  values can be enums, numbers or records. `Value` is `TValue?` and `ValueChanged` is `EventCallback<TValue>`; segments
  match by `EqualityComparer<TValue>.Default` and take the control's type. The markup is unchanged. To move:
  1. Razor treats a value on a generic parameter as C#, so write string literals as C#: `Value="week"` becomes
     `Value="@("week")"`, on segments and on the control.
  2. A control whose `ValueChanged` is a method group or a lambda with an untyped parameter needs `TValue="string"` (or
     your type); the compiler reports CS1503 at each one.
  3. In C# and tests, name `MokaSegmentedControl<string>` and `MokaSegment<string>`.
  4. Optionally bind an enum directly and drop `ToString` and `Enum.Parse`. Bind `T?` to start with nothing chosen and
     set `TValue="T?"` on its segments, since a segment infers its type from its own `Value` first.
- `MokaSegment.Value` is `[EditorRequired]`, and a segment outside a `MokaSegmentedControl` of its type throws
  `InvalidOperationException`, as `InputRadio` does outside its group.
- `MokaMeter.WarnText` and `CriticalText` are `string?`: null gives the word for the meter's direction ("Nearly full"
  and "Full", or "Low" and "Empty" with `LowIsBad`). Code that reads them gets null unless the app set them.
- With `AutoDetectColorScheme` on, `MokaThemeProvider` no longer uses `Theme`: `DarkTheme` and `LightTheme` are the two
  schemes, and components receive `DarkTheme` until the browser answers.
- `MokaThemeProvider` reads `RendererInfo` to write its token styles correctly on static and interactive renders, so
  bUnit tests that render a provider, or a component holding one, must call `SetRendererInfo` first (register services
  before calling it).
- `MokaTable` draws its markup in an internal child component after its columns have their parameters. A bUnit test
  that waits on a value the table sets and then reads the markup should wait for the markup itself, since bUnit can
  report the table's render before the markup's in the same batch. A browser applies the batch at once.

### Added
- `MokaSchemaForm`: a settings form drawn from a JSON Schema (draft 2020-12 keywords) on `MokaSettingsForm`. It handles
  text, numbers, switches and labelled choices (`oneOf` or `anyOf` of `const` and `title`), defaults, field checks before
  save, advanced settings (`x-advanced`), multi-line text (`x-multiline`), outside problems by property name, and
  write-only secrets with Keep, Change and Clear that the form never holds. `MokaFormSchema.Parse` reads a schema from
  text or a `JsonObject`, including what `JsonSchemaExporter` writes; it is bounded for untrusted input, reports every
  problem instead of throwing, and names keywords it can't honour rather than dropping them. `Check` and `WithDefaults`
  apply the same rules on a server. `MokaSchemaFormSave`, `MokaSecretChange` and `MokaSchemaFormText` complete it.
- `Danger` on `MokaDropdownItem`, `MokaContextMenuItem` and `MokaMenuBarItem`: the item and its icon in the error
  color, the popup look's danger color on the new design, kept over the error tint when the item is lit.
- `Href` and `Target` on `MokaDropdownItem`: the item is an `a` with `role="menuitem"`, so middle click, a new tab and
  downloads work. It still closes the dropdown and raises `OnClick`; `javascript:`, `vbscript:` and `data:` addresses
  leave a plain item, and a disabled link has no `href`.
- `MokaTabItem.Group` and `MokaTabs.GroupLook` (`MokaTabsGroupLook`: `Label`, `Divider`): tabs next to each other with
  the same group stand under the group's name, with a line between groups. Each tab is described by its group's name,
  since a tab list may own only tabs, and the arrow keys, Home and End walk every tab across groups. With
  `Overflow="Menu"` the menu lists dropped tabs under their group, each a named `role="group"`.
- `layout.heading` in Core's `moka-fit.js`: children that head a run of items never drop, are never counted or given a
  position, and hide once their run is empty.
- `MokaBentoGrid.MinColumn`: as many columns as fit, each at least that wide, with item spans and starts capped at that
  count. `MokaBentoGrid.StretchCards`: a board's cards in one row are as tall as the row.
- `MokaMeter.LowIsBad`: the thresholds count down, for a level where low is bad such as a battery charge.
- `MokaCarousel.AspectRatio`: sizes the carousel, and its viewport, track and slides fill it. `CssValues.IsAspectRatio`
  checks such a value.
- `MokaToggleGroup.FullWidth` (items share the row) and `StackBelow` (one item per row under a width, as on
  `MokaSegmentedControl`).
- `MokaCodeHighlighters.Yaml`, and `For` takes `yaml` and `yml`.
- `MokaLogViewer.Virtualize` and `VirtualRowHeight` draw only the rows in view, one line each. `ItemsProvider` and
  `RefreshDataAsync()` load rows on demand, filtered by the provider. `SearchText` and `Levels` bind two ways.
  `MokaLogEntry.Exception`, `Properties` and `HasDetail`: a row with detail opens under itself, or in a pane under the
  list when virtualized, and `DetailTemplate` draws it. `MokaLogViewerText` holds every word.

### Fixed
- `MokaTable`: a column's `CellTemplate` or `HeaderTemplate` that used a value of the page's render (a loop variable, a
  local) showed the value from the render before, and a template swapped for another never showed. The table now draws
  its markup once its columns, heading groups and pager part have the parameters of the render under way, as QuickGrid
  does. A changed column setting or pager part no longer costs a second render, and the pager part's pager shows in the
  first render. A template on a column nested two components deep still updates one render late.
- `MokaTable`: pinned cells lay their surface and row tint on an opaque base, so rows scrolling under a pinned column no
  longer show through a see-through surface. The base is the `--moka-table-pin-background` property, the page's
  background by default.
- `MokaProgress` draws its bar and ring in `Color`, on both designs; it took the parameter and ignored it. Unset keeps
  the primary color and today's markup, `Surface` draws in the on-surface color, and segments keep their own colors.
- `MokaThemeProvider` with `AutoDetectColorScheme` shows the OS color scheme from the first paint. Both themes' tokens
  go out under `prefers-color-scheme` media queries, so prerendering and static pages no longer show the dark theme to
  a light OS, a static page follows the OS, and the interactive render matches the prerendered one. The root carries
  `moka-scheme-auto` until the browser answers, then `moka-dark` when dark.
- `MokaThemeProvider`'s token styles were HTML-encoded on prerendered and static pages, so tokens with quotes (font
  families) or plus signs (`calc()` heights) didn't apply there, and a nonce-scoped root lost every token on a static
  page. They now go out as markup on a static render and as text on an interactive one.
- `MokaBentoGrid` columns are `minmax(0, 1fr)`, so wide content no longer widens its column past the grid's edge.
- `MokaToggleGroup` wraps items that don't fit instead of clipping them. A group that fits on one row lays out as before.
- `MokaCodeEditor` tells password managers to leave its text alone (`autocorrect="off"`, `data-1p-ignore`,
  `data-lpignore="true"`, `data-bwignore`, `data-form-type="other"`). The app's own attributes still win.
- `MokaLogViewer.AutoScroll` did nothing. It now keeps the newest entry in view while the list is at the bottom, so
  logs open at the newest entry. The level filter buttons carry `aria-pressed`, and the search box is named by
  `MokaLogViewerText.SearchLabel` ("Search logs").

## [0.9.1] - 2026-11-18

### Fixed
- `MokaTable.MinWidth` no longer applies to the phone list (below 720 px) or the List look, which have no columns to keep
  wide. It kept the list that wide inside a box that scrolled sideways, so cells in the `Trailing` slot, such as row
  buttons, sat out of view. Tables drawn as columns keep their minimum width and scroll as before. The table now
  carries the value as `--_table-min` rather than an inline `min-width`.

## [0.9.0] - 2026-11-18

### Added
- `MokaRadarChart` (`MokaRadarAxis`, `MokaRadarSeries`, `MokaRadarScale`, `MokaRadarGridShape`): a few series across 3
  to 12 axes, on a shared scale or one per axis, with reversed axes, gaps, looks, texture, legend, keyboard, table view
  and export. Its docs point to bars for comparing values.
- `MokaDonutChart.MaxSegments` (default 8): on the chart frame the smallest segments past it fold into a muted
  "Other (n)" the legend can hide. The classic ring never folds.
- Chart names in `MokaChartText` (`LineChart` to `RadarChart`, `Chart`, `Described`), plus `RadarKeys` and `Axis`, so a
  chart's default accessible name translates; the English text is unchanged.
- `MokaTable.SelectAllMatching`: under remote windows (`ServerData` with `Virtualize`) the header box picks every row
  the source matches, kept as every row but those unticked since, the way server-side grids keep it. `SelectionChanged`,
  `CurrentSelection()` and `MokaTableSelection<TItem>` (`AllMatching`, `Items`, `Except`, `Count`, `Matching`) report
  it; a new search or filter, a new `SelectedItems` or a plain row click ends it.
- Under remote windows a Shift run reaches past the window, asking the source for the rows between (one request per
  stretch, cancelled by a newer run, a reload or disposal), and an arrow key onto a row still loading waits for it.
- Grouped tables window their headings and rows from a `ServerData` source that sends every group's totals; folded
  groups leave their rows out of the requests. Group totals that don't cover the result page instead.
- `MokaTableRequest.RowsOnly` is true on windows after the first; the table keeps the first window's count, totals,
  group totals and facets, so a source can skip counting on later windows.
- `MokaOtpInput.FillFromSms`: reads a code from a text message through the WebOTP API where the browser supports it.
- `Order` on `MokaWizardStep`, `MokaStep`, `MokaCarouselSlide`, `MokaInfiniteCarouselSlide`, `MokaColumn` and
  `MokaColumnGroup`, and a `MokaChildList<TChild>` constructor that takes an order key (lower first, ties keep markup
  order), to place a child rendered inside a component of your own, which Blazor renders after the parent's direct
  children.
- The charts overview says what to use instead of a dual y axis (charts in a sync group, `IndexTo`) and of a pie with
  many slices (ranked horizontal bars, or the donut folding).

### Fixed
- `MokaTable` with `ServerData` and `Virtualize` requested windows in a loop far down a long result (about 180 cancelled
  requests and 1.5 MB a second), and `MokaVirtualList` mismeasured items holding absolutely positioned content. Their
  scroll containers weren't the containing block of what rows position absolutely, so a placeholder's visually hidden
  text stayed outside the scroll (CSS 2.1 section 11.1.1) and Virtualize counted it in the height between its spacers.
  The scroll containers are positioned now.
- Under remote windows the footer and group headings show the source's totals only, not one window's; list filter
  values without `FacetsFromServer` gather across windows instead of changing with each one.
- Group headings and a row's edit problems drew nothing inside `Virtualize`.
- A source that doesn't count no longer shrinks the scroll when scrolled back up, and a failure from a window request
  already cancelled no longer shows as the table's failure.
- A grouped `ServerData` table with `Virtualize` drew windows with no headings; it now windows them or pages.
- A donut on the chart frame with more than 8 segments gave the ninth the first one's color; it now folds the smallest
  into "Other".
- A `MokaChartLegend` on its own with `SyncGroup` and `Highlight` highlights the series in its group's charts on
  pointer and focus.
- In forced colors (Windows High Contrast), bars, legend keys, tooltip and readout keys, donut segments and squares,
  heatmap cells, treemap tiles, sankey nodes, plot bands and meters keep their colors instead of vanishing.
- Printing without background graphics keeps legend keys, donut segments and squares, heatmap cells, treemap tiles,
  sankey nodes, plot bands, readout keys and meters.

### Breaking
- `MokaOtpInput` and `MokaPinInput` are one field drawn as a box per digit, on a new `MokaCodeInputBase`
  (`MokaVisualInputBase<string?>`), instead of one input per digit on `MokaSegmentedInputBase`. A pasted code, or one
  the browser offers (`autocomplete="one-time-code"`), fills every box; a screen reader hears one named field
  ("One-time code" or "PIN" without a `Label`); spaces, hyphens and full-width digits are tidied; and the value posts
  on a static page. This follows web.dev's SMS OTP form guidance, GOV.UK's "Confirm a phone number" pattern and WCAG 2.2
  success criterion 3.3.8, which counts boxes that take one pasted digit as a barrier. Markup changed: one `input`
  (`.moka-otp-field`, `.moka-pin-field`), `.moka-otp-digit` and `.moka-pin-digit` are drawn `div` boxes, no
  `role="group"`, the label uses `for`, and `Id` and unmatched attributes go on the field. OTP digits use the mono
  font. As with `InputText`, a `@bind-Value` whose getter calls a method throws.
- .NET 9 is no longer supported. Every package targets net10.0 only, since .NET 9 reached end of support on November
  10, 2026. An app on .NET 9 stays on 0.8.x until it moves to .NET 10.
- The `dotnet new` templates no longer offer `--Framework net9.0`; `net10.0` is the only choice.

### Changed
- The packages depend on Microsoft.AspNetCore.Components.Web 10.0.15, and Moka.Red.Diagnostics also on
  Microsoft.Extensions.Hosting.Abstractions 10.0.15, as one central version each rather than a version per framework.
- `MokaReconnectModal` follows Blazor's `components-reconnect-state-changed` event instead of watching the dialog's
  classes, as the Blazor Web App template does, and a Resume that fails moves focus to Reload.

## [0.8.1] - 2026-11-16

### Added
- `MokaChildList<TChild>` (Core): keeps the child components that register with a parent in the order they stand in
  the parent's content, the way ASP.NET Core's QuickGrid collects its columns, so a child inside an `@if` that comes
  back takes its place again. `MokaWizard`, `MokaStepper`, `MokaCarousel`, `MokaInfiniteCarousel` and `MokaTable` use
  it, and a library of your own can too.

### Fixed
- `MokaStepper`: a step inside an `@if` that comes back takes its place in the markup again, with its number and
  connector. The active step stays active when steps before it come or go, and a bound `ActiveStep` hears the new
  position.
- `MokaCarousel`: the slide showing stays showing when slides before it come or go, and a bound `ActiveIndex` hears the
  new position.
- `MokaInfiniteCarousel`: a slide that comes back takes its place again, so the copies at the wrap-around ends show the
  right slides; the slide showing stays showing, and a bound `ActiveIndex` hears its new position.
- `MokaTable`: a column, a column in a `MokaColumnGroup`, or a whole group that comes back takes its place in the markup
  again, and "Put the columns back" puts it there. An arrangement in force still decides where a column it names goes.
- A `MokaWizardStep` that comes back takes its place in the markup again; it joined at the end. The wizard rebuilds its
  step list on every render in the order its steps render, the way ASP.NET Core's QuickGrid collects its columns, and
  the step on screen stays on screen when one comes back before it, with a bound `ActiveStep` hearing the new number.

## [0.8.0] - 2026-11-15

### Added
- `MokaTabStrip.ShowTabList` and `TabListLabel`, also on `MokaTabContainer`. While the tabs don't all fit, a button at
  the strip's end lists every open tab, grouped, with each tab's icon, badge and pin. Picking one activates it, opens its
  collapsed group, scrolls it into view and focuses it; tabs never leave the strip, so they keep close, pin, Delete,
  middle click and their context menu. Off by default, with today's markup. Also `MokaTabIconProvider.TabListIcon`.
- `--moka-focus-glow`, the soft glow that joins a focused field to its open list in the Attached list look.
- `MokaKanbanBoard` shows where a card will land while it moves: a copy follows the pointer, the card's place dims, the
  column it would land in lights up and a bar marks the spot. A drop goes where the bar showed, also within the card's
  own column (it always went to the end of another column before). Cards move with a mouse, a pen, a finger (after a
  short hold, so a swipe still scrolls) or the keyboard (Space to pick up, arrows to move, Space to drop, Escape to put
  back, each step announced through `Text`, `MokaKanbanText`), and the board and its columns scroll near their edges.
  All of it runs in the browser; only the drop reaches .NET. New: `MokaKanbanColumn.Limit` (a work-in-progress limit
  shown in the header), `MokaKanbanItemMovedArgs.FromIndex` and `ToIndex`, `ItemKey`, `ItemLabel`, and `Disabled`,
  which stops moving. A press on a control inside a card stays the control's.
- Diagnostics are off outside Development unless `DiagnosticsOptions.EnableOutsideDevelopment` is set, since the
  console shows the server's logs to whoever opens the page: the overlay, the page and every panel render nothing, the
  logger captures nothing and the service records nothing. The environment comes from `IHostEnvironment` or the
  WebAssembly host's environment; a Blazor Hybrid app, which has neither, keeps them on, since its call to
  `AddMokaDiagnostics()` is the switch and it serves one user.
- `DiagnosticsSettings` (`IMokaDiagnosticsService.Settings`, with `Changed`): position, width, pause, render and JS
  interop tracking and the event log size are kept per window, so on Blazor Server one person's change no longer
  reaches everyone; the popup page edits its opener's settings. The console level stays app-wide, since one buffer
  holds the app's logs, and the Settings tab says which is which.
- The diagnostics overlay and page follow the WAI-ARIA tabs pattern: a tab list with one tab stop, Left, Right, Home and
  End between tabs, manual activation, and a labelled tab panel. The Network tab has its own Clear.

### Fixed
- A focused control's ring (`--moka-focus-ring`) is solid accent past a hairline of surface, on every theme. The glow it
  drew (22% of the accent on the new design, 8% on `MokaTheme.Dark` and `Light`) measured 1.1 to 1.5:1 against the
  surface, short of the 3:1 a focus indicator needs (WCAG 1.4.11); the solid ring is 4.9:1 or more. `Dark` keeps its
  inner glow inside the ring. A field in error rings in solid error (`--moka-focus-ring-error`), which was a 22% tint.
  This changes how focus looks on `Dark` and `Light`, which otherwise render as before.
- Every focus rule that draws `--moka-focus-ring` sets its own transparent outline as wide as `--moka-focus-width`, which
  draws nothing until forced colors (Windows High Contrast) drops box-shadows and shows the outline in the system color.
  209 rules in 103 stylesheets. 97 of them turned the outline off, so forced colors showed no focus; 107 left it to
  whatever else matched, so some drew the page-wide ring or the browser's outline beside the ring and some showed
  nothing in forced colors.
- Charts draw again when their parent renders with `TitleContent`, `Actions`, `EmptyContent`, `ErrorContent`,
  `ToolbarControl`, `TooltipTemplate`, a donut's center or a dot plot's `NameTemplate`, so a fragment that reads the
  page's own fields no longer keeps its first text. A fragment can't be compared, so a chart given one renders its frame
  with its parent but rebuilds nothing and leaves the marks alone. An open tooltip or pin card draws its template again,
  and a donut's center also updates when the chart has a `DataVersion`.
- `MokaWizard` without `Rail` drew its steps' previous `IsValid`, `Title` and `Icon`, so Next and Finish changed one
  render after the page made a step valid or invalid. A step that changes has the wizard render again in the same batch.
- A `MokaWizardStep` the page stops rendering leaves the wizard: the steps after it move up, the step on screen stays on
  screen, and a bound `ActiveStep` hears the new position. It stayed in the indicator and the count before.
- `MokaDropdownItem` renders the attributes it is given on its menu item; it dropped them.
- `MokaChartAxis.TickTemplate` is drawn again whenever the parent renders, so a template that reads the page's own
  fields no longer keeps its first text, and a template written inline no longer rebuilds the chart on every parent
  render: the axis is compared without it, and only the ticks redraw. `MokaChartAxis.TickValues` is compared item by
  item, so a list written inline no longer rebuilds the chart either.
- `MokaTabStrip.TabStripCssClass` lands on the strip's outermost element, the row that also holds the All tabs button
  when `ShowTabList` is on; it landed on the tab list inside it.
- `MokaBentoGrid` fills its container with its margin inside (`moka-fill-width`), so a `Margin` no longer pushes it past
  the container's edge.
- The `mokared-maui` template builds. It had no `Platforms` folder, so no platform had an entry point, and it registered
  a font it didn't ship and called `AddDebug()` without the logging package. It now follows the .NET MAUI Blazor Hybrid
  template: entry points and manifests for Windows, Android, iOS and Mac Catalyst, the iOS and Mac Catalyst scene
  lifecycle on .NET 10, an app icon and splash screen, unpackaged Windows builds, an `--applicationId` option, and no iOS
  or Mac Catalyst targets on Linux. The template descriptions name the Red theme the templates start with.
- Diagnostics: the Theme tab lists every token the theme writes (it listed 53 of 299), grouped by token group, with a
  swatch of the resolved color for colors written as `var()` or `color-mix()`.
- Diagnostics: panels render only when their data changed, and Console and Log rows are keyed. On Blazor Server a Log
  refresh after a dozen new events sent about 130 KB and now sends about 9 KB, and an idle Log tab sends nothing (it
  sent a batch every second).
- Diagnostics: the panel's tab row scrolls when the tabs don't fit, with an arrow at each end that has tabs out of
  view, and keeps the active tab in view. The panel is never wider than the window.
- Diagnostics: opening the panel from the badge moves focus into it and closing it puts focus back on the badge.
  Escape closes it, and the icon buttons and the settings tab have accessible names.
- Diagnostics: the page opened from the overlay's new-window button shows the overlay's theme, follows it, and says
  when the window that opened it has closed.
- Diagnostics: calling `AddMokaDiagnostics` twice no longer captures every log message twice.
- Diagnostics: an overlay disposed after a newer one registered no longer removes the newer one's keyboard shortcut.
- Diagnostics: the Perf tab's Clear no longer marks disposed components active again, a component disposed while
  tracking is paused no longer stays active, and disposed render entries are capped at 500.
- Diagnostics: first renders are timed (they were recorded as 0 ms), and a render nothing timed records 0 rather than
  the previous duration.
- Diagnostics: the Log tab's type filters apply at once, expanding one console exception no longer expands another
  logged in the same moment, the console level setting offers Trace and Critical, and the Services tab calls
  `GC.GetTotalMemory` "Allocated".
- Diagnostics: a failure while a panel refreshes reaches Blazor's error handling instead of being lost.
- Diagnostics: the page loads the library stylesheet (its layout renders a `MokaThemeProvider`), and JS interop calls
  and GC figures each appear on one tab (Network and Memory) instead of two.
- An element dragged through `moka-drag.js` `makeDraggable` (the diagnostics panel, a draggable dialog) drops a right
  or bottom inset it started from, so it no longer stretches between that edge and where it was dropped.

### Changed
- `MokaBentoGrid`, `MokaRetroGrid`, `MokaWatermark`, `MokaCommandBar`, `MokaFormBuilder`, `MokaKanbanBoard`,
  `MokaKeyValue`, `MokaLogViewer` and `MokaTerminal` derive from `MokaVisualComponentBase`, so they take `Margin`,
  `Padding` and `Rounded` on their root like every other visual component (they fell through as HTML attributes before).
  Default markup is unchanged.
- `MokaWatermark.Color` is a theme color (`MokaColor?`) that draws the text in that palette color; `Surface` is the
  on-surface color.
- Diagnostics: a second `AddMokaDiagnostics` call applies its `configure` to the options already registered. New
  `ThemeTokenKind.Other` and `ThemeToken.ResolvedColor`; the export downloads as a stream (the file is the same).
- Diagnostics: icon-only controls are library icons named by `aria-label` and a `MokaTooltip`, not glyphs with a
  `title`; the Perf tab shows the component lifecycle with the average render time; the Services tab lists the
  registered services and renders once. The package depends on Moka.Red.Primitives and
  Microsoft.Extensions.Hosting.Abstractions.

### Breaking
- Diagnostics: `IMokaDiagnosticsService.GetThemeTokens` returns groups named after `MokaTokenGroup` (Color,
  Typography, Spacing, Radius, Layout and the rest) instead of Palette, Typography, Spacing and Border Radius.
- Diagnostics are off outside Development unless `EnableOutsideDevelopment` is set. bUnit's default environment is
  Production, so a test that renders the overlay sets Development or opts in.
- Diagnostics: `IMokaDiagnosticsService.Settings` is a new interface member. The position, width, event log size and
  tracking values in `DiagnosticsOptions` are starting values for each window; the Settings tab no longer writes them,
  and its Auto-expand row is gone. `ClearPerformanceData()` clears only JS interop calls; `ClearRenderData()` also
  resets the disposed count. `MokaDiagnosticsPage` implements `IAsyncDisposable`, and `ServicesPanel` is no longer
  `IDisposable`. Tabs carry `aria-selected` instead of `aria-pressed`.
- `MokaKanbanBoard` raises `OnItemMoved` for a move within a column too (`FromColumnIndex` equals `ToColumnIndex`), and
  inserts a card where it was dropped rather than at the end of the column. Its cards no longer use the browser's
  native drag and drop.
- `MokaWatermark`'s CSS color parameter is `ColorValue` (`string?`), since `Color` is the base class's `MokaColor?`.
  Rename `Color="#ef5350"` to `ColorValue="#ef5350"`; it fails at build time. `ColorValue` wins over `Color`.

## [0.7.0] - 2026-11-15

### Added
- `MokaBreadcrumbItem.OnClick`, for a trail whose levels are picked through the app's own state rather than an
  address. A level with `OnClick` and no `Href` is a button styled as the link; a link with `OnClick` raises it too, and
  the current page stays text. Such a level can be picked from the menu of folded levels, and the back link a narrow
  trail shows is a button when the parent has no address.
- `MokaTheme.WithControlHeights(MokaControlHeights)`. `Matched` makes buttons, toggle groups and segmented controls as
  tall as a text field or select of the same `Size`, so a toolbar or form row of mixed controls lines up; `Standard`,
  the default, keeps each kind's own height. New design only. Every provider sets it for what it holds, so a nested
  provider can choose otherwise. The appearance panel has a Control heights row (`MokaAppearanceRows.ControlHeights`,
  in `Components` and `All`), `MokaAppearance.ControlHeights` holds it, and the theme export writes it.
- Tokens `--moka-control-height-xs`, `--moka-control-height-sm` and `--moka-control-height-lg`: the medium control
  height less `--moka-spacing-xl`, less `--moka-spacing-md`, and plus `--moka-spacing-md`. Fields, selects and pickers
  wrote these steps out by hand in 64 places; they read the tokens now, at the same heights.

### Fixed
- `MokaThemeProvider` reads `AutoDetectColorScheme` on every render. Turning it on after the first render starts
  watching the system color scheme, and turning it off stops watching and shows `Theme`.
- `MokaTree`: Arrow Right on an open item whose children haven't arrived yet stays on the item, as the tree pattern
  says. It moved to the next item.
- A `MokaDonutChart` on the chart frame (any newer parameter, the Bar and Waffle shapes) no longer stands several times
  taller than what it draws. Its root was a flex column that measured the frame at its narrowest; it's a block now, as
  every other chart root is.
- On the new design the page-wide keyboard focus ring no longer draws over a component that turns its outline off. It
  weighed two classes and came after the components' styles; it weighs nothing now. Menus, lists and grids whose lit
  item shows the keyboard (context menu, radial menu, file browser, emoji panel, country grid), dialogs, drawers,
  sheets and the lightbox when focused as a whole, and the select, cascader and tree select boxes draw no second ring
  round themselves. Links and controls with no ring of their own keep the page ring.
- Rules aimed at an icon or row a component hands to a child component now reach it: `MokaValidationSummary`'s icon is
  in the error color and lines up with the first line of text, `MokaTable`'s failed-load icon is in the error color,
  `MokaSplitButton`'s arrow turns over while its menu is open, and on a phone the rows of a table's `FooterContent`
  lay out like its totals row. Rules that could only repeat what `MokaIcon` already does were removed.

### Removed
- `MokaContextMenu.FocusRing` and `MokaContextMenuHost.FocusRing` (breaking). The menu draws no ring round itself on
  either design now, which is what `FocusRing="false"` did. Remove the parameter: Blazor throws when a component is
  given a parameter it doesn't have.

## [0.6.2] - 2026-11-14

### Added
- `MokaFeedbackOptions`, app-wide settings for the Feedback services, set through `AddMokaFeedback(f => ...)`,
  `MokaRedOptions.Feedback` or `services.Configure<MokaFeedbackOptions>(...)` (the options pattern; several calls add
  up). Both settings are off by default, so nothing changes until an app sets them.
  - `ToastDefaults` (`Action<MokaToastOptions>?`) runs on every toast after its message and severity are set and
    before the call's own `configure`, so defaults can depend on severity and a call still wins. It reaches `Show`, the
    `ShowSuccess`-style helpers, `Track`'s loading toast and `MokaToast` in markup. A later `Update` keeps what the
    toast had.
  - `NotificationLimit` (`int?`) caps the notifications `IMokaNotificationService` keeps: past it, the oldest read go
    first, then the oldest unread, never the one just pushed; replacing an entry by id or key removes nothing.

### Changed
- `MokaToast` writes only the parameters the page passes, so the app's toast defaults keep the rest. Without defaults
  every toast is the same as before.
- `MokaToastService` and `MokaNotificationService` take an optional `IOptions<MokaFeedbackOptions>` as their last
  constructor parameter. Code that calls these constructors compiles as before, but must be rebuilt against this
  version.

## [0.6.1] - 2026-11-14

### Fixed
- `MokaNumericField` applies `Min`, `Max` and `Step`, as the 0.6.0 notes said it did; they were declared and never
  read. A number typed outside the range is reported as the nearer limit at once, the box keeps the typing while it has
  focus and shows the limit once focus leaves, and an empty box of a type that can't be null is reported as `Min`. A
  limit applies only when passed, so a field of `int` without `Min` still takes negative numbers. With a `Step` above
  zero the input is a spin button: Arrow Up and Arrow Down step the value within the limits, through a small script
  that sends .NET only those two keys, and a step past the end of the type leaves the value.
- `MokaTable` groups by a column that has a `GroupKey` and no `Field`, so a hidden column can hold just the key. Such a
  column used to be skipped, leaving the rows flat. Its column menu offers "Group by this column" too.
- `MokaDockLayout` with `AllowDragging="false"` moves a floating window by its header again. Only docking somewhere
  else, from a tab or a docked group's header, is refused, and a docked group's header no longer shows a grab cursor.
- `MokaNumericField` over a type with fractions (`double`, `float`, `decimal`, `Half`) asks for the decimal keypad
  (`inputmode="decimal"`), since the numeric keypad has no decimal point on some phones. Whole-number types keep the
  numeric one. `MokaTable`'s number editor asks for the keypad its column's type fits.

## [0.6.0] - 2026-11-14

### Breaking
- **Inputs bound one way.** When a parent passes both `Value` and `ValueChanged`, the parent owns the value: the input
  shows the pick while the handler runs, then shows whatever the parent passes back, so a refused or clamped change
  goes back on screen and in the browser. This holds for every input, on the input bases or not. `CurrentValue` and
  `CurrentValueAsString` on `MokaInputBase` no longer write `Value`, so `Value` read through a component reference is
  always the parent's. `MokaToggleBase.Toggle()` is now `SetChecked(bool)`. A parent that passed both and never stored
  the new value now sees the change undone; store it, or use `@bind-Value`. With no `ValueChanged`, or `ValueChanged`
  without `Value`, an input keeps its own state as before.
- `MokaCalendar` raises `ValueChanged` before `OnDateClick`, `MokaCreditCardInput` the number before
  `OnCardTypeDetected`, and `MokaSearchInput` searches without waiting for `ValueChanged`. `MokaSchedulePicker` and
  `MokaFormBuilder` report new lists and fields and never edit the caller's. `MokaCountrySelect.PickFromGrid` returns
  `void`. No change callback fires when the value didn't change.
- `MokaNumericField<TValue>` drops its `struct, INumber<TValue>` constraint and takes the built-in number types and
  their nullable forms; a nullable field opens empty and posts null. `Min`, `Max` and `Step` now apply.
- **Toasts.** `Show` and the `ShowX` helpers return a `MokaToastHandle` (`Update`, `Dismiss`). `OnToastAdded` and
  `OnToastRemoved` are replaced by one `Changed` event and the `Toasts` snapshot. `Remove` is `Dismiss`.
  `MokaToastOptions.DurationMs` is `Duration` (`TimeSpan?`, null keeps the toast) and `CustomIcon` is `Icon`.
  `MokaToastMessage` is an immutable record without `Options`, and `CreatedAt` is a `DateTimeOffset`. The action
  button closes its toast unless `CloseOnAction` is false. Toasts past `MaxVisible` wait without counting down.
- The words of `MokaNotificationCenter` (`TodayText`, `EarlierText`, `NewCountText`) and `MokaNotificationBell` moved
  into their `Text` records.
- `MokaCodeSpan` and `MokaCodeTokenKind` moved to the `Moka.Red.Core.Code` namespace in Core.
- **Theming.** Theme equality now includes the accent, the seed and pinned tokens; compare `ToCssVariables()` to ask
  whether two themes draw the same. A nested `MokaThemeProvider` writes only the tokens that differ from its parent,
  so its root's `style` no longer lists every token. The dark token blocks in `moka.css` no longer apply on a provider
  root.
- **ThemeGen.** `MokaThemeEditor`, `MokaPaletteEditor`, `MokaTypographyEditor` and `MokaSpacingEditor` are removed:
  they edited colors one by one and skipped the derivation that keeps contrast. `MokaThemeStudio` replaces them.
  `MokaThemePreview` and `MokaThemeImportExport` draw new markup, the C# and CSS exports changed shape (the C# export
  is now a `With` chain), and ThemeGen references Feedback, Navigation and Data.
- **MokaTable.** `ServerData` takes a `MokaTableRequest` (`Search`, `Sorts`, typed `Filters`, `Cursor`, `StartIndex`,
  `Facets`, `Aggregates`, `Groups`) and `MokaTableResult.TotalItems` is `int?`. `SortColumn`, `SortDirection`,
  `PageSizeChanged`, `Layout`, `LayoutChanged`, `MokaTableLayout`, `ActiveView`, `ViewPicked` and
  `MokaTableSortDescriptor` are replaced by one bindable `State` and a column's `DefaultSort`. `PageSizeOptions`,
  `PaginationPosition`, `StickyPagination` and `ShowMore` moved to the `MokaTablePager` part. `Dense` is `Density`.
  `SearchPlaceholder` and `ActionsColumnTitle` moved into `Text`. `GroupBy` names a column. A view is
  `MokaTableView(Name, State)`. `ShowFilters` is `FilterControls`. `Sticky` is `Pin`. `OnCellEdit` and the column's
  `OnCellEdited` are replaced by `OnRowSave`, with typed values. `SelectedItems`, `PageSize` and the pager's
  `CurrentPage` are owned values (see inputs above). A failed load shows an error with Retry instead of reaching the
  error boundary. The table is an ARIA grid, exports follow the column order on screen, and search and text filters
  read the text a cell shows.
- **MokaDockLayout.** `Size` and `SizeChanged` are text ("320px"), so `@bind-Size` compiles. Several panels on one side
  become tabs of one group instead of overlapping. The markup is new, floating windows sit inside the layout, headers
  show Maximize and a menu (set `Controls` for the old row), inactive tabs render lazily, `MokaDockPanel.OnResized`
  and `OnFloatingMoved` are gone, and Layout references Feedback.
- **MokaMenu.** An item with both `Href` and children draws a link and an arrow button (the link was ignored before),
  and its `OnClick` fires only when the link is followed.

### Added
- **Themes from seeds.** `MokaThemeSeed` (accent, neutral, optional status colors, contrast level, neutral strength)
  and `MokaTheme.FromSeed` build a dark and light theme in OKLCH whose text meets WCAG AA by construction (AAA with
  `More`), keeping the accent exactly as given. `WithSeed`, `WithNeutral`, pinned tokens (`WithToken`, `WithoutToken`,
  `Pins`) and `CheckContrast()`, a report of every text and line pair with its WCAG ratio and APCA Lc.
- A color library in `Moka.Red.Core.Colors` (sRGB, linear, OKLab, OKLCH, HSL, HSV, CSS parsing and formatting,
  gamut mapping, `color-mix()` mixing, WCAG and APCA contrast) and a token table, `MokaTokens`, with
  `theme.ToTokenMap()`.
- Theme choices `WithTables`, `WithTableDensity` and `WithDocks`, and `--moka-code-*` tokens for code colors.
- **Syntax highlighting.** `MokaCodeBlock.Highlighter` with `MokaCodeHighlighters` for Razor, C#, HTML, XML, CSS,
  JSON and shell (`For(language)` picks one). A code block without one renders exactly as before; `MokaCodeEditor`
  takes the same highlighters.
- **Notifications.** Toast `Key`, `Repeats` (Count, Stack, Replace), `Track` for a task that turns one toast from
  loading to success or error, `Progress` with five progress looks, `AlsoInCenter`, swipe to dismiss on touch, and
  `MokaToast` written in markup. `IMokaAnnouncer` for screen reader messages, banners (`IMokaBannerService`,
  `MokaBannerHost`, dismissals remembered), notification center items with actions, links and keys, and an opt-in
  `IMokaSystemNotifier` for the browser's notifications.
- **MokaThemeStudio**, a theme generator: presets or seeds and every style choice, a sample app in dark, light or
  both, a contrast report, every token with pinning, and C#, JSON and CSS export. "Show what changed" (off by default)
  outlines what a change touched. `MokaThemePair`, and custom accent and neutral colors on `MokaAppearancePanel`.
- **MokaTable.** One savable `State` with `StorageKey`; three densities; seven looks (Lined, Soft stripes, Cards,
  Sheet, Airy, Framed, List); seven pagers (Numbered, Entries, Compact, Jump to page, Load more, Endless scroll,
  Cursor); 16 column kinds (Person, Icon and text, Status, Progress, Yes or no, Date, Number, Money, Bytes, Link, Row
  menu, Actions, Copyable, Sparkline, Rating, Image) and an edit column; five filter UIs (typed row, header menus with
  chips, quick filters with counts, facets, a builder) with typed filters to the server; bindable search with
  highlighting; columns pinned on both sides; a column menu; header groups; row click selection, double click,
  pinned rows and expand all; nested grouping with totals across pages; server totals; distinct no-results and
  failed-load states; cell and row editing with validation, add, delete and undo; Excel export written without a
  package; copying rows and cell ranges as a table; the ARIA grid pattern; remote rows loaded window by window; column
  virtualization; streaming from `IAsyncEnumerable`.
- **MokaDockLayout.** A tree of rows, columns and tab groups with a savable `MokaDockState`; drag to dock with zone or
  compass indicators; floating windows that snap and maximize; auto-hide; header icons, close, maximize and menus;
  keyboard splitters and F6; panels opened from code; named presets; three narrow-screen modes; panels popped out into
  a browser window on Blazor Server; looks Classic, IDE, Cards, Minimal and Terminal with four tab styles.
- **Navigation.** `MokaNavEntry.Children`, so an entry can be a page and a group at once. A click on an open group's
  label while inside it collapses it (`CollapseOnRepeatClick`, on by default). A collapsed rail shows a parent's
  children in a flyout, and the group holding the current page opens itself.
- `MokaNotificationBell.Text` and an inline mode.

### Fixed
- Toasts are announced to screen readers, pause while hovered or focused, listen for clicks only with an `OnClick`,
  and give their action button a type.
- An open `MokaMenu` group is no longer cut off at 500 px, and the rail no longer claims a group is expanded while
  showing nothing.
- A transition token followed by a second easing made the whole declaration invalid, so `MokaAccordionItem`,
  `MokaPanel`, `MokaKnob`, `MokaGauge`, `MokaHoverCard`, `MokaRadioItem` and `MokaTreeSelect` never animated. They do.
- A segmented control's labels are never cut in its default wrapping track, in any browser.
- A sticky `MokaBannerHost` sits under a fixed app bar instead of sliding beneath it, and code with Windows line
  endings no longer shows a trailing space on every line.
- `WithDark` after `WithAccent` keeps the accent, and `WithHighContrast(false)` restores exactly what was there.
- The theme provider caches by value, so an equal new theme no longer recomputes its tokens.
- `MokaTable`'s reset raises `StateChanged` and saves; a default sort reaches the first server request.
- Six `MokaDockLayout` defects: overlapping panels on one side, `@bind-Size` not compiling, floating size and position
  never reported, unreachable splitters, options a trimmed WebAssembly app could lose, and every panel redrawing on
  each resize.

## [0.5.4] - 2026-11-14

### Added
- `Actions` on the fields with a one-line box (`MokaTextField`, `MokaPasswordField`, `MokaNumericField`,
  `MokaPhoneInput`, `MokaCurrencyInput`, `MokaColorInput`, `MokaDatePicker`, `MokaTimePicker`, `MokaSelect`,
  `MokaNativeSelect`, `MokaAutoComplete`, `MokaCascader`, `MokaCountrySelect`, `MokaEmojiPicker`, `MokaTagInput`) and on
  `MokaFieldWrapper`: content beside the box, in its row, such as a button that acts on the value. The label stays
  above and the helper line below, and on the new design a button there is as tall as the box. A button put next to a
  field in a row of its own lined up with the label, the helper or their middle, never with the box.
- `MokaFieldWrapper.HelperIdFor(inputId)`: the id of a field's helper or error line, for a control drawn apart from the
  field that should read it too.

### Fixed
- Every field's helper line, or its error line in its place, is tied to the control through `aria-describedby`, so a
  screen reader reads it with the field. An `aria-describedby` the app passes stays first, then the field's own. No
  field tied the line to its control before.
- A field with a label or helper text inside `MokaInputGroup` keeps its joined buttons in line with its box. The group
  lays its children out on three rows, labels, boxes and helper lines; before, a joined button stretched to the height
  of label, box and helper together.
- `MokaAvatar` initials are centred on their capitals in any font. The line box is trimmed to cap height and the
  baseline (`text-box`), so a font whose ascent outweighs its descent, such as Segoe UI, no longer sits the letters
  low: by 0.9 px on a 40 px avatar and 1.3 px on a 56 px one. In Inter, the default font, they were already centred and
  stay so. A browser without `text-box` keeps the old line box.
- A wait a component cuts short no longer throws: `MokaContextMenu`'s submenu delays, `MokaHoverCard`'s show and hide
  delays, the copied state of `MokaCopyButton`, `MokaCodeBlock` and `MokaColorPicker`, `MokaConfetti`'s burst and the
  Diagnostics theme inspector's notice waited on a cancelled `Task.Delay`, so moving the pointer across a menu raised a
  first-chance `TaskCanceledException` for every item it left early. Each waits on a timer from the registered
  `TimeProvider`, else the system clock, and is cut short by disposing it. Timings are unchanged. A failure in the
  context menu's delayed open now reaches the error boundary instead of being lost.

## [0.5.3] - 2026-11-13

### Fixed
- Reloading the page of a BlazorWebView app (MAUI, WPF, Windows Forms) no longer throws from component disposal. The
  WebView disposes the old page's components after the new page has loaded, so their JS calls reach a page that never
  had their modules and fail with "JS object instance with ID N does not exist". `MokaJsInterop.IsCircuitGone` now
  counts that answer as the browser side being gone, so `SafeInvokeVoidAsync`, `SafeDisposeAsync`, the base classes'
  `SafeJs*` methods and their disposal ignore it, for the library's components and for an app's own code using them.
  Any other script error still comes through.

## [0.5.2] - 2026-11-13

### Changed
- The packages build against ASP.NET Core 10.0.15 on .NET 10 and 9.0.23 on .NET 9 (were 10.0.14 and 9.0.22), and the
  `dotnet new` templates reference the same versions.

### Fixed
- Every package ships its XML documentation file beside the assembly, so IntelliSense and other tools show the
  library's summaries. The build set the option after the SDK had already decided there would be no documentation
  file.

## [0.5.1] - 2026-11-13

### Added
- `MokaSegmentedControl.StackBelow`: below a CSS length of the control's own width, a `FullWidth` control stacks its
  segments one per row with every label whole, so long labels read on a phone. Over that width it looks as it did,
  with `Wrap="false"` and with the default wrapping. CSS only.
- `MokaGauge.DisplaySize`: the size of `Display`'s text as any CSS length, so a small ring can hold a large grade. A
  64 px ring draws a letter 18 px tall by default and 28 px with `DisplaySize="1.75rem"`.
- `IMokaDialogService.ConfirmAsync(RenderFragment content, title, configure)`: a confirm whose body is markup, such as
  a lead line and a few facts in mono, with the same Cancel and Confirm footer, `OnConfirmAsync`, busy state and
  failure as the text confirm. It has a default body on the interface, so an implementation written before it still
  compiles and throws `NotSupportedException` when called.
- `MokaDialogActions`: placed in a component opened with `ShowComponentAsync`, its buttons go in the dialog's own
  footer, with the footer's divider, padding and look, instead of the body. They're the component's own markup and
  redraw with it, so a Save button can turn busy. Built on Blazor's sections; outside such a dialog it draws its
  content in place. A component dialog without one keeps its empty footer as before.

### Changed
- `MokaReveal` raises `OnLeave` when it's removed while its content is in view (with `Once` off), so every `OnEnter`
  has its `OnLeave` and what a tile loaded is released when a filter or `Virtualize` drops it. It runs once the render
  that removed the reveal has finished. A failure in that `OnLeave` counts as a failure in disposal, since the reveal
  has no error boundary left to report to; a JS call cut off by a closed circuit is ignored.

## [0.5.0] - 2026-11-13

### Added
- `MokaLightbox`: a full-screen viewer over a list of `MokaMediaItem`s, with `@bind-Open` and `@bind-Index`, arrows,
  Home and End. `LoadSource` reads full images on demand (the one on show, then its neighbours, `Preload`), and
  `ReleaseSource` frees what drops out of range, everything on close. A blurred thumbnail stands in until the full image
  arrives, a failed read shows an image-off icon, and `Facts` adds a slot for the item's name, date or size. Words come
  from `MokaMediaText`.
- `MokaMediaGallery`: `MinColumn` (columns that fill the row), `OnItemOpen` with `MokaMediaItemOpenArgs` (the item and
  its index), `FocusItemAsync`, `LoadSource`, `ReleaseSource`, `LightboxFacts` and `Text`, and tiles that show a
  skeleton while loading and an image-off icon when they fail. `MokaMediaItem` gains `Key`, `Loading` and `Failed`.
- Busy states: `Loading` with `LoadingText` on `MokaSplitButton`, `MokaFloatingActionButton`, `MokaTreeItem`,
  `MokaSwitch` and `MokaCheckbox` (on `MokaToggleBase`), and `MokaButton.LoadingText`. A busy switch or checkbox can't
  be flipped again, and a tree item shows a "Loading" row while its children arrive.
- `MokaDialog.OnKeyDown`, `Busy` and `InitialFocus` (`MokaDialogInitialFocus`). `MokaDialogOptions.OnConfirmAsync` and
  `FailedText`: a confirm that stays open with a busy Confirm button while its work runs, shows a failure inside the
  dialog for another try, and closes on success; Cancel cancels the work.
- `MokaPageHeader.SaidMono`.
- Opt-in variants from a design audit, each leaving today's look as the default: `MokaSelectionBar.Overflow`
  (`MokaSelectionBarOverflow.Menu` keeps one row and moves actions that don't fit into a More menu) with `MoreLabel`
  and the new `MokaSelectionAction`; `MokaContextMenu` and `MokaContextMenuHost` `ItemStyle` (`Quiet`) and `FocusRing`;
  `MokaList.RowStyle` (`Tree`, rows that match a tree's); `MokaKeyValue.Look` (`Columns`) and `Mono`; disabled button
  looks (`MokaDisabledButtonLook` Faded, Muted, Outline) through `MokaTheme.WithDisabledButtons` and
  `MokaButton.DisabledLook`.
- Opt-in style choices on the new design, each a no-op on `MokaTheme.Dark` and `Light` and today's look at its default:
  `WithElevation` (Shadow, Glow, Line: glow rings instead of drop shadows on what floats), `WithTextButtons` (Accent,
  Neutral), `WithNumberFont` (Title, Mono), `WithTitleSize` (Display, Compact), `WithCallouts` (Standard, Edge),
  `WithSwitches` (Standard, Tinted), `WithSettingsHeaders` (Standard, Tinted) and `MokaCurrentPlace.SolidInset`.
- `MokaTheme.Ember` and `EmberLight`: the near-black colors of `Matrix` with every choice above (glow depth, neutral
  text buttons, mono numbers, edge callouts, tight corners, compact Inter titles, an inset current place, a tinted
  switch and settings tile), each still changeable on top.
- `MokaAppearancePanel` rows for every new choice, the Ember palette, and the matching `MokaAppearance` fields and theme
  JSON and C# export keys. `MokaIcons.Status.Spinner` and the `.moka-spin` class.
- Context menus that redraw their owner: `IMokaContextMenuService.Show` and `ShowRadial` take an optional `IHandleEvent`
  owner, and `MokaContextMenu`, `MokaRadialMenu`, both triggers and `MokaRadialMenuRequest` have `Owner`. Items and a
  radial spec's `OnPick` run through it the way an `EventCallback` runs through its receiver, so the component that
  opened the menu redraws without `StateHasChanged`. Without one, nothing changes.
- `MokaContextMenuItem.Label` and `ColorValue`: a round swatch in the icon's place, or the icon drawn in that color. A
  menu holding a color and a checked item gives the check its own column.
- `MokaRelativeTime.TimeZone`.
- `MokaMediaGallery.TileCaption`: a caption row under each tile, beside the tile's button, so a control in it never
  opens the lightbox. `MokaLightbox.Actions`, `MokaMediaGallery.LightboxActions` and `MokaLightboxAction`, a round
  button or link in the lightbox's look, named by its tooltip, with `Busy`, in one top row with the close button.
- `MokaColumn.NoWrap`: a column's values stay on one line and end in an ellipsis once the column has a width, in the
  phone list too.
- `MokaGauge.Display` and `DisplayColor`: short text such as a letter grade, large in the theme's number font, with the
  value as a small line under it.
- `MokaDataListLook.Inline`: pairs on one line that wrap whole, the term a micro label and the value in mono.
- `MokaFileUpload.BrowseLook` (`MokaFileUploadBrowseLook.Button`): an outlined Browse button in the drop zone.
- `MokaReveal.OnEnter`, `OnLeave`, `RootMargin`, `Debounce` and `MokaRevealAnimation.None`. Reveals with the same
  threshold and margin share one IntersectionObserver, and .NET hears only crossings.
- `MokaSegmentedControl.MatchControlHeight`: on the new design, as tall as a text field or select of the same `Size`.
- `MokaBreadcrumb.Wrap`: false keeps a trail on one line, scrolled so the current page shows.
- `MokaGridBackground.FillContent`, `Justify` and `Align`: the content fills the background and places its children.
- `MokaEmptyState.TextWrap` and the enum `MokaTextWrap` (Normal, Pretty, Balance).
- `MokaAccountCard.HeadingDetail` (a mono second line under the menu's heading) and `HeadingContent`.
- `MokaTabs.IconOnly` (`MokaTabsIconOnly` Never, Narrow, Always) and `TooltipPosition`: tabs with icons show only the
  icon, always or below 30rem of the tabs' own width, named by a tooltip.
- `MokaAppShell.Framed`: above 720 px the main area is an inset panel with a border.
- `MokaLetterCase.Controls`: buttons, chips, tabs and card titles uppercase and spaced, while page titles, dialog titles
  and other headings stay as written with `Sentence`'s tight spacing, and big numbers stay tight. The tokens
  `--moka-card-title-case`, `--moka-card-title-tracking` and `--moka-chart-title-tracking` carry it; under `Sentence`
  and `Uppercase` they read the shared title tokens, so both look as before. The appearance panel's letter case row
  offers it.
- `MokaSegmentedControl.Wrap`: false keeps the segments on one row. Short labels keep their full width, the longer ones
  share what's left and end in an ellipsis, and each label's full text is in a `title`.

### Changed
- A busy `MokaButton` stays focusable: once interactive it uses `aria-disabled` and `aria-busy` instead of `disabled`,
  cancels the click (and a form's submit, by click or by Enter in a field), and announces `LoadingText`. The spinner
  takes the start icon's place, else the end icon's, else covers the label, so the button keeps its width. It is a
  `MokaIcon` at the icon's size, and the button's own spinner rules and keyframes are gone.
- Dialogs and the cheatsheet open with focus on their content or actions instead of the close button (WAI-ARIA dialog
  pattern); a service confirm starts on Cancel. `InitialFocus = FirstControl` brings back the old target. Inside any
  focus trap, a control that turns disabled while focused hands focus to the dialog and gets it back.
- `MokaMediaGallery`'s lightbox is a `MokaLightbox`: stepping no longer redraws the grid, the counter says "Image 3 of
  6", and Home and End are new keys. `MokaMediaItem.Src` is optional.
- `MokaSkeleton` moved to the Moka.Red.Primitives package; its namespace stays `Moka.Red.Feedback.Loading` and the type
  is forwarded.
- `MokaAppearanceRows` is a `long`, since it has more than 32 rows: code that casts it to `int` has to change.
  `MokaAppearancePalette.Presets` includes Ember, and `MokaSettingsForm` reads the cascaded theme.
- `MokaLightbox` takes its sizes, offsets, corners and times from tokens. It looks the same at the default tokens; on
  compact themes (`Crisp`, `WithDensity(Compact)`) its arrows, buttons and icons are smaller (34, 30.6 and 20.4 px
  against 40, 36 and 24).
- On the new design a `Look="Path"` breadcrumb's height follows `Size`, which it ignored before. `Md` keeps today's
  height.
- `MokaContextMenuTrigger` and `MokaRadialMenuTrigger` redraw themselves and their content after an item runs.
- `MokaTabs` draws its tabs through a template; the markup is the same unless `IconOnly` puts a tab in a tooltip, which
  then becomes the tab's parent element.

### Fixed
- `MokaDialog` with `ScrollBody` off: its one child now fills the body as documented.
- Links and buttons in a `MokaDonutChart`'s center can be clicked, and the center redraws when the page changes.
- An image placed directly in `MokaCard.Media` fills the card, and `MokaTable`'s `FooterContent` cells get the footer's
  padding. Both rules existed but never matched the app's own content.
- A gallery tile with no thumbnail drew an empty image, a failed thumbnail showed the browser's broken image, and the
  lightbox arrows sat off screen on phones.
- `MokaRelativeTime`'s tooltip and its date past `AbsoluteAfter` were written in the value's own offset, so a UTC value
  showed UTC. They now follow `TimeZone`, else a registered `TimeProvider`'s `LocalTimeZone`, else `TimeZoneInfo.Local`,
  as chart time axes do. On Blazor Server that last one is the server's zone: register a `TimeProvider` for the viewer's
  (relative-time.md has a snippet).
- `MokaReveal` watches again when `Threshold` or its other options change, clamps a threshold out of range, makes no
  .NET call for an element that starts out of view, and writes its duration and delay in the invariant culture.
- A `Look="Path"` breadcrumb whose last level was wider than its well lost that level's first letters to the scroll
  ("isbon trip"). The last level is now capped at the well's width and ends in an ellipsis, named by a tooltip, while
  earlier levels still scroll out behind the fade; a trail with `Wrap="false"` does the same with its current page.
- A placeholder too long for its field was cut mid-word. Every library input now ends it in an ellipsis, and a long
  value too while the field isn't focused; an app's own inputs are left alone.

## [0.4.4] - 2026-11-12

### Added
- Tooltip looks and styles. `MokaTheme.WithTooltips(MokaTooltipLook)` (Standard, Flat, Elevated, Glass, AccentTint,
  Contrast, Terminal, drawn like the popup looks), `WithTooltipArrows(bool)`, `WithTooltipMotion(MokaTooltipMotion)`
  (Fade, Slide, Grow, Instant) and `WithTooltipSize(MokaTooltipSize)` (Compact, Standard, Roomy), and per tooltip
  `Look`, `Arrow`, `Motion` and `Size`, which win over the theme. New design only, like every style choice. Every
  default is today's tooltip, and `WithComponentStyle` leaves tooltips alone.
- The arrow points at the trigger and follows the tooltip when the browser moves it for lack of room, through
  anchored container queries (Chromium 143 and later). Where anchor positioning works without them, no arrow is drawn
  rather than one that could point the wrong way.
- `MokaTooltip` rich content on both designs: `Title` (a bold line over the text, wrapping at 20rem), `Shortcut` (key
  caps), `Icon`, `Dot` (a status dot) and `Mono`. `Content` still wins over all of them.
- Chart tooltips and pin cards take the theme's tooltip look (colors, border, corners, shadow, blur, font) when it
  isn't Standard.
- `MokaAppearancePanel`: Tooltips, Tooltip arrows, Tooltip motion and Tooltip size rows, in
  `MokaAppearanceRows.Components` (now eleven rows) and `All`. `MokaAppearance` gains the four fields, and the theme
  JSON and C# export carry them.
- `MokaStateTimeline`, the "is it up" chart: a band per row along a shared clock, colored by state (up, degraded, down,
  maintenance and unknown, or an app's own `MokaTimelineState`s). Where spans overlap the more severe state wins,
  unknown time is hatched, a short outage never vanishes however long the window, and `ShowUptime` puts each row's
  uptime at its end. States carry their icons in the legend and the tooltip. Marks sit on a fixed time grid, so a
  live window that slides resends only what changed. Left and Right walk the spans of a row, Up and Down go to the
  span at the same time in the next row, Home and End to the row's ends, and a row not yet scrolled into view comes
  in. `MokaChartLegendItem.Icon` and `MokaChartPoint.RowKey` are new.
- `MokaHeatmap` is a chart like the others. A title, a tooltip of its own, the keyboard, a pin, a sync group,
  `OnPointClick` or `ActiveChanged`, toolbar controls, a state or the table view put it in the shared frame, where
  cells carry the chart's tooltip (the value first, `CellText` under it, unknown cells saying so), the arrow keys walk
  them by row and column (on a calendar Up and Down move a day, Left and Right a week), and the table lists every
  cell. With only today's parameters it draws exactly what it always has, and the chart look still only picks the
  ramp. In the frame a data change no longer resends every cell's title (562 KB against 1,076 KB for a 100 by 100
  grid and a year). `MokaChartPoint.Row` and `Column` say which cell.
- `MokaBarChart.Waterfall`: the first series as changes, each bar floating from the running total before it to the
  one after it, increases and decreases in the up and down colors (swapped by `UpIsGood`), hairlines joining the bars,
  signed values at the tips, and a table that names each bar Increase, Decrease or Total. `TotalsAt` draws totals
  from zero (a number there is a level, `NaN` adds up the running total), and `ShowTotal` with `TotalLabel` adds the
  end bar. Works in rows. Merging past `MaxColumns` sums the changes between totals and never merges a total, and the
  value axis is always nice, so the highest value has room on every look.
- Linked zoom: `SyncZoom` on a cartesian chart makes the charts of its `SyncGroup` that set it too zoom and pan
  together, when their x axes count alike (time with time, numbers with numbers, categories when the labels match).
  A gesture moves every linked chart in the browser, and each raises `RangeChanged` once when it's let go.
- `MokaLineChart` comparisons and trends. `MokaLineSeries.CompareTo` draws a series as a faint dashed comparison for
  another, with the change in the tooltip ("+12% vs Last week"). `Trend` (`MokaChartTrend.MovingAverage` or
  `Linear`) with `TrendWindow` (7) adds a dashed trend line per series. `MokaChartPoint.Comparison` and `Trend` carry
  them to `OnPointClick` and tooltip templates.
- A live line chart whose series grew or slid reads only the values that arrived, through the new `MokaMinMaxIndex`,
  and picks the same points a full rebuild would: a million points rebuild in about 2.6 ms, down from 11.9.
- `MokaMinMaxIndex`, `MokaChartStats.MovingAverage` and `LinearFit`, and `MokaLinearFit` in `Moka.Red.Core.Charts`.
  `MokaSparkline.Positions`, `PositionMin` and `PositionMax` place its values along x. `MokaChartLegendMark.Dash`.
  `MokaChartText.Increase`, `Decrease`, `Change`, `StepType`, `Versus`, `TrendOf`, `AverageOf`, `CellKeys`,
  `DayKeys`, `SpanKeys`, `Date`, `Row`, `Column` and `Detail`.

### Changed
- The range strip (`Zoom` with `Strip`) is drawn inside the plot and lines up with it, so a line chart with a strip
  has a plot about 18 px narrower, and a fixed `Height` is the plot's own again with the strip under it. On a time
  axis the strip's overview places each value at its time rather than evenly.

### Fixed
- `MokaLineChart` with `Live`: a series list that grows in place no longer slides as if the window had moved.
- `MokaAttribute`: on an attribute that is both dismissible and clickable or selectable, the remove button's tooltip
  sits under the button again. The attribute's hover and press darkening stands down while the remove button is
  pointed at or focused, since a filter on the attribute held the tooltip inside it, over the button and to its left.

## [0.4.3] - 2026-11-11

Bugs found in 0.4.2. Where a fix shows, it says so below.

### Added
- `Controlled` (default false) on `MokaToggleGroup`, `MokaSegmentedControl` and `MokaChip`: after raising its change
  callback the control shows what the parent passes back, so a refused change reverts. On the segmented control the
  refused radio is unchecked in the browser too.
- `MokaAvatar.ColorValue` fills an avatar with any CSS color or token, and `Color` now does too (it was ignored). The
  initials or icon on it are black or white, whichever reads better.
- Core: `@onmokacopied` (`MokaCopyEventArgs.Copied`) and `@onmokacopyask` in namespace `Moka.Red.Core.Clipboard`, and
  the `data-moka-copy`, `data-moka-copy-from` and `data-moka-copy-ask` attributes, so any element can copy inside its
  own click the way the library's copy buttons now do.
- `MokaCopyable.Secret` keeps a key shown masked out of the page: the button asks for the text at the click and
  isn't named after it.
- `MokaAttribute.DismissLabel` names the remove button when the content is markup the component can't read.
- `MokaAlert.Live` (`MokaAlertLive` Alert, Status, None) picks `role="alert"` (the default), `role="status"` or no role.
  A `role` the app passes still wins.

### Changed
- `MokaAvatar`: initials keep the same color in every process, on every platform and on both sides of a prerender
  (it came from `string.GetHashCode`, which changes at every restart). The colors now come from six calm label hues,
  each tint with its own readable ink, rather than the status colors with white text, on every theme including Dark
  and Light, so an app sees different avatar colors once. Initials take the avatar's own `color`, so a `Style` that
  sets one reaches them, and `MokaAccountCard`'s initials read on light themes.
- `MokaChip` markup follows what the chip does. A chip with nothing to click (no `OnClick`, no `SelectedChanged`) is a
  `span` with `moka-chip--static`: no tab stop, no hover or press. A clickable chip is a button as before, with
  `aria-pressed` when the parent passes `Selected` or `SelectedChanged`. A closable chip is a `span` holding its own
  button beside the remove button rather than a button inside a button, which a server-rendered page split apart.
  The remove button is a tab stop named "Remove {Text}". `Id`, `Class`, `Style` and other attributes go on the
  outermost element.
- `MokaAttribute` markup follows what it does, as `MokaChip`'s now does. A `Clickable` or `Selectable` attribute is a
  button, and a selectable one carries `aria-pressed`. A `Dismissible` one is a `span` with `moka-attr--dismissible`
  holding its own button (when it has one) beside the remove button, rather than a button inside a button. The remove
  button is a tab stop named "Remove {Label}", or by `DismissLabel`. `Id`, `Class`, `Style` and other attributes go on
  the outermost element.
- Copy buttons carry their text in the page as `data-moka-copy`, prerendered HTML included. A `MokaCopyButton` with
  `TextSource` asks .NET for the text at the click instead, and so does a `MokaCopyable` with `Secret`.
- Copy buttons have no .NET click handler any more. An app's bUnit test that clicks one raises `onmokacopied` (and
  `onmokacopyask` for a `TextSource`) instead; a click throws `MissingEventHandlerException`.
- `MokaThemeImportExport` says "Couldn't copy" and the diagnostics theme inspector shows a red note when the browser
  refuses a copy.

### Fixed
- Copying works on Safari, iOS and Firefox on Blazor Server. `MokaCopyButton` (and with it `MokaCopyable`,
  `MokaKeyValue`, `MokaDataList`, `MokaTerminal` and `MokaBreadcrumb`'s path copy), `MokaCodeBlock`,
  `MokaColorPicker`, `MokaThemeImportExport` and the diagnostics theme inspector now write to the clipboard in the
  browser inside the click, or the click Enter and Space raise, and .NET only hears the result. A copy that came a
  round trip after the click was refused by those browsers. The fallback for insecure origins keeps focus on the
  button.
- `MokaCodeBlock`: "Copied!" no longer redraws every line, and a long block no longer splits its code once per line.
- `MokaChip`: a selected chip on the new design shows its keyboard focus ring (the selected rule hid it).
- `MokaSearchInput`: the clear button drops a search still waiting on its debounce, so text typed just before a clear
  is no longer searched after the box is emptied. A waiting search reports the box as it is when its delay ends, and
  the debounce runs on a registered `TimeProvider` when there is one.
- `MokaSwitch`: the checkbox has `role="switch"`, so screen readers say on and off, and `Color` now tints the track when
  on and the focus ring. `MokaCheckbox`: `Color` now fills the checked or indeterminate box and tints the focus ring.
  Without `Color` both look as before.
- `MokaSkeleton`: Text lines take `Height`, the last of several lines is 70% of `Width` (it was always 70%), and the
  card takes `Width` and `Height`.
- `MokaSparkline`: a flat series sits against the bound that was set (on the floor at or below `Min`, at the top at or
  above `Max` alone) rather than halfway up. With no bound it stays in the middle.

## [0.4.2] - 2026-11-11

Gaps found while moving an app's UI onto the 0.4.1 charts. Every new option defaults to what 0.4.1 does.

### Added
- Charts: `OnPointClick`, `ActiveChanged`, `TooltipTemplate` and a Brush or Wheel `Zoom` now work on the Standard look
  too. A listener keeps the browser's titles and lets the pointer through to the marks, with a pointer cursor over a
  point that can be clicked; a template turns on the chart's own tooltip unless `Tooltip` is `Native`.
- `MokaChartAxis.MinTime`, `MaxTime`, `SuggestedMinTime` and `SuggestedMaxTime` pin a time axis (`Min` and `Max` read
  as Unix milliseconds on one), and `TooltipTimeFormat` and `Hour12` choose how a tooltip writes its time, apart from
  the ticks. A time axis never writes the same tick twice in a row. Core `MokaTimeTickOptions` gains `Formatter`,
  `Hour12` and `TooltipFormat`, and `MokaTimeTicks.WritesHour12` tells whether a format writes a 12-hour clock.
- `MokaBarChart` with `Times` stands each bar at its time, lined up with the ticks. `MokaBarSeries.Colors` gives each
  bar its own color while the series keeps its legend entry, slot and texture.
- Event and window annotations are named in column tooltips (bars, histogram, candles) and at a line's gaps.
- `Height`, the row charts' `MaxHeight` and `MokaSparkline.Height` take `calc()`, `var()`, `min()`, `max()` and
  `clamp()`, through the new `CssValues.IsLengthExpression`.
- `MokaHeatmap` grid layout: `CellSize` and `Fill` (cells share the whole width and stay square), `RowFigures` (a figure
  beside each row's name, such as a day's total), `MarkedRows`, `MarkedCells` (`MokaHeatmapCell`) and `ScalePlacement`
  (`MokaHeatmapScalePlacement` End, Start, Center, GridEnd).
- `MokaSankeyLink.Color` and `ColorValue` color one flow. `MokaChartPoint.ToKey` and `ToName` say which node a clicked
  flow reaches; a node's point leaves them null.
- `MokaMeter.ColorValue` fills the bar with any CSS color or token; warn and critical still win.
- `MokaCountrySelect.FlagTemplate`, `ItemTemplate` and `ValueTemplate` draw an app's own flag pictures in the rows, the
  field, the chips, the button shapes and the grid tiles.
- `MokaThemeProvider.LoadFlagFont` (default true): the flag font is its own stylesheet, `moka-flags.css`, linked whatever
  `LoadFonts` says, so an app that serves its own text fonts keeps the flags without declaring `@font-face`.
- `MokaDataListItem.Values` (`MokaDataListValue` with a note, copy text and copy label) for several values with a copy
  button each, `MokaDataListItem.Class`, and `MokaDataListItem.AlwaysShowHelp`.
- `MokaFileUpload.OnFilesAdded`, and `Files` with `FilesChanged` for `@bind-Files`, so an app can empty or set the list.

### Changed
- `Colors`, `HighlightSeries`, `Annotations`, `RangePresets` and `Percentiles` are compared by value on every chart, also
  with `DataVersion`, so a parent passing an equal new list each render no longer redraws the chart.
- On a chart with native tooltips the interaction surface no longer covers the marks, so a click no longer focuses the
  keyboard grid; interactive bars on a Native look keep their `title`.
- `MokaBarChart` with `Times`: `MokaChartPoint.X` is the time in Unix milliseconds and the table's first column is Time.
- `MokaHeatmap.CellText` is now `Func<int, int, double, string?>` and is asked for unknown cells too, with `double.NaN`;
  a null answer keeps the default text. A `CellText` that doesn't expect NaN will now write it.
- `MokaHeatmap` turned on its side: row names wrap inside their columns and no longer stick, so they never run into each
  other. An app that overrode `.moka-heatmap__row` to wrap can drop the override.
- `MokaMeter` is built of spans instead of divs, so it is valid inside a button. It looks exactly the same and keeps its
  classes; CSS that names `div.moka-meter` needs updating.
- `MokaFileUpload.OnFilesSelected` is raised only when the list changed: a pick whose every file was refused raises
  nothing (it used to repeat the previous list). Each list is a new array rather than a live view, and in a one-file look
  a replaced file raises `OnFileRemoved`. The order is `OnFileRemoved`, `FilesChanged`, `OnFilesAdded`, `OnFilesSelected`.
- `moka-fonts.css` no longer holds the flag face; every outermost provider links `moka-flags.css` as well.

### Fixed
- A second click on an upload's remove button raised `OnFileRemoved` twice.

## [0.4.1] - 2026-11-11

### Fixed
- The new charts no longer draw 0 px wide in a parent that sizes to its content, such as a centred flex box or the docs
  site's previews. A modern chart's root is a query container, which takes no width from its content; every modern
  chart root, the heatmap's grid and `.moka-meter-rows` now fill their container (`moka-fill-width`). Charts in a
  card or a block that already set their width look the same as in 0.4.0.

## [0.4.0] - 2026-11-11

### Added
- A chart system, built from every option on the chart board. Today's charts draw exactly as before until a new
  parameter, a look other than Standard or a chart theme choice asks for more; `MokaTheme.Dark` and `Light` keep their
  charts whatever is set.
- Chart theme choices on the new design, each with a `With` method, a property and a default that keeps today's charts:
  - `WithCharts(MokaChartLook)`: `Standard`, `Quiet` (hairlines, names at the line ends, a crosshair and the keyboard),
    `Dense` (monospace ticks on the right, a readout, shorter plots), `Soft` (fading areas, smooth curves, round ends)
    and `Bold` (thick lines and bars, values at the line ends). A chart's own `Look` wins.
  - `WithChartPalette(MokaChartPalette)`: `Standard` (the theme's roles in turn), `Reference` (eight hues checked to
    stay apart for color-blind readers on light and dark), `AccentFirst` (the accent, then the reference hues without
    the one nearest it, with an order checked per accent preset) and `Muted`.
  - `WithChartTexture(MokaChartTexture)` hatches each series at its own angle on screen. `WithChartPrint(MokaChartPrint)`
    keeps colors (`AsShown`), adds hatching (`Hatched`) or prints in ink alone (`Ink`), in print and under forced colors.
  - 27 `--moka-chart-*` tokens (eight series colors, up, down, muted, grid, axis, three bands, five sequential and five
    ordinal steps, zero), 271 tokens in all. On Dark and Light each reads an existing token.
  - Chart look, series color, tone and hatch classes in `moka.css`, and a Charts group in `MokaAppearancePanel`
    (`MokaAppearanceRows.Charts`, `ChartPalette`, `ChartTexture` and `ChartsGroup`, in `All`), whose texture row's value
    is `MokaChartTextureChoice`. The theme export writes and reads the four choices.
- `MokaChartBase`, which every chart derives from: `Title`, `Subtitle`, `TitleContent`, `Actions`, `Look`, `Colors`,
  `Texture`, `Legend`, `LegendKey`, `LegendActions`, `HiddenSeries`, `Highlight`, `HighlightSeries`, `Tooltip`,
  `TooltipTemplate`, `Pinnable`, `Keyboard`, `SyncGroup`, `OnPointClick`, `ActiveChanged`, `Controls`,
  `ToolbarControl`, `View`, `State`, `EmptyContent`, `ErrorContent`, `ErrorText`, `OnRetry`, `Text` (`MokaChartText`,
  every word a chart writes, from the toolbar and table headings to the legend's group name; only a chart's name in its
  default accessible label stays English unless `Label` is set), `DataVersion` and `ExportName`. A chart compares what
  it is given with what it drew and renders only when something differs, so a parent that renders every second with the
  same data costs it nothing.
- `MokaChartPoint`, what `OnPointClick` and `ActiveChanged` carry, with `X` (a scatter point's x, a time in Unix
  milliseconds, or a category's index) and `Size` (a bubble's).
- Values in tooltips, the table view and labels printed on bars are written at their own precision, so 26.4 GB never
  reads 26 GB because the ticks step by 10 GB, while ticks share the decimals of their step ("1.080" between "1.076" and
  "1.084").
- The chart frame around every new chart: a header with the live chip, a toolbar that folds into one row and can be
  rebuilt control by control (`ToolbarControl`), the legend on top, at the right, at the bottom or in the title row (and
  none for a single series, which the title names, unless `Legend` is set), loading, empty and error states, a table
  view of the values, export as PNG, SVG or CSV (`ExportAsync`, public, with CSV streamed), and a range strip with
  presets on charts that zoom along x.
- `MokaChartLegend`, the legend charts draw, also usable on its own for a row of toggles over a dashboard: entries hide,
  isolate (double click, Alt click or Alt+Enter, and the same again to bring the rest back) and highlight, Show all, and
  a "+N" fold past `FoldAbove` entries. `MoreLabel`, `LessLabel` and its group name default from `Text`.
- Chart interaction: crosshair, nearest, column and readout tooltips, a keyboard grid with one tab stop, pins that show
  the change since the pin, sync groups that share a crosshair across charts, brush and wheel zoom, and a live chart that
  holds still while someone points at it (`PauseWhilePointing`). Pointer movement stays in the browser: .NET hears only
  when the point under the pointer changes, one call at a time.
- Chart axes on every cartesian chart: labels that don't fit stagger, rotate, wrap, cut, thin or scroll by the axis's own
  width with no script, and a long category axis is thinned to what can show before it is laid out (a million labelled
  categories in a quarter of a second); time, log and unit axes (`MokaChartAxis`, with `IncludeZero` for whether it
  reaches zero, and `MokaChartUnit` with bytes, bits per second, milliseconds, seconds, percent and compact numbers);
  grid styles; ticks inside the plot or on the right; one plot height cap from `Size` (Xs 6, Sm 9, Md 14, Lg 19 rem),
  which `--moka-chart-plot-max` overrides; rows that virtualize past 200; and annotations: thresholds, target bands, event markers and windows (`MokaChartThreshold`,
  `MokaChartBand`, `MokaChartEvent`, `MokaChartWindow`, `TargetLow`, `TargetHigh`).
- `MokaLineChart`: stacked areas, range bands (`MokaLineSeries.Low` and `High`), step and smooth lines (`Curve`), slope
  charts, emphasis (`Highlight`), small multiples (`Split`, `SplitColumns`), series indexed to a common start
  (`IndexTo`), names or values at the line ends (`DirectLabels`), point and area looks (`Points`, `Area`), breaks at
  gaps longer than `BreakGapsOver`, and `PauseWhilePointing`. `MokaLineSeries` gains `Key`, `Slot`, `ColorValue`,
  `Low`, `High` and `Curve`. A line draws at most about twice the plot's width in points, keeping each pixel's lowest
  and highest value (`Downsample`: `MinMax`, `Lttb`, `None`), so a million points a series draw in about a quarter of a
  second.
- `MokaBarChart`: `Horizontal`, `Percent` (100% stacked), `Diverging` with `UpIsGood`, `PositiveText` and
  `NegativeText`, `Sort`, `ValueLabels` printed only where they fit, `BarEnds` (rounded or square), `MaxColumns` with
  `ColumnAggregate` for merging columns past it, `ShareText`, a tooltip per column with shares, and the keyboard on bars
  and rows. `MokaBarSeries` gains `Key`, `Slot` and `ColorValue`.
- `MokaHistogram`: raw values counted into buckets (Freedman-Diaconis width rounded to a unit step unless `BucketSize`
  is set), lines at `Percentiles`, up to `MaxBins`.
- `MokaCandlestickChart`: open, high, low and close per period (`MokaCandle`), hollow up and filled down, `ShowVolume`,
  `Gapless`, candles merged past one per three pixels, and `CandleText` for its words.
- `MokaDotPlot`: a dot per row for values that don't start at zero, with `Stems` for a lollipop and `Before` for a
  dumbbell, `UpIsGood` and `MarkWorse`.
- `MokaBoxPlot`: one row per group (`MokaBoxPlotGroup`, or a precomputed `Summary`), `Whiskers` (5th to 95th
  percentile, min and max, or Tukey), the values as faint dots up to `MaxPoints`, outliers always drawn.
- `MokaScatterChart`: dots placed by two measures (`MokaScatterSeries`, `MokaScatterPoint`), or bubbles whose area is a
  third, the tooltip on the nearest dot, log axes, zoom along x, and one dot per 2 px cell past 2,000 points a series.
- `MokaGanttChart`: one row per job (`MokaGanttRow`) on a shared clock, statuses (`MokaGanttStatus`) drawn with a color,
  an icon and a word, a line at now, and a legend that hides and isolates by status.
- `MokaFunnel`: steps in order (`MokaFunnelStep`) with the share that went on between them.
- `MokaTreemap`: a hierarchy as nested tiles (`MokaTreemapNode`), `Depth`, `MaxTiles` with the rest folded into Other,
  and `OnNodeClick`.
- `MokaSankey`: flows from sources to destinations (`MokaSankeyLink`, `MokaSankeyNode`), with repeated flows merged,
  cycles dropped and the rest folded into Other past `MaxNodesPerSide`.
- `MokaDonutChart.Shape` (`MokaDonutShape`: `Ring`, `Bar`, `Waffle`), `ShowShares`, ring looks, and the frame,
  tooltips and keyboard of the other charts. A ring's or waffle's own share list is its legend, and hides and highlights
  segments like one. `MokaDonutSegment` gains `Key`, `Slot` and `ColorValue`.
- `MokaHeatmap.Layout = MokaHeatmapLayout.Grid`: any rows by columns (`GridValues`, `RowLabels`, `ColumnLabels`,
  `CellText`, `MaxGridValue`), turned on its side when narrow, with `HourByWeekday`, `WeekdayNames` and `HourNames` for
  the common case. `Ramp` (`MokaHeatmapRamp`: `Accent`, `Steps`, five steps), `ShowScale` with `LessText` and
  `MoreText`, and `Look`. The calendar draws as before.
- `MokaSparkline.Muted`: a muted line with the newest values in color and a ringed last point.
- `MokaStat.Spark` and `SparkLabel` draw a sparkline under the value; `UpIsGood` with `BetterText` and `WorseText`
  colors the trend by whether it is good.
- `MokaMeter.Target` turns a meter into a bullet chart (bands from `Segments`, a target tick, `TargetText`);
  `Layout = MokaMeterLayout.Row` lines a list of meters up in label, track and figure columns inside `.moka-meter-rows`;
  `WarnAt` and `CriticalAt` with `WarnText` and `CriticalText` say what a high value means; `Figure` replaces the
  printed value.
- `MokaRangeBar`: `TrackContent` (drawn inside the track, such as a sparkline of what the range picks from),
  `LargeStep`, `MoveRange` (drag the whole range) and `TrackHeight`.
- Chart math in `Moka.Red.Core.Charts`, public for an app's own drawing: `MokaNiceScale` and `MokaLogScale`
  (`MokaScale`, `MokaScaleOptions`), `MokaTimeTicks`, `MokaChartUnit`, `MokaDownsampler` (MinMax, LTTB, window, grid
  dedupe, buckets with `MokaChartAggregate`), `MokaMinMaxStream`, `MokaSeriesRuns` and `MokaChartStats` (quantiles,
  histogram, box summary). Nice steps are 1, 2, 2.5, 4, 5 and 10 times a power of ten.
- `MokaIcons.Content.Triangle` and `Circle`, from Lucide 1.62.0, for chart event markers.

### Changed
- `MokaSparkline` moved to `Moka.Red.Primitives`, under the namespace it always had (`Moka.Red.Data.Chart`) and
  type-forwarded from `Moka.Red.Data`, so `MokaStat` can draw one. Past 480 values it draws the lowest and highest
  value of 240 buckets.
- The classic `MokaLineChart` draws the lowest and highest value of 800 buckets for a series past 4,000 values, where it
  drew every value.
- `MokaBarChart` and the classic `MokaDonutChart` skip a render when a parent renders with the same parameters, as
  `MokaLineChart` already did. A list changed in place still counts as changed.
- `MokaLineChart`, `MokaBarChart` and `MokaDonutChart` take `Label`, `Height`, `ShowLegend`, `Formatter` and
  `EmptyText` from `MokaChartBase` now, and `MokaCartesianChartBase` derives from it. Source compatible, but code built
  against 0.3.23 has to be rebuilt.

## [0.3.23] - 2026-11-11

### Fixed
- A component drawn by a renderer with no JavaScript behind it, such as a static renderer or the docs site's previews,
  no longer throws when it is disposed. `MokaStatusBar` asked its script, which never loaded, to unbind, and the module
  helpers on `MokaComponentBase` and `MokaInputBase` passed a module that never loaded straight to the call. This
  stopped every docs deploy from 0.3.15 on. The helpers now treat a missing module as no JavaScript, and the status bar
  unbinds only what it bound.
- The emoji grid in `MokaEmojiPanel` has the same space on its left and right. Its first column count was estimated from
  the panel's font size while the cells are sized from the page's root font size, so on some pages it drew one column
  too many and cut the last one off. It now counts again from a real cell. The columns share what's left of the width,
  and the scrollbar's room is kept on both edges.

## [0.3.22] - 2026-11-11

### Added
- `IconContent` on `MokaTreeItem`, `MokaListItem`, `MokaStat` and `MokaSettingsForm`: anything in the icon's place,
  such as an emoji, a small picture or a `MokaIdenticon`, in the icon's own box and spacing, so a tree or list of mixed
  items stays aligned. It wins over `Icon`, takes `IconColor` where the component has it, and is hidden from screen
  readers like the icon. The box is the new `.moka-icon-slot` utility in `moka.css`, sized by `--moka-icon-slot`:
  pictures and SVG fill it, and text is set at its size.
- `MokaGridBackground` looks, picked from a board:
  - Twelve patterns appended to `MokaGridPattern`: `GraphPaper` (a stronger line every `MajorEvery` cells, 5 by
    default), `Isometric`, `Triangles`, `Diamonds`, `Checker`, `Rows`, `Columns`, `Circuit`, `Topographic`, `Radar`,
    `CornerMarks`, `Grain`.
  - `Fade` (`MokaGridFade`: `Center`, `Bottom`, `Top`, `Frame`, `Spotlight`, `None`). Unset, `FadeEdges` decides as
    before. `Spotlight` follows the pointer through a small script that loads only for it and never calls .NET.
  - `Glow` (`MokaGridGlow`: `Center`, `Aurora`, `Corner`, `Beam`, `TwoTone`, `Horizon`). Unset, `Highlighted` decides
    as before.
  - `Motion` (`MokaGridMotion`: `None`, `Drift`, `Pulse`, `Sweep`), off under reduced motion.
  - `Tone` (`MokaGridTone`: `Accent`, `Neutral`, `AccentMajor`, `Text`). `PatternColor` still wins.
- Label colors: seventeen named hues (`MokaLabelColor`: sixteen and slate) for tags, folders and anything a person
  colors, as tokens that follow light and dark (`--moka-label-{hue}`, `-bg`, `-ink`; 51 tokens). Every ink reads at
  4.5:1 on its tint and every dot at 3:1 on the surfaces, on every preset.
  - `WithLabelTone(MokaLabelTone)`: `Vivid` (default), `Muted`, `Pastel`, with a row in `MokaAppearancePanel` and the
    theme export.
  - `MokaLabelColors`: the hues in order (`All`, `Standard` with twelve, `Distinct` with eight), their `var()`
    references, English names an app can replace, and `TryParse` for a stored key.
  - `Label` on `MokaTag` and `MokaChip` draws the hue's tint and ink, with a dot when there's no icon.
  - `Label` and `LabelMark` (`Icon`, `TintedIcon`, `Dot`) on `MokaListItem` and `MokaTreeItem` color the icon, or the
    `IconContent` slot, or put a dot before the name. `IconColor` still wins on the icon.
  - `Labels`, `SelectedLabel`, `LabelName` and `LabelDisabled` on `MokaColorSwatch` offer the hues by name.
- `MokaFileUpload` looks, picked from a board:
  - `Look` (`MokaFileUploadLook`): `CardList`, `Field` (a Browse button with the files as chips, sized like a text
    field), `Picture` (one image in a `PictureShape` frame, with `PictureSource` and `OnPictureRemoved`), `Gallery`,
    `Quiet` (one line under the fields), `Terminal`, `Slot` (one required document).
  - `DragLook` (`Glow`, `Tint`, `Marching`, `Lift`) for a file held over the zone, and `CheckWhileDragging`, which
    says before the drop whether the dragged files' types and count fit. Sizes are only known after the drop.
  - `ListLook` (`Rows`, `Progress`, `Chips`, `Thumbnails`) for the picked files. `Status` reports each file's upload
    (`MokaUploadStatus`: `Waiting`, `Uploading` with a percent, `Done`, `Failed`) and `OnRetry` shows Retry.
  - `Previews` shows picked images through object URLs made in the browser, so no file reaches .NET; `PreviewSource`
    lets the app give its own. `Text` (`MokaFileUploadText`) holds every word.
- `MokaDropOverlay.Look` (`MokaDropOverlayLook`): `Card`, `Frame`, `Corner`, `Wash`, `Banner`, with the dragged file
  count where the browser gives it and `Destination` for "Drop 3 files to Q3 plans".
- Color inputs, picked from a board:
  - `MokaColorInput.Look` (`MokaColorInputLook`): `SwatchButton`, `Split` (swatch, hex and an eyedropper), `Chip`,
    `Palette` (eight `Presets` and Custom), `Terminal`. The looks that open a picker open it in the top layer, laid out
    by `PickerLayout` (`Compact` by default).
  - `MokaColorPicker.Layout` (`MokaColorPickerLayout`): `Tabbed`, `Wheel`, `Sliders`, `PaletteFirst`, `Compact`.
  - Opt-in extras on the picker, passed through from the input: `ShowContrast` (the WCAG ratio and level against the
    page or `ContrastBackground`), `ShowFormats` (HEX, RGB, HSL, OKLCH, copied in the chosen format), `ShowAlphaPreview`,
    `LabelledEyeDropper` (key I, hidden where the browser has no eyedropper), `ClearableRecentColors` with
    `RecentColors`, and `ShowThemeColors`, which sets a token such as `var(--moka-color-primary)` so the color follows
    the theme. A token value is now accepted by the previews, the swatches and validation.
- `MokaFileBrowser` views and styles, picked from a board:
  - `Views` offers more views in the toolbar: `Compact`, `Columns` (the folder above, this folder and a preview),
    `Gallery` (with `Thumbnail`) and `Cards`, appended to `MokaFileViewMode`.
  - `FolderTree` draws a tree of the folders the browser has opened. `GroupBy` (`Kind`, `Date`) puts the list under
    foldable headings with counts and sizes.
  - `RowStyle` (`MokaFileRowStyle`): `Zebra`, `Airy`, `Outlined`, `Terminal`, `Solid`.
  - `PreviewPane` with a `Preview` template, `SizeBars`, `TypeColors` (with `FileType` for an app's own types,
    `MokaFileType`), `FullStatus` and `PathField`, a typed path with folder suggestions.
- `MokaRadialMenu` shapes and looks, picked from a board, on the menu, the trigger, the host and the spec:
  - `Shape` (`MokaRadialShape`): `Pie`, `HalfRing`, `CornerFan`, `Compact`, `Labeled`, `Marking`, and `AdaptToEdges`
    to switch to a half ring or a corner fan near the window's edge.
  - `Look` (`MokaRadialLook`): `Glass`, `Solid`, `Outline`, `Terminal`, `Soft`. Unset, it follows the theme's popup
    look where the names match.
  - `ChoiceStyle` (`MokaRadialChoiceStyle`): `Ring`, `Replace` (the hub becomes Back, `BackText`), `Flyout`.
    `MokaRadialChoice` takes an optional `Icon`.

- `MokaDataList` options: `EmptyText`, `TermWidth` (Row), `Columns` with `MinColumn`, `OnItemContextMenu`, and on
  `MokaDataListItem` the init options `Icon`, `Help`, `Mono`, `Copyable` with `CopyText`, and `EndContent`.
  `CopyLabel`, `CopiedText` and `CopyFailedText` word the copy buttons.
- `MokaDataList` looks, picked from a board: `Look` (`MokaDataListLook`: `SettingsRows`, `InsetPanel`, `FactTiles`,
  `SpecSheet`, `Terminal`, which writes "not set" for an empty value), `TermStyle` (`Quiet`, `Micro`, `Strong`) and
  `CopyStyle` (`Always`, or `ClickValue`, which makes the value itself the copy button). `MokaDataListItem.Wide` takes
  a whole row in columns or tiles. The looks work on both designs.

- `MokaColorSwatch` options: `AriaLabel` names the group, `ShowNone` adds a "No color" swatch, `Groups`
  (`MokaSwatchGroup`) puts colors under headings in one group, `ShowPreview` turns off the chosen color's name, and
  `Text` (`MokaColorSwatchText`) words the buttons. `SwatchSize` is now `string?`, null giving the same 24 px.
- `MokaColorSwatch` looks, picked from a board: `Look` (`MokaSwatchLook`: `Ring`, `Tiles`, `Chips`, `Strip`, `Menu`,
  `Terminal`), `Mark` (`MokaSwatchMark`: `Check`, `Ring`, `RingAndCheck`, `ColorRing`, `Dot`, `Badge`), `CustomLook`
  (`Rainbow` and `Pill` open a panel in the top layer, `Hex` is an inline field), `NoneLook` (`Chip`, `Empty`,
  `Checkerboard`) and `EndContent`. `--moka-swatch-ring-gap` and `--moka-swatch-halo` can be set by an app.
- `MokaCountrySelect` (Forms), a country picker over `MokaSelect<string>` binding the ISO code, with the flag drawn by
  `MokaFlag`: `Shape` (`Dropdown`, `FlagButton`, `Grid`, `Prefix`), `RowContent`, `Order` (`SuggestedFirst` with
  `Suggested` and the browser's own country, `Alphabetical`, `ByRegion`), search by name, own name, code and dialing
  code, `Multiple` as flag chips, `FlagInField` and `TypeToJump`.
- `MokaCountries` and `MokaCountry` (Primitives, beside `MokaFlag`): 250 countries and territories with English and
  own names, dialing codes, world region and other names, built into the library so they work under WebAssembly's
  invariant globalization, and `MokaCountries.Search`, which ranks matches and says why each one matched.
- `MokaTextFold` (Core): accent- and apostrophe-blind matching, so "cote divoire" finds "Côte d'Ivoire".
- `MokaSelect` options: `SearchText`, `IgnoreAccents`, `SearchItems`, `SearchTag`, `PlaceholderTemplate`,
  `SearchPlaceholder`, `SearchLabel`, `BackspaceRemovesLast` and `TypeToJump` (letters pick on a closed select).
- `MokaPhoneInput.Country`: a flag and dialing code prefix from the same country list. Picking another country moves the
  number to its code; unset, the input is as before.
- `@onmokakeydown` (Core, `Moka.Red.Core.Keys`): a keydown whose `MokaKeyEventArgs` say who owns the press
  (`Owner`: `None`, `Field`, `Control`, `Modal`; `Owned`; `InModal`), for page-level shortcuts that should leave typing,
  a button's Space and everything inside an open dialog alone. Registered by the package's new JavaScript initializer,
  `Moka.Red.Core.lib.module.js`; an embedded trimmer descriptor keeps its arguments in trimmed WebAssembly apps.
- An emoji picker, picked from a board:
  - `MokaEmojiPanel` (Primitives): every emoji in Unicode 18.0, 1,923 with CLDR names and keywords and gemoji
    shortcodes, in a data file the browser fetches on first open (about 42 KB with Brotli). `MokaEmojiOptions` holds
    `Shape` (`Popover`, `Strip`, `Composer`, `List`), `Navigation` (`Tabs`, `Rail`, `Headings`, `SearchOnly`), skin
    tones, frequently used (kept by the app through `Recent`), search by name, keyword and shortcode, a preview strip
    and `MaxVersion`; emoji the system can't draw are hidden. The grid is drawn in the browser and .NET hears one call
    per pick.
  - `MokaEmojiPicker` (Forms): the panel as a form input bound to the chosen emoji.
  - `MokaReactions` (Primitives): reaction counts with quick picks and the panel behind "add".
  - `MokaEmojiTypeahead` (Feedback): ":" suggestions in a text field or area, through `MokaSlashMenu`, and `:tada:`
    converts as it's typed. `MokaSlashMenuItem.Glyph` shows an emoji in place of an icon.
  - `EmojiButton` on `MokaTextField` and `MokaTextArea` inserts at the caret, and `ShowEmoji` on `MokaChat` docks the
    panel in the composer.
  - The data is generated by `tools/Moka.Red.EmojiGen` from Unicode's emoji-test.txt and CLDR annotations (Unicode
    License v3) and gemoji (MIT); `moka-emoji.LICENSE.txt` ships beside it.
- `MokaHotkey.AllowInModal`, and in `moka-keys.js` the exports `keyOwner`, `inModal`, `modalIsOpen` and `isEditable`
  for an app's own scripts, with `unlessOwned` on a `preventKeys` rule.

### Fixed
- Hotkeys registered through `IMokaHotkeyService` no longer fire while a modal is open. A modal is drawn inside the
  page's markup, so its keys reached the page's shortcuts: with a dialog open, a page's `D` still duplicated what was
  selected behind it. A hotkey that belongs to the modal sets `AllowInModal`.
- `MokaColorInput`'s Palette look and `MokaColorPicker`'s palette, theme and recent rows are one radio group each,
  through `MokaColorSwatch`, where every color was a stop for Tab.
- Text boxes no longer lose letters typed quickly. Thirty-nine inputs across the library wrote their value with
  `value` and `@oninput`, so a render that landed while keys were on their way put an older value back ("datepicker"
  came back as "dicker"). They now bind with `@bind:get` and `@bind:set`, as the Blazor data binding docs ask, which
  tells Blazor what the browser holds. Text that doesn't parse yet, such as "1." in `MokaNumericField`, stays as
  typed, and a debounced field shows what was typed before it reports it. `MokaTable`'s search, filter and view name
  boxes keep their render-free listeners and never get the typed text back, so a slow load can't overwrite them.
- `MokaColorSwatch` is one radio group: one tab stop, arrows move the choice, and screen readers hear which color is
  chosen (every swatch was a button of its own). With `AllowClear`, Delete or Backspace clears, since a browser sends no
  click for Space on a checked radio. The check is black or white by the color's lightness, where white with difference
  blending drew grey on grey. Every swatch has a faint edge, so a color like the page still shows. `Columns` is the most
  per row and the grid wraps in a narrow container. `Disabled`, `Size` and `SizeValue` work, and a bare number in
  `SwatchSize` means pixels. A color listed twice is checked once. The custom color takes focus and gives it back,
  starts from the chosen color, gets a swatch of its own, and Escape cancels it without closing an enclosing dialog.
- `MokaCodeBlock` keeps blank lines. Each line is a grid item, and an empty one had no height.
- `MokaDataList`: long values and terms break instead of running out of the list; a `Row` value moves under its term
  when there's less than 8rem beside it; `Striped` pads every row, so the terms line up; `Dense` keeps the gap beside a
  `Row` term; pairs written as `ChildContent` take the list's styles (the `dd` kept the browser's indent); and a list
  nested in a value is no longer reached by the outer list's modifiers.

### Changed
- `MokaGridBackground` draws its image patterns as a mask over a colored layer, so a pattern color can be a token. On
  the new design `Dashed`, `Cross` and `Honeycomb` take `--moka-color-primary-border`; on `MokaTheme.Dark` and `Light`
  they keep the color they had. `CellSize` and `PatternOpacity` now default to "the pattern's own" (`0` and `NaN`),
  which is 40 and 0.7 for the six older patterns, as before.

## [0.3.21] - 2026-11-10

### Added
- Looks for toasts, notifications, popups, lists, dialogs and buttons, picked from a board. Each is a style choice on the
  theme beside the status bar look, `Standard` by default, with a `Look` parameter on the component that wins over it.
  `MokaTheme.Dark` and `Light` ignore them, as they ignore the other style choices.
  - Toasts: `WithToasts(MokaToastLook)` and `MokaToastHost.Look`: `ToneEdge`, `Tinted`, `IconTile`, `Snackbar`, `Pill`,
    `Terminal`. `WithToastStacking(MokaToastStacking)` and `MokaToastHost.Stacking`: `Pile` tucks older toasts behind
    the newest and fans them out on hover or focus.
  - Notifications: `WithNotifications(MokaNotificationLook)` and `Look` on `MokaNotificationCenter` and
    `MokaNotificationBell`: `Inbox`, `Cards`, `Compact`, `Grouped` (Today and Earlier, `TodayText`, `EarlierText`, by a
    registered `TimeProvider`), `Timeline`, `Terminal`. `NewCountText` words the header count.
  - Popups: `WithPopups(MokaPopupLook)`: `Flat`, `Elevated`, `Glass`, `AccentTint`, `Contrast`, `Terminal`, for every
    floating panel: dropdowns, context menus, popovers, hover cards, the slash menu, menu bar menus, the account card,
    tab menus, the date, time and color pickers, tag suggestions, the cascader, settings search and the table's column
    menu. `Look` on `MokaPopover`, `MokaDropdown`, `MokaHoverCard`, `MokaContextMenuHost` and `MokaContextMenu`. The
    theme reaches them through a class on the provider's root that sets `--moka-popup-*` variables, so no panel takes a
    cascading parameter.
  - Lists: `WithLists(MokaListLook)` and `Look` on `MokaSelect`, `MokaAutoComplete` and `MokaTreeSelect`: `Check`,
    `Solid`, `Attached`, `Radio`, `Compact`, `Terminal`. The box around the list follows the popup look.
  - Dialogs: `WithDialogs(MokaDialogLook)`, `MokaDialog.Look` and `MokaDialogOptions.Look`: `Bands`, `IconLead`,
    `Centered`, `Terminal`. `IconColor` on both tints the icon's tile, and a service confirm takes its button's color.
  - Buttons: `WithButtons(MokaButtonLook)` and `MokaButton.Look`: `Raised`, `Soft`, `Pill`, `Glow`, `Offset`,
    `Gradient`, `Ghost`. The outermost provider sets it for the page, through a class rather than a cascading
    parameter, since a page can hold hundreds of buttons. `Look="MokaButtonLook.Standard"` keeps one button plain.
  - `WithComponentStyle(MokaComponentStyle)` sets the six looks at once: `Standard`, `Soft` or `Terminal`.
  - `MokaAppearancePanel` has a Components group: a Component style row and a row per look, with picture cards, or
    segmented controls with `Compact`. Shown through `MokaAppearanceRows.Components` and `ComponentStyle`, both in
    `All`; `Default` and `Style` are unchanged. `MokaAppearance` has the seven fields and `WithComponentStyle`.
  - `MokaThemeSerializer` reads and writes the seven choices in JSON and the C# export. A theme saved before reads them as
    `Standard`.

### Fixed
- `MokaButton` no longer shrinks below its label in a flex row, where the label was cut off: a `MokaCard` footer with text
  beside two buttons showed "Open a vaul". Its overflow is `clip` rather than `hidden`, which clipped the same way but took
  away the button's minimum width in a flex row. A button given a width still ends its label with an ellipsis.
- `MokaDialog`'s actions and both `MokaWizard` button rows wrap when they're too narrow for their buttons, now that the
  buttons keep their width.

## [0.3.20] - 2026-11-10

### Added
- `IMokaFilePicker` (Core, `Moka.Red.Core.Files`) and `AddMokaFilePicker<TPicker>()`: an app can pick files itself in place
  of the browser's file dialog. `MokaFileUpload`, the Upload control of `MokaFileBrowser` and the image button of
  `MokaQRScanner` ask it when one is registered, or when one is passed to their new `FilePicker` parameter, which wins. The
  click that would open the browser's dialog is cancelled first, from the mouse or the keyboard. Picked files go through the
  same checks as the browser's, and `MokaQRScanner` streams the picked image to the browser to read it, up to 32 MB. An empty
  list or an `OperationCanceledException` is a cancel. A picker that fails reaches the error boundary, or `MokaFileBrowser`'s
  failure alert with a retry. Dropped files still arrive through the file inputs, and `MokaDropOverlay` cancels clicks on its
  layer while a picker is registered. In a MAUI app on Windows this keeps WebView2's file dialog, which can end the app
  (WebView2Feedback #5741), from ever opening, and the docs have a complete picker over MAUI's `FilePicker`. Without a picker
  nothing changes.

## [0.3.19] - 2026-11-09

### Added
- `MokaSelectionArea` (Primitives): box selection around any content. With `BoxSelect` on, a mouse press on empty space and
  a drag draw a rectangle, and `OnBoxSelect` reports what it touches as `MokaBoxSelectArgs`: the phase (started, changed,
  finished, cancelled), the mode from the keys held when it started (Shift adds, Ctrl or Cmd toggles), the keys of the drawn
  items, and with a `MokaBoxSelectGeometry` the range of items covered whether drawn or not, for virtualized lists.
  `Combine` applies the mode to the selection kept at the start. Reports go one at a time, at most once a frame and only
  when what is covered changes. The click after a drag is swallowed, Esc cancels, the box scrolls its container near the
  edges, and touch and pen keep scrolling. On by default, since a box is what it's for; `BoxSelect="false"` turns it off, and
  then it adds no markup and no listeners.
- `MokaFileBrowser.BoxSelect`: the same box over the list and the tiles, rows `Virtualize` hasn't drawn included, applied to
  the browser's own selection. `SelectedChanged` is raised once, on release.
- Core `moka-box-select.js`, the engine both share, and `.moka-box-select` in `moka.css`.
- `MokaMenuItem.ImageSource` and `MokaNavEntry.ImageSource`: a picture in place of the icon, such as a plugin's own, drawn as
  an `img` in the icon's box. The icon stays the fallback, shown when the picture fails to load or its address isn't one a
  picture can come from. The current item rings the picture, since it can't take the icon's color.
- `UrlValues.SafeImageSource`: keeps relative addresses, `http`, `https`, `blob` and image `data:` URIs, and drops anything
  else.

## [0.3.18] - 2026-11-08

### Added
- `MokaFileBrowser`: `ResizableColumns`, `ColumnWidths` / `ColumnWidthsChanged` and `MinColumnWidth` resize the columns after the
  name by dragging or from the keyboard, and the name takes what is left.
- `MokaFileBrowser`: `KeyScope` (`MokaFileKeyScope.List` or `Browser`) says where focus has to be for its keys. In `Browser` they
  never fire in a field or a control with keys of its own, and Enter and Space stay with a focused button or link.
- `MokaFileBrowser`: `FailureTitle` words the failure alert, `OnFailureChanged` says when it appears and closes, and
  `MokaFileFailure` carries `Folder` and `Title`.
- `MokaFileBrowser`: `HoldAsync` holds items for the next paste from code, `ConfirmDrop` asks before a drag moves items, and
  `ResetHistoryAsync` starts Back and Forward again.
- `MokaFileColumn.Align` lines a column up apart from its font. Null keeps today's alignment.
- `MokaTable.ShowHeader`: `false` leaves out the header row, for a table whose first row is ordinary data.

### Changed
- `MokaRadioItem.Hint` shows on a plain radio too, as a quiet line under its label. It used to show only with `Cards`.

### Fixed
- `MokaFileBrowser`: headings stay over their columns when the list scrolls, whatever the scrollbar's width.
- `MokaFileBrowser`: rows and tiles are keyed, so a refresh that inserts rows above a rename keeps what was typed.

## [0.3.17] - 2026-11-08

### Added
- `MokaThemeToggle.Look` (`Icon`, `Switch`, `Segmented`, `IconsAndWords`, `Chip`): the same toggle in five styles.
- `MokaThemeToggle.ShowSystem`, `Mode` and `ModeChanged`: a third state that follows the device. Every look works with two
  states and with three. `SystemModeLabel`, `LightText`, `DarkText`, `SystemText`, `GroupLabel` and `SwitchLabel` replace its
  words.
- `MokaAppearancePanel.ModeLook` draws the color mode row as any `MokaThemeToggle` look, `Compact` is a form for a popover or
  side sheet, and `ShowReset` and `Defaults` give a button that puts every choice back.
- `MokaAppearancePanel.OptionState`, with `MokaAppearanceOption` and `MokaAppearanceOptionState`: hide or grey out any single
  option in the panel.
- `MokaColorSwatch.ColorDisabled`: draw a color that can't be picked.
- `MokaFileBrowser` is configurable where it had one fixed behaviour. `Controls` and `Keys` flags say what it draws and which
  keys it takes; `IconOnlyActions` and a `ToolbarControl` slot draw or replace each control, the breadcrumb included.
- `MokaFileBrowser` slots `ToolbarStart`, `NameCell`, `Empty` and `FailureActions`.
- `MokaFileBrowser` options `@bind-Filter`, `ItemFilter`, `KeepListOnLoadFailure`, `ReselectOnReturn`, `FitWidths`, `ByteUnits`,
  `ByteFormatter`, `DragText` and `MokaFileView.FoldersFirst`, and events `OnOpenFiles`, `OnCopyUnavailable`, `OnHeldChanged`
  and `OnBusyChanged`.
- `MokaFileBrowser` members for a reference: `NavigateAsync`, `RevealAsync`, `Held`, `PasteAsync(folder)`, `ClearHeldAsync`,
  `ReportFailureAsync` and `IsBusy`.
- `MokaInlineEdit.SelectionEnd`: a `Func<string, int>` that says where the opening selection ends, for names `Stem` gets wrong
  such as `site.tar.gz`.
- `MokaToolbar.FieldMinWidth`: how narrow a text field gets in an `Expandable` bar before controls drop. Still 8rem by default.
- `MokaToolbar.MoreContent` and `MokaStatusBar.MoreContent`: replace the more button with your own content, which receives the
  number of things that didn't fit. The bar then never opens onto more rows.
- `MokaToolbar.OnDroppedCountChanged` and `MokaStatusBar.OnDroppedCountChanged`: hear that number whenever it changes.

### Changed
- `MokaAppearancePanel` groups its rows under Colors and Style headings, draws the status bar row as picture cards of real status
  bars, and draws density, corners and main button as small pictures.
- `MokaAppearanceRows.Default` now includes `StatusBar`.
- `MokaThemeToggle`'s icon button follows `Size`.
- `MokaColorMode` moved to `Moka.Red.Core` under the same namespace, forwarded from ThemeGen.
- `MokaIcons.Status.Shield`, `ShieldCheck`, `ShieldAlert` and `Content.Zap` use the Lucide 1.62.0 drawings. `ShieldOff` already did.
- `MokaFileView` has a new `FoldersFirst` parameter, on by default. Source compatible, but code built against 0.3.16 has to
  be rebuilt.
- After a delete in `MokaFileBrowser` the cursor stays in place and focus comes back.

### Fixed
- `MokaFileBrowser` shortcuts match their exact modifiers, so Ctrl+Shift+X and Ctrl+Shift+D no longer cut and duplicate, and
  Shift+Delete no longer deletes.
- `MokaFileBrowser` leaves Ctrl+C to the browser when page text is selected, and a click on the list clears that selection.
- A paste pressed while `MokaFileBrowser` is busy no longer drops what was cut.

## [0.3.16] - 2026-11-08

### Added
- `MokaBytes`: a byte count as text ("1.5 GB", "12 MB/s") with tabular digits, and the exact count on hover through
  `ShowTooltip`.
- `MokaRelativeTime`: a moment in words ("3 minutes ago", "in 2 hours") in a `<time>` element, with the full date on hover.
  Each one sets a single timer for when its own text next changes.
- `MokaByteFormat` in `Moka.Red.Core.Utilities` writes a byte count in a string. `MokaBytes` and `MokaJobProgress` share it.
- 276 more icons in `MokaIcons`, 355 in all, from the icons apps had drawn for themselves and Lucide 1.62.0 (ISC, license in
  the `Moka.Red.Icons` package).
- `MokaAppearancePanel` and `MokaAppearanceRow` in ThemeGen: a ready-made panel for choosing color mode, palette, accent and
  style. It takes and gives a `MokaAppearance` record that the app stores, and `ToThemes` turns that into a theme.
- `MokaFileBrowser<TItem>`: folders with history, selection, keyboard control, drag and drop, and list and tile views. Each
  action is an optional callback, and `Moka.Red.Data` now references Navigation and ContextMenu.
- `MokaInlineEdit`: text that becomes a field, with a pencil on hover, validation, async save and file name selection.
- `MokaJobList`: several running jobs or transfers at once, with cancel, retry, remove and clear finished. A failure says
  why and is announced, and a tick redraws only the rows that moved.
- `MokaToolbar.Expandable`, with `MoreLabel` and `LessLabel`, and `MokaToolbarGroup.Priority`. Controls that don't fit drop
  out whole, and a button opens the bar onto more rows with those same controls. Opt-in; other toolbars don't change.
- `MokaTabs.Overflow` (`Scroll` by default, or `Menu`) and `MoreLabel`. Tabs that don't fit go into a `+2` menu with their
  icons, counts and links, and the open tab always stays.

### Changed
- `MokaByteUnits` moved to Core, with the same namespace and a type forward from Feedback.
- `MokaStatusBar`'s fitting moved to a shared Core module, `moka-fit.js`, and it now re-measures when the theme changes, so a
  larger text size can't make its sides overlap.

### Fixed
- `MokaJobProgress`: a size that rounds up moves to the next unit, so 999,500 bytes reads "1 MB", not "1000 KB". Sizes now
  run up to exabytes, where a petabyte read "1000 TB".

## [0.3.15] - 2026-11-08

### Added
- `MokaStatusBarItem.Priority` says which items stay when the bar runs out of room. The lowest goes first.
- `MokaStatusBar.Expandable` shows a button with the number of items that didn't fit, which opens the bar onto more rows.
- Status bar looks: `MokaStatusBar.Look` with `Accent`, `Hairline`, `Floating`, `Chips`, `Segments` and `Terminal`, or
  `MokaTheme.WithStatusBar` for the whole app. `Standard` stays the default.

### Fixed
- `MokaStatusBar`'s two sides no longer overlap when they don't fit. Items that may shrink give way first, then whole items
  drop out, leaving the tab order and the accessibility tree. Bars that fit are unchanged.

## [0.3.14] - 2026-11-08

### Added
- `MokaRadioGroup.Cards` draws the options as picture cards, for a choice people judge by looking. `MinColumn` sets the
  narrowest a card gets before they wrap, and `MokaRadioItem.Preview` and `Hint` fill each card. It's the same native
  radio group, so the keyboard, `EditForm` and form posts work as before.
- `MokaIcons.Content.Scale`, a balance scale.
- `MokaGrid.MinColumn` takes a `var()` reference as well as a length, with or without a fallback, for a size that lives in
  a token. `CssValues.IsLengthOrVariable` is the check.

## [0.3.13] - 2026-11-08

### Added
- `MokaDiffViewer.OldStartLine` and `NewStartLine` number each side from a given line, for a viewer showing one hunk.
- `MokaTreeItem.EndContent` holds tags or controls at the end of the row. `IconColor` colors its icon, and `Draggable`,
  `OnDragStart`, `OnDragEnd` and `OnDrop` let rows be dragged and take drops, each row for itself.
- `MokaListItem.IconColor`.
- `MokaColorSwatch.AllowClear`: a click on the chosen swatch clears the selection.

### Changed
- `MokaPageHeader` stacks by its own width, below 30rem, rather than below a 720 px window. A header in a narrow panel
  now adapts, and one in a small desktop window keeps its row. `TitleInTopBar` still follows the window, as the app
  shell's top bar does.

### Fixed
- A `MokaTable` with `Bleed` in an `Inner` card overhung the card and lost the bottom of its last row, since it reached
  by the padding of a full card. It now takes the padding of the card it's in.
- A `MokaMeter` with `Segments` painted its filled part in the surface color. The filled part now shows the zones at
  full strength, and the rest of the track shows them faintly.
- A `MokaSelectionBar` on a phone ran off both sides of the screen, cutting off its count and squeezing its buttons. It
  now wraps and stays on screen.
- A wrapped `MokaCodeBlock` split ordinary words at the end of a line. It now breaks at spaces first, and inside only
  what can't fit.

## [0.3.12] - 2026-11-08

### Added
- `MokaSettingsLayout.Landing` shows a home page while no section is active. On a narrow layout it takes the place of
  the section list, so it's the first thing a phone sees.
- The class `moka-settings-full` makes any content take a whole row of a `MokaSettingsForm` drawn as cards, as
  `MokaSettingsGroup.Span="Full"` does for a group.

### Fixed
- A nested `MokaThemeProvider` took the window's height, so a theme preview in a small card overflowed it. Only the
  outermost provider fills the window now.
- `MokaLineChart` and `MokaBarChart` chose the x labels to keep by their index alone, and blank labels counted, so
  marks an app placed on purpose could need an enormously wide axis or be dropped. Blank labels now take no place on the
  axis, and each label shows once it fits beside the labels that outrank it, judged by the real length of each. Axes
  with every label filled in thin the same way, and one long label now costs only its neighbours.
- A tooltip on a point or bar whose label is blank no longer starts with a separator.

## [0.3.11] - 2026-11-08

### Added
- `MokaCard.Fill` fills its container, such as a grid cell, and scrolls its body inside it.
- `MokaStat.Visual` puts a sparkline or meter beside the value, and `MokaStat.Mono` draws the value in mono.
- `MokaLineChart` thins its x labels to the chart's width, always keeping the last, and `TooltipLabel` sets a tooltip's
  start apart from the axis label.
- `MokaBarChart.Height`, and the bar chart now fills its width as the line chart does.
- `MokaDonutChart.Formatter` for its tooltips and legend, and `Total`, which draws each segment as a share of a quota
  with the rest as track.
- `MokaJobProgress.ByteUnits` (`MokaByteUnits.Binary` counts in 1024 with KiB and MiB) and `ByteFormatter`.
- `MokaHeatmap.Unknown` marks days with no data apart from zero, with `UnknownText`.
- `MokaHeading.Micro`, a small uppercase heading for a group title that keeps its heading element.
- `MokaIdenticon.CurrentColor` draws the cells in the text color, so CSS sets them.
- `MokaSegment.Count` shows a number after the text, as in "On 3".
- `MokaTag.Mono`.
- `MokaLink.OnClick`: without `Href` it renders a button that reads as the link, for an inline text action.
- `MokaDrawer.AriaLabel` and `CloseLabel`.
- `MokaTable.TitleContent`, markup in the toolbar in place of the `Title` string.

### Changed
- A clickable `MokaCard`, or one with `Href`, is a plain element with a real button or link as its main action, which
  is the title or a hidden action named by the new `ActionLabel`. A click anywhere on the card still runs it, while
  switches, links and buttons inside the card work on their own. A button or link no longer wraps them, which was
  invalid. Styles or tests that selected `a.moka-card` or `.moka-card[role=button]` need `.moka-card-action`, and
  `OnClick` is no longer raised by clicks on controls inside the card.
- `MokaBarChart` is drawn as a stretched plot with HTML tick labels, so `.moka-barchart-svg` and its svg text ticks are
  gone.
- `MokaSparkline` draws its last point as a round dot that stays round when the chart is stretched, and its strokes no
  longer scale, so `StrokeWidth` is in screen pixels.
- On the new design a `MokaMeter`'s track is a visible grey, so it shows inside a stat tile.
- `MokaDrawer`'s animations follow the transition tokens, its close button is named "Close" and drawn in a muted color
  rather than at 60% opacity, and a drawer with a `Title` is named by it.

### Fixed
- `MokaHeading.Truncate` did nothing, because no stylesheet defined its class. It now cuts the heading off with an
  ellipsis.

## [0.3.10] - 2026-11-08

### Added
- `MokaSettingsSection.Icon` puts an icon before a row's label in `MokaSettingsLayout`'s list (the phone's list page
  too) and beside the section's name in search results. It's muted, takes the accent on the current row and the accent's
  ink on a solid one. A row without one leaves no gap.

## [0.3.9] - 2026-11-08

### Fixed
- `MokaDropOverlay` blurred the whole window behind it while files were dragged over, which without GPU compositing
  (some WebView2 setups, virtual machines, remote desktops) halved the frame rate whenever anything beneath redrew. The
  layer is now a stronger solid backdrop with no blur.

## [0.3.8] - 2026-11-08

### Fixed
- `MokaTabStrip` used without a `MokaTabContainer` drew empty close, pin and group buttons, because only the container
  passed it an icon provider. Without `IconProvider` the strip now uses the `MokaTabIconProvider` that `AddMokaTabs`
  registers, and the built-in icons when there is none.

### Added
- `MokaColorSwatch.ColorLabel` names a color, such as "Blue" for `#42a5f5`, for the swatch's accessible name, its
  tooltip and the text beside the chosen color. A color with no name is named by its value, as before. Each swatch
  reports whether it is the chosen one through `aria-pressed`.
- `MokaTheme.WithCurrentPlace(MokaCurrentPlace)`, a style choice for where you are in the app: the current page in
  `MokaAppShell`'s rail and side menu, the account card when one of its pages shows, and the current section of a
  `MokaSettingsLayout` list. `Ring`, the default, draws it as a selected row, as before. `Solid` fills it with the accent
  and a soft glow, in the accent's dark ink on the dark scheme. Rows picked in tables and lists keep `WithSelection`.
- `MokaAppShell.RailLabels` shows each screen's name under its icon on an 80 px rail. A name that doesn't fit is cut
  with an ellipsis, and the tag beside an item then shows only for a pill's reason or a cut name. `MokaMenu.RailLabels`
  is the same for any adaptive menu.
- `MokaNavEntry.Bottom` lists a screen, such as Settings, at the bottom of the shell's menu, under the list that scrolls.
- `MokaAccountCard` is drawn as the current place while one of its items is `Active`.
- `MokaSettingsForm.Appearance`: `Cards` draws the header and each group as a card of its own, the groups two to a row
  once the form is 46rem wide (a container query). `Icon` puts an accent tile before the title, `HeaderActions` puts
  controls at the end of the header, and `MokaSettingsGroup.Span="Full"` takes a whole row.
- `MokaTreeItem.HasChildren`. `true` draws the expand arrow before any children are loaded, so a tree can load them in
  `ExpandedChanged`; `false` draws neither the arrow nor the children. Unset, the arrow follows the child content as it
  did.

## [0.3.7] - 2026-11-07

### Fixed
- `MokaLineChart` letterboxed in a box wider than its 600 by 260 proportion allowed: a md chart wider than about 554 px
  drew at the height cap, centered between empty bands. The plot now stretches to fill the width. Tick labels are text
  beside and under it, in a column as wide as the longest label, lines and grid keep their width, and points and the
  latest-value dots are drawn so they stay round. Without a height the box is the size it always was.
- Enter in an `IMokaDialogService.PromptAsync` field confirms the prompt, as its confirm button does. The field is in a
  form of its own, so the browser submits it, and Enter while an IME is composing still goes to the IME.
- `MokaDropOverlay` lost the dropped files when it was disabled while `OnFiles` ran, such as during their upload: the
  render took its file input away, and the next file couldn't be read. The input now stays until `OnFiles` returns.
- `MokaSettingsLayout` and `MokaSettingsGroup` chose their columns by the window's width, so beside an app shell's rail
  a settings section was cramped and two-column groups overlapped. The layout becomes a list page below 45rem of its own
  width (a container query), and a group's column is never narrower than 16rem of the group's width.

### Added
- `MokaLineChart.Height`: a fixed height such as `"230px"`, whatever the width, for a dashboard card.
- `MokaStatusBar.Fixed`, default true. False lays the bar out where it is, as a row across its container, for a
  status row under a panel; fixed, it covered the app shell's account card.
- `moka-fill-main`, for the root of a page that fills `MokaAppShell`'s main area: the main column becomes as tall as the
  window under any fixed top bar, and the room kept under the page drops to the top padding plus a showing
  `MokaActionBar`. The theme also writes `--moka-main-padding-top` and `--moka-main-padding-bottom`, read from the
  `--moka-main-padding` shorthand, for a page that works out its own height.
- `MokaSearchInput.HideLabel`: keeps the `Label` as the input's name and hides it from sight, for a toolbar.

## [0.3.6] - 2026-11-07

### Added
- `MokaFlag` (Primitives): a country's flag from its two-letter code, drawn in the Twemoji Country Flags font so it
  looks the same on Windows as elsewhere, with a globe for a missing or unknown code. `GB-ENG`, `GB-SCT` and `GB-WLS`
  draw England, Scotland and Wales. `ShowTooltip` shows the name; `MokaFlag.ToEmoji` gives the emoji alone.
- The Twemoji Country Flags font ships in Core (`fonts/twemoji-country-flags.woff2`, 78 KB) and is declared in
  `moka-fonts.css` with the flag `unicode-range`, so a browser fetches it only once a flag is on screen. The artwork is
  Twemoji's, CC BY 4.0; the font is TalkJS's subset from country-flag-emoji-polyfill (MIT). The license and an
  attribution notice sit next to it.
- `MokaQRScanner` (Primitives): reads a QR code from the camera or from a picked image. Decoding happens in the
  browser, with its own `BarcodeDetector` where it reads QR codes and otherwise the bundled jsQR 1.4.0 (Apache-2.0,
  license included) in a worker, loaded the first time something is scanned. Frames never reach .NET. `Active` turns
  the camera on and off and follows a scan through `ActiveChanged`, `Accept` turns codes away without ending the scan,
  `Continuous` keeps going, and a denied, missing or busy camera says so and offers the image picker.
- `MokaDropOverlay` (Forms): a layer over the whole window that appears while files are dragged over it and takes
  the drop. `Accept`, `Multiple`, `MaxFiles` and `MaxFileSize` are checked in code, files that fail go to
  `OnRejected` with the reason, and its window listeners exist only while it's on the page and enabled.
- `MokaCodeEditor` (Forms): a text area for code or settings with line numbers, coloring from a `Highlighter` the app
  passes (`MokaCodeSpan`, `MokaCodeTokenKind`) and problems from `Diagnose` or `Diagnostics` (`MokaCodeDiagnostic`),
  underlined in place and listed below with a jump to each. On a static page it shows plain text and posts under the
  field's name.
- `MokaLineChart` draws a live window of samples: `Formatter` writes ticks, tooltips and the legend ("1.2 MiB/s"),
  `ShowCurrent` and `ShowPeak` put the latest values and the peak in the legend and its accessible name, `AutoScale`
  with `ScaleUnits` keeps ticks round in the unit shown, `SuggestedMax` keeps an idle chart flat, `Smooth` draws
  monotone curves, `ShowLastPoint` marks the latest values, `Live` slides the lines one step instead of jumping, and
  `EmptyText` fills an empty plot.
- `MokaIcons.Content.Globe`, `Camera` and `QrCode`.

### Changed
- `MokaLineChart` draws again only when a parameter differs from the last set, the series compared by value, so a
  parent rendering every second with the same window costs no render. A list changed in place still redraws.
- A long tick label moves `MokaLineChart`'s plot right to make room, where it used to run off the left edge.

## [0.3.5] - 2026-11-07

### Fixed
- `MokaAppShell` stopped the whole UI rendering under Trusted Types (`require-trusted-types-for 'script'`) in
  WebAssembly, and logged a CSP violation without them. It wrote its boot script into every render, and Blazor creates a
  script in markup by setting its text, a Trusted Types sink. Now only a static render (prerendering) writes it, with the
  `Nonce`; an interactive render writes no script. The rail attribute, `data-moka-rail`, is set on `<html>` rather than
  the shell's root, so the rail a prerendered page settled holds when Blazor replaces the shell going interactive. A
  style of your own that read `.moka-app-shell[data-moka-rail]` reads `[data-moka-rail] .moka-app-shell` now.
- `MokaReconnectModal` writes its `<script>` only in a static render, such as `App.razor`. In an interactive layout it
  imports the same module, rather than have Blazor set a script's `src`, which Trusted Types also block.
- `MokaSidebar`'s drawer on a phone faded its visibility in, so it was still hidden when it moved focus to its close
  button: focus stayed behind, and Escape and the Tab trap did nothing. It's visible the moment it opens, and still
  hides only once it has slid out.

### Changed
- A bUnit test that renders `MokaAppShell` or `MokaReconnectModal` has to call `SetRendererInfo`, since both now ask
  whether they render interactively.

## [0.3.2] - 2026-11-07

What an app needs to replace its own table with `MokaTable`. Every addition is opt-in: a table that sets none of
them renders as it did in 0.3.1.

### Added
- `MokaTable.ExpandTogglePosition`: `End` puts the detail toggle in a narrow last column, after the row actions, with no
  tooltip. Its chevron turns when the row is open, it carries `aria-expanded`, and it is named "Show more about" and the
  row's `ItemName`. On the phone list it sits at the far right. `SingleExpand` closes the open row when another opens.
- `MokaTable.ItemsName`, the rows in the plural ("devices"), for "50 of 312 devices", "Show all 312", "Select all
  devices shown", the bulk bar's name and the loading status.
- `MokaTable.ShowAtLeastAsync(rows)`: under `ShowMore`, draws at least that many rows, reading a list changed in place.
- `MokaColumn.SortDescendingFirst`, for rates, sizes and times, and `MokaTable.AllowUnsort`: off, a sorted column only
  flips. A `SortComparer` is used as given in both directions.
- `MokaTable.Label`, the `aria-label` of the `table` element.
- `MokaColumn.Class`, on every cell of the column, header, filter, skeleton and aggregate cells included, so a page can
  hide a column at some widths.
- `MokaTable.ToolbarInFrame`: with `Framed`, the toolbar, chips and chooser are the card's first rows.
- `MokaTable.FootContent`, a row of any markup under the rows, inside the frame. `FooterContent` stays `tfoot` rows.
- `MokaTable.MinWidth`: the table scrolls sideways inside itself below it. With `Responsive="false"` and no `MinWidth`
  or `Height`, the header (and the bulk bar) sticks to the page under a fixed app bar.
- `MokaTable.BulkClearIcon`: the bulk bar's Clear as a cross named "Clear the selection".

## [0.3.1] - 2026-11-07

### Fixed
- On the new design, a `MokaTag` in a flex row that shrinks its items, such as a status bar, broke into one letter per
  line. A long word in a narrow card still wraps.

## [0.3.0] - 2026-11-07

### Changed
- `Moka.Red.Navigation` now depends on `Moka.Red.Feedback`, since the breadcrumb's fold menu is a `MokaDropdown`. An
  app on the `Moka.Red` package sees no difference; one that references Navigation alone now gets Feedback with it.
- `MokaBreadcrumb.Separator` is `string?` and null by default: a slash on Dark and Light, a chevron on the new design.
  Setting it works as before.
- `MokaCopyButton` says "Couldn't copy" when the browser refuses, where it used to say nothing, so a person didn't
  know they'd paste whatever they copied last. `FailedText` changes the words.
- A `MokaBadge` with no child content renders a `span` rather than a `div`, so a count can sit inside a button.
- **A new default look.** `MokaThemeProvider` without a `Theme`, `AddMokaRed()` and the `dotnet new` templates now
  start on `MokaTheme.Default`: dark graphite, a red accent, soft corners, roomy controls, sentence case and
  Space Grotesk titles. An app that names `MokaTheme.Dark` or `MokaTheme.Light` keeps exactly the look it has.
  An app that names no theme gets the new one on upgrade, and its light partner is `MokaTheme.DefaultLight`.
- `MokaThemeProvider`'s `DarkTheme` and `LightTheme` default to `MokaTheme.Default` and `DefaultLight`.
- Every component has a look for the new design, drawn only under `.moka-gate`, so the original design's rules
  didn't change. `MokaTable`'s `Dense` does nothing on the new design: the theme's density decides row height.
- On the new design `MokaToolbar` and `MokaAppBar` wrap instead of cutting off what doesn't fit, a toolbar group's
  `Label` sits beside its items, and `MokaCommandBar`'s search box fits the bar at either height.
- **Breaking: `Theme` on `MokaComponentBase` and `MokaInputBase<TValue>` is now read-only and doesn't redraw on a
  change.** As a cascading parameter it made any layout render redraw every Moka component on the page. A
  subclass that computes from the theme in C# declares its own `[CascadingParameter] MokaTheme?`, and one under a
  bare `CascadingValue<MokaTheme>` rather than a `MokaThemeProvider` reads that too. CSS variables carry a theme
  to everything else.
- **Breaking: don't dispose what `GetJsModuleAsync` returns.** It imports once per path per circuit or page and
  components share it, where it used to be one import per component. A component can also use more than one path
  now: it used to get its first module back for any path.
- **Hovering sends nothing to .NET** in `MokaSelect`, `MokaCommandPalette` and `MokaCascader`, where one row was a
  render of the whole list (412 edits and 18 KB in a select of 200 options). An arrow key still carries on from the
  hovered row, and Enter still picks it. `MokaRating`, `MokaDateRangePicker`, `MokaSchedulePicker` and a
  `MokaContextMenu` with no submenus listen only while hover does something.
- `MokaInfiniteScroll` watches with an `IntersectionObserver`, so scrolling sends nothing to .NET, and `Threshold`
  takes any CSS length. `MokaKnob` and `MokaSwipeActions` listen for pointer moves only during a drag.
- `MokaIcon` no longer renders again with its parent when nothing about it changed.
- `MokaThemeProvider` links `moka.css` and `moka-fonts.css` through `@Assets`, so they're fingerprinted and can be
  cached for good where the app uses `MapStaticAssets`.
- **`MokaTable` sends far less on every render.** Cells have no focus or key handlers of their own, and one
  listener in the module replaces them. At 25 rows by 5 columns a render where nothing changed went from 317 edits
  and 12.4 KB on Blazor Server to 15 edits and 584 bytes, and focusing a cell or typing in the search or filter
  boxes no longer renders at all. Arrow keys, Home and End no longer call .NET to move.
- A key in a control inside a `MokaTable` `CellTemplate` now reaches handlers above the table, so Escape in a text
  box in a cell closes the dialog around the table. Keys used to stop at the template.
- Enter with Shift, Ctrl, Alt or Meta held no longer starts editing a `MokaTable` cell.
- `MokaDialogHost` and `MokaTabContainer` open a component type directly rather than through `DynamicComponent`,
  which the trimmer cannot follow. `MokaFormBuilderExport` uses source-generated JSON and writes the same text.
- **Apps on `MokaTheme.Dark` or `Light` now get Inter and JetBrains Mono.** Their font stacks always named
  them, but no files shipped, so a machine without them fell back to Segoe UI or Cascadia Code. Pass
  `LoadFonts="false"` to keep that.
- The built-in themes, palettes, typography and spacing are shared instances, so
  `Theme="MokaTheme.Dark"` in markup no longer regenerates every token on every parameter set.

### Added
- **`MokaReconnectModal`**, Blazor Server's reconnect screen in the theme's look, in place of the plain dialog Blazor
  draws. Each state in words, with Try again, Resume and Reload, on .NET 9 and 10. `MokaReconnectText` changes the
  words. The `dotnet new mokared-server` template includes it for Server and Auto.
- **`MokaVirtualList.ItemsProvider`** loads the items in view on demand, for a list too long to hold in memory, with
  `Placeholder` and `RefreshDataAsync()`. `Items` is no longer marked required, since one or the other is. The docs
  cover the browser's limit on how tall a list can be.
- `MokaSelect.ValueTemplate` draws the chosen item in the closed box of a single select, the way `ItemTemplate` draws
  it in the list, so an icon stays once it's picked.
- **Boot screen variants.** `MokaBootScreen.BootVariant` picks Mark (a plain mark, a thin line and one sentence, the
  default on the new design), Log (startup lines ticking in), Steps (a checklist beside the brand), Classic (the
  original look, still the default on Dark and Light), and three more in Classic's family: Terminal, Pulse and
  Horizon. `Steps` (`MokaBootStep`), `Progress`, and a failed state with `Error`, `OnRetry` and `ErrorContent` work in
  every variant, and a small embedded box draws any of them as a compact row. The pre-boot splash in `moka-boot.css`
  matches Mark now, in Red's colors and light from the OS, with the original kept as `moka-boot--matrix`.
- **A new breadcrumb on the new design**: chevrons, quiet links on bigger targets, and the current page as a pill
  (`ShowCurrent` leaves it out under a page title). `MaxItems` folds the middle into a "···" menu of the hidden
  levels (`MoreLabel`), `Fold` folds it on its own in a narrow box, `ItemMaxWidth` cuts long names, and under 240 px
  it becomes a back link to the parent. `Look="Path"` draws a mono path you can copy (`Root`, `Copyable`, `CopyText`,
  `MokaBreadcrumbItem.Segment`). `MokaBreadcrumbItem.IconOnly` shows just the icon, named by a tooltip. Dark and Light
  keep their breadcrumb.
- **A new slash menu on the new design.** Items group under their `Category` as headings, icons sit in tiles, and
  `MokaSlashMenuItem.Shortcut` shows what you could type instead as key caps. The lit row keeps its text color with
  only its icon in the accent, the key hints are a footer with words, and an empty state says what was typed
  (`EmptyText`, `EmptyHint`). Dark and Light keep the slash menu they had.
- **`MokaRadialMenu`**, round buttons around what was right-clicked with its name in the hub, opened by right click,
  Shift+F10 or a long press and answered by a click, a flick, the arrow keys or a digit. Buttons can be dangerous or
  good, carry a count, or open a short list of choices. `IMokaContextMenuService.ShowRadial` opens it, and the one
  `MokaContextMenuHost` draws it, so a layout needs nothing new. `MokaRadialMenuTrigger` wraps content like
  `MokaContextMenuTrigger` does.
- A `MokaAppBar` with `Fixed`, and `MokaAppShell`'s phone top bar, report their height as `--moka-appbar-space`, and
  `moka.css` makes it the page's `scroll-padding-top` (and a `MokaActionBar`'s `--moka-action-bar-space` its
  `scroll-padding-bottom`). A link to part of a page, and a page opened at one, lands below the bar. Your own sticky
  parts can use `top: var(--moka-appbar-space, 0px)`.
- **Board customizing on `MokaBentoGrid`.** Give it a `Board` of `MokaBoardCard`s and people can reorder cards by
  dragging a grip or with the arrow keys, size them Small, Wide or Full, hide them into a tray, and go back to the
  default. Every change raises `BoardChanged` with the new board, and the app stores it. `MokaBentoItem` gets `Card`,
  `Icon`, `Source` and an Open link (`Href`) for a card's head. A grid without `Board` works as before.
- **`MokaRangeBar`**, one track with a range you drag inside it, and colored labelled parts, ticks and pins along it.
  Its value is a `MokaRange`, so `@bind-Value` works in an `EditForm`, and `Start` and `End` bind on their own too.
  `Formatter` writes the flags, so an app can show addresses or times. `MokaRangeSlider` stays the plain two-thumb
  slider.
- **`MokaChainCheck`**, a row of steps along a chain (`MokaChainStep`, tones `Ok`, `Warn`, `Fail`, `Wait`, `Off`), with
  a line between them that's dashed where a step can't be judged yet, and below them what's wrong with a `Fix`. It shows
  where a chain breaks, where `MokaSteps` shows progress.
- **`MokaJobProgress`**, a long job in words: what it's doing, a percent, a bar in the accent (sliding when there's no
  number), and facts such as bytes of total, speed and time so far.
- **`MokaAppShell`**, the frame around every page: a side menu built from `MokaNavEntry` records in named groups,
  the main area, and below 1280 px an icon rail (`Rail`, `MokaRailChoice`, `[` to flip it, kept for the tab). Below
  720 px the menu is a drawer behind a 52 px top bar (`TopBarEnd`, `TopBarTitle`). `Brand`, `Status` and `Account`
  slots, with `MokaAccountCard` and its menu of `MokaAccountItem`s for the account.
- **`MokaSettingsForm`**, a section of settings with a real save flow: what's set now, an Unsaved tag, a sticky
  footer with Save and Put back, a question before leaving unsaved edits, a refusal under the fields, and deep links
  that scroll to a field, mark it and put the cursor in it, turning on "Show advanced" first when needed.
  `MokaSettingsGroup` groups fields (`Advanced` hides them behind the toggle), and `MokaSettingsLayout` is the page
  around them: a searchable list of sections (`MokaSettingsSection`, `MokaSettingsEntry`) that is its own page on a
  phone.
- **`MokaActionBar`**, a floating bar for something waiting on the person, with a countdown ring, a body for what
  it changes, and room for the buttons. It reports its height as `--moka-action-bar-space`, which a settings form's
  footer and the page's scroll padding keep clear of.
- **`MokaErrorBoundary`**, which shows a failure in the app's look, with Try again, Reload and the app's own
  `Links`, `Compact` for a part of a page, and `RecoverOnNavigation`.
- **`MokaPageTitle`, `MokaPageTitleHost` and `MokaTabPresence`.** Pages name themselves and the layout adds a prefix
  such as `(2)` to the tab's title. `MokaTabPresence` says when the tab has been out of sight for a while, so
  refreshes can rest. `AddMokaRed()` registers `IMokaPageTitleService` through `AddMokaPageTitles()`.
- **`MokaTable` additions.** `BulkActions`, a bar in the selected tint while rows are picked, naming them through
  `ItemName`. Shift-click picks a run. `ShowMore` in place of numbered pages. `Framed` and `Bleed`. `Loading` draws
  skeleton rows in the real columns, and `EmptyIcon`, `EmptyTitle`, `EmptyText` or `Empty` an empty state. A
  column chooser (`ShowColumnChooser`) with `Layout` and `LayoutChanged` (`MokaTableLayout`), saved views as chips
  (`Views`, `ActiveView`, `ViewPicked`, `ViewSaved`, `ViewForgotten`, `MokaTableView`), and `RefreshAsync()`, which
  keeps the rows on screen while new ones load. Below 720 px the rows become a list, placed by `MokaColumn.Phone`
  (`MokaColumnPhone`). `MokaColumn.Fixed` and `Mono`, and `ItemKey` for a row's identity.
- `MokaGauge.Word`, `WordColor` and `AutoScale`, which raises the scale to the next round number and draws a half
  dial with both ends of it.
- `MokaWizard.Rail`, the steps in a rail down the side and the buttons in a bar along the bottom, with `ShowSkip`,
  `OnSkip` and a progress count. `MokaWizardStep.Decided` says what a step settled, and `HasProblem` marks one.
- `MokaTerminal.Commands` draws commands as blocks with their state and Copy, Edit (`OnEdit`) and Run again
  (`OnRunAgain`). `Ansi` decodes colors and styles in the text. Output renders in chunks of 200 lines, so adding a
  line to a long log redraws only the last chunk.
- `MokaMenuItem.Match`, which lights a link from the address and follows the person as they move, as `NavLink`
  does: `All` for the page itself, `Prefix` for it and below, the query and fragment ignored.
- `MokaMenuItem.Pill` (`MokaNavPill`), a count with a meaning beside the text and on the icon in a rail.
  `MokaMenu.Adaptive` draws items for rows and rail alike. `MokaSidebar.Drawer` makes it a drawer at 720 px and under.
- `MokaCopyButton.TextSource`, which reads the text when clicked, for text too long to build on every render.
- `MokaIcons.Navigation.ChevronsUpDown`.
- **`MokaPageHeader`**, what a page starts with: `Title`, `Eyebrow` (`EyebrowHref` makes it a way back), `Said` for
  what is so right now, `Lead` for what the page is for, `Actions` and `Media`. It stacks below 720 px.
- **`MokaTabs`**, the plain tabs on a page, with a line under the one showing, or `Segmented`, or `Stretch`. Items
  are `MokaTabItem`, with a count, an icon and an address of their own. It follows the WAI-ARIA tabs pattern.
- **`MokaCopyable`**, a value with its copy button, for addresses and keys. The button stays faint in a table row
  or `.moka-quiet-copies` until the row is hovered, and is larger on a touch screen.
- **`MokaNativeSelect<TValue>`**, a real `<select>`, for a phone's own picker and for long lists. Bound to a field of
  a type that reads back from text (strings, numbers, enums, dates, `Guid`), it works on a page with no interactivity.
- `MokaBadge.Tone`: `Count`, `Limited`, `NeedsYou` and `Ready`, a count with a fixed meaning on every theme.
- `MokaTheme.WithDescriptions(bool)` shows or hides text saying what a thing is for, such as `MokaPageHeader.Lead`
  and anything with the `moka-about` class.
- `MokaCard.Inner` with `Live` and `Dashed`, `MokaPaper.Panel`, `MokaGrid.MinColumn`, `MokaAvatar.Tile`,
  `MokaTag.New`, `MokaLabel.Micro` and `MokaCaption.Micro`, `MokaButton.Quiet`, `MokaStat.Tile`.
- `MokaAlert.FixAction` and `MokaCallout.FixAction` for the button that fixes the problem, and `MokaAlert.Accent`.
- `MokaEmptyState.Compact`, `Framed` and `Live`.
- `MokaProgress.Thin` and `Segments`, several colored parts side by side (`MokaProgressSegment`).
- `Optional` on `MokaFieldWrapper` and the fields that use it. `Mono` and `Suffix` on `MokaTextField` and
  `MokaNumericField`, `Mono` on `MokaTextArea`, `StartIcon` on `MokaNumericField`.
- `MokaTimePicker.Typed`, which reads 21:30, 9:30 pm, 9.30p, 21h30, 2130, 930pm, 9 pm and 21.
- `MokaSparkline.Height`, `ColorValue`, `Min` and `Max`. A `double.NaN` is a gap in `MokaSparkline` and `MokaLineChart`.
- `--moka-heading-tracking` and `--moka-about-display`. `MokaThemeSerializer` carries `descriptions`.
- A new look for `MokaSkeleton` and `MokaEmptyState` on the new design: a 1.4 s shimmer, and an icon in a tile.
- **Colors and style are separate choices.** Colors: `MokaTheme.Red`, `Gate`, `Crisp` and `Matrix`, each with a
  `*Light` partner, or `WithSurfaces(MokaSurfaces)` and `WithAccent`. Style, under any of them:
  `WithDensity(MokaDensity)`, `WithTextSize(MokaTextSize)`, `WithCorners(MokaCorners)`,
  `WithMainButton(MokaMainButton)`, `WithLetterCase(MokaLetterCase)`, `WithTitleFont(MokaTitleFont)` and
  `WithSelection(MokaSelection)`. None of them do anything on `MokaTheme.Dark` or `Light`.
- `MokaAccent.Red`. `MokaPalette.Graphite`, `GraphiteLight`, `NearBlack` and `NearBlackLight`, held to the same
  contrast targets as the others.
- 22 tokens: `--moka-button-height`, `-sm`, `-lg`, `--moka-button-padding`, `-sm`, `--moka-input-padding`,
  `--moka-segment-height`, `--moka-cell-padding`, `--moka-pill-padding`, `--moka-selected-bar`,
  `--moka-focus-ring-error`, `--moka-button-primary-bg`, `-color`, `-border`, `-hover-bg`, `-hover-border`,
  `--moka-font-size-heading`, `-card-title`, `-dialog`, `-menu`, `-mono` and `--moka-font-weight-heading`.
  `--moka-height-toolbar`, `-toolbar-dense` and `-statusbar` now follow density, through `MokaSpacing.ToolbarHeight`,
  `ToolbarHeightDense` and `StatusBarHeight`.
- `CssValues.WithPixels`.
- Red, Crisp, Matrix and Original in `MokaThemePresets`, whose old Moka Light and Moka Dark are now Original Light
  and Original Dark. `MokaThemeSerializer` carries `surfaces`, `selection` and `mainButton`.
- **The Gate look's tokens.** `MokaTheme.Gate` and `MokaTheme.GateLight` bring blue-grey surfaces, solid borders
  and a blue accent.
- `MokaLook` and `MokaTheme.Look`. `WithDark` stays in the theme's look and colors.
- 55 tokens: five shades for each of success, warning, error and info (`--moka-color-success-bg`,
  `-ink`, `-text`, `-line` and so on), more surfaces, borders and text steps, the accent's selected shades,
  `--moka-font-family-display`, `--moka-font-size-xxs`, `-display` and `-root`,
  `--moka-control-case`, `-tracking`, `--moka-title-case`, `-tracking`, `--moka-radius-card`, `-popup`, and
  layout tokens such as `--moka-card-padding` and `--moka-control-height`.
- `MokaAccent`: six presets, and `FromHue` and `FromColor`, which find each shade by luminance so any hue
  meets the same contrast. `WithAccent(MokaAccent)`, and on Gate `WithAccent(string)` works this way too.
- `MokaTheme.WithHighContrast()` for the Gate look. `WithDensity` on Gate also swaps the layout tokens.
- **Fonts.** Inter, Space Grotesk and JetBrains Mono ship in `Moka.Red.Core` (225 KB of woff2, SIL OFL), and
  `MokaThemeProvider` links them through `moka-fonts.css`. `LoadFonts="false"` turns it off.
- Gate Light and Gate Dark in `MokaThemePresets`. `MokaThemeSerializer` carries `look` and `highContrast`.
- `RunDetached` on `MokaComponentBase` and `MokaInputBase<TValue>`, for work nothing can await.
- **Every package but Diagnostics is trimmable.** A Blazor WebAssembly app now trims what it does not use,
  which took the WASM sample's Moka.Red download from 611 KB to 95 KB on its home page and from 618 KB to 271 KB
  on a page using the table, dialogs and tabs (Brotli). A CI job drives a published, trimmed build in a browser.
- `MokaTableState.CancellationToken`, cancelled once the table has asked for something newer or gone away. Pass it
  on to whatever fetches the rows.

### Fixed
- **Forms posted nothing from a page with no interactivity.** No input had a `name`, so a sign-in form failed its own
  validation with every field typed in. `MokaTextField`, `MokaPasswordField`, `MokaTextArea`, `MokaNumericField`,
  `MokaPhoneInput`, `MokaCurrencyInput`, `MokaColorInput`, `MokaColorPicker`, `MokaCheckbox`, `MokaSwitch` and
  `MokaRadioGroup` now post under the field they're bound to, and `MokaSelect`, `MokaDatePicker`, `MokaTimePicker` and
  `MokaCascader` post their value in a hidden input, so a post doesn't blank it. Inputs on interactive server pages
  carry the `name` as well, as `InputText` does. New for custom inputs: `MokaInputBase.FieldName`,
  `MokaVisualInputBase.PostedValue` and `HiddenField`. The forms page lists what works on a static page.
- A retry right after a failed JS module import could get the same failed import back, under load, instead of trying
  again.
- The `dotnet new` layouts keep their sidebar and app bar in view while the page scrolls, and on the new design a
  `MokaSidebar` whose content overflows shows a thin scrollbar.
- `MokaBootScreen`: a WASM app on the new look jumped from the old splash to the new screen when Blazor took over;
  most screen readers never read the first status; full screen, Tab still reached the page underneath; and the bar
  stopped dead mid-track and left the track empty for part of each loop.
- **`MokaBreadcrumb` lost track of the current page.** A level added after the first render left the old last level
  bold and marked current, beside the new one, a level removed left a link with a "/" after it, and `MaxItems="1"`
  hid the current page. The "..." `MaxItems` left was dead, so the folded levels couldn't be reached; it is a "···"
  menu of them now, on every theme.
- **Floating panels showed behind other components or got cut off.** Popovers, dropdowns, hover cards, the
  notification panels, split button and theme switcher menus, menu bar menus, the table's column menu, and the select,
  suggestion and picker lists in Forms were positioned inside their trigger's wrapper, so a card or table that hides
  its overflow clipped them, and any later element with its own stacking context painted over them. They open in the
  browser's top layer now (the Popover API), placed against their trigger with CSS anchor positioning, or from the
  trigger's box where that isn't supported. While a panel is open the library sets its position, so app CSS can
  restyle it but not move it. `MokaSlashMenu` gets `Anchor` (usually its textarea) and `Placement` to do the same,
  taking the side of the editor with more room and no more than that room;
  without `Anchor` the app still places it. `MokaContextMenu` and its submenus, `MokaRadialMenu`, the tab strip's menu and
  `MokaAccountCard`'s menu open in the top layer too, so a transformed, filtered or contained ancestor no longer moves
  them and nothing paints over them.
- `MokaFadeIn`, `MokaSlideIn`, `MokaScaleIn` and `MokaStagger` let go of their animation when it ends, and
  `MokaReveal` drops its permanent `will-change`. A dialog, drawer or tooltip opened inside one was trapped in it,
  because a filling animation keeps acting as `will-change: transform`, which captures fixed descendants.
- The slash menu's lit row could sit out of sight below the list, and every row it was moved over made a round trip
  to .NET. The lit row scrolls into view now, hovering stays in the browser, and one row is lit at a time. On the new
  design its rows had 4 px of padding above and 10 px below, and so did `MokaDropdownItem`'s.
- On the new design, `MokaPanel`'s header had more padding below than above, and `MokaFormBuilder`'s palette and
  properties columns lost their side padding, because a two-value padding token was used where one value fits. A
  convention test now catches that in every stylesheet.
- `MokaContextMenu` could light two rows at once, one under the mouse and one from the keyboard. One row is lit now,
  a key carries on from the row under the mouse, and on the new design that row follows the accent.
- Scrolling past the end of a `MokaSidebar`'s body no longer goes on to scroll the page behind it.
- `MokaThemeEditor`'s sticky preview, `MokaSettingsLayout`'s side list and `MokaWizard`'s rail and progress bar stay
  below a sticky app bar instead of sliding under it.
- **`MokaSignaturePad` was blurry.** Its canvas kept a 600 px buffer that the browser stretched to the pad's width and
  the screen's density, and every live stroke was drawn over itself until its edges went jagged. The buffer now
  follows the displayed size in device pixels, refits on resize, zoom and a move to another monitor without losing
  the drawing, and strokes are smoothed and drawn once. `StrokeWidth` is really CSS pixels now. `Value` is a PNG at
  2 pixels per CSS pixel of the pad on every device, so an `<img>` showing it needs a width, or it shows at twice
  the pad's size.
- On the new design, the page heading drew a focus ring after each page change once a key had been pressed, because
  Blazor's `FocusOnNavigate` focuses it. A heading with `tabindex="-1"` gets no ring now.
- **`Breakpoints` on `MokaGrid` and `MokaFlexbox` did nothing** for any property the component also writes inline,
  which is nearly all of them: a grid asking for 5 columns at 1200 px stayed at 1, a flexbox stayed a column, and
  `Hidden` never hid. A breakpoint's values are now `!important`, so at its width one also beats `Style`. A page that
  has these set will change on upgrade, to what it asked for.
- **`MokaMenuBar` threw on every key.** It gave `moka-keys.js` key names where it reads rule objects, so no key was
  cancelled: the arrows also scrolled the page, and Enter and Space also clicked what they had just opened. A key
  held with Alt, Ctrl or Meta is left to the browser now, and doesn't move the bar or count as type-ahead. Choosing
  an item puts focus back on its menu, where it used to fall to the page.
- **A slow old `ServerData` answer could overwrite a newer one**, and the same in `MokaAutoComplete`'s `SearchFunc`.
  A replaced request's answer or failure is now ignored, and the loading state lasts until the latest one answers.
  A pick or a clear in `MokaAutoComplete` also stops a search waiting on its debounce.
- **A `MokaSignaturePad` drawing over 32 KB closed the Blazor Server connection.** It now arrives as a stream.
- **`MokaInfiniteScroll` never loaded more when an element around it did the scrolling**, which is how its own
  docs showed it. It now works whichever element scrolls, the page included. A first page too short to scroll also
  loaded nothing more, and now fills the space.
- `MokaDatePicker`, `MokaTimePicker`, `MokaColorPicker` and `MokaSelect` raised `ValueChanged` twice per change.
- `DebounceDelay` did nothing on `MokaTextArea`, `MokaNumericField`, `MokaPasswordField` and `MokaColorInput`.
  `MokaCurrencyInput` and `MokaPhoneInput` report on blur, so they have nothing to delay. With a delay set,
  `MokaTextField`'s clear button went stale until the parent rendered.
- `MokaKnob` stopped following a drag at its own edge, so one drag couldn't reach its full range, and a release
  outside it left the drag running. `MokaSwipeActions` left a drag running the same way.
- An arrow key scrolling a `MokaSelect`, `MokaCommandPalette` or `MokaCascader` list under a still mouse moved the
  highlight back to the mouse, and a stationary mouse showed a second highlight.
- `<ResourcePreloader />` in `mokared-server --Framework net9.0` built with a warning and rendered an unknown
  element.
- **`mokared-server --interactivity WebAssembly` and `Auto` couldn't boot WebAssembly**, because there was no client
  project. They now add `MyApp.Client/` inside the app's folder, with the routes, layout and pages, or only the
  counter with `--allInteractive false`. `cd MyApp && dotnet run` still works, and Server and None are unchanged.
- `launchSettings.json` from `mokared-server` was invalid JSON, so `dotnet run` could lose the Development
  environment and its static assets.
- `mokared-server` and `mokared-wasm` linked a `favicon.png` they never shipped, which logged a 404 on every load.
  They ship a `favicon.svg`.
- **A `MokaTable` whose `ServerData` threw on a search or filter could end the whole server process.** The
  debounce timer's callback was `async void`, so the exception was rethrown on the thread pool. It now reaches
  the error boundary.
- A consumer's handler that failed from a timer or a synchronous path now reaches the error boundary rather than
  vanishing: `MokaTextField.OnInput`, `MokaSearchInput.OnSearch`, `MokaAutoComplete.SearchFunc`, the carousels'
  `ActiveIndexChanged`, `MokaTypewriter.OnComplete`, and a `MokaCommandPalette` command run with Enter.
- `MokaColorPicker` raised `ValueChanged` twice per step of a drag.
- `MokaCountdown` no longer swallows an `ObjectDisposedException` thrown by its `OnComplete` handler.
- The WASM sample did not boot: `index.html`'s placeholders were served as written, so its script returned 404.
- `dotnet new mokared-wasm --Framework net9.0`, and `mokared-server --Framework net9.0` with WebAssembly
  interactivity, failed restore on a 10.0 package. The net10.0 templates' 10.0.12 packages, which carried a
  high-severity advisory, are 10.0.14. The WASM template fills in its preload link and import map on net10.0.

## [0.2.2] - 2026-11-04

### Changed
- Dependencies: ASP.NET Core Components 9.0.22 / 10.0.14 (the version the packages require, up from
  9.0.20 / 10.0.12), xunit.v3 4.0.2, xunit.runner.visualstudio 4.0.1, Microsoft.NET.Test.Sdk 18.11.0,
  bunit 2.13.3, Microsoft.Testing.Extensions.TrxReport 2.5.2, and the WebAssembly sample's packages 10.0.14.

## [0.2.1] - 2026-11-04

### Fixed
- **Closing a tab no longer logs errors from Moka.Red components.** When a Blazor Server circuit
  ends, Blazor disposes its components, and a JS call still on its way fails with
  `TaskCanceledException`. The components only expected `JSDisconnectedException`, so every closed
  or reloaded page with a dialog in it logged a pair of "Unhandled exception in circuit" errors from
  `MokaDialog`'s disposal (its module import, then its module disposal). Every component's teardown
  and its other JS calls now treat a disconnected circuit, a cancelled call and a disposed JS
  runtime alike. The ones that let the cancelled call through before: `MokaDialog`,
  `MokaBottomSheet`, `MokaCommandPalette`, the context menu and its trigger, the theme provider,
  the tab strip, the tab context menu, the browser tab storage, `MokaResizable`,
  `MokaImageCompare`, `MokaSortable`, `MokaReveal`, `MokaChat`, the color, date, date range, time
  and tree pickers, the segmented inputs, the theme import/export and the diagnostics overlay.
- **`MokaComponentBase` and `MokaInputBase` keep a lost circuit out of the logs.** A
  `DisposeAsyncCore`, a consumer's included, that fails only because the circuit has gone no longer
  surfaces as an unhandled error, and the cached JS module is disposed even when it throws. Any
  other exception still propagates.

### Added
- **`MokaJsInterop`** (`Moka.Red.Core.Base`): `IsCircuitGone(exception)` for a catch filter, and
  `SafeInvokeVoidAsync` and `SafeDisposeAsync` extensions on `IJSObjectReference?`, for components
  that manage their own JS modules.

## [0.2.0] - 2026-11-01

### Fixed
- **`MokaQRCode` drew codes that did not scan.** Two faults, either one fatal: the 15 format
  information bits were written in reverse order on both copies, so a reader could not learn the
  error correction level or the mask pattern, and the error correction block counts were wrong
  from version 5 up, which garbles the codeword interleave for everything but the smallest codes.
  The format bits are laid out least-significant first now, the block table matches the standard's
  for every version and level, and the encoder is proven by decoding: the tests round-trip every
  level across versions 1 to 40 through ZXing (a test-only dependency), payloads and all.
- **`MokaQRCode` grows to version 40.** It stopped at version 10 - 271 bytes at `Low`, too small
  for payloads like a Wi-Fi code with a long password or a vCard. Versions 11 to 40 lift the cap
  to 2953 bytes at `Low` (1273 at `High`), with the alignment patterns and codeword counts
  computed from the standard's formulas instead of transcribed tables. Give large payloads a
  proportionally larger `QRSize`, since the modules of a 177×177 code shrink as the data grows.

### Added
- **Dialog positions.** `MokaDialog` grows a `Position`: `Left` and `Right` are full-height panels
  that slide in from their edge, `Top` and `Bottom` full-width ones - the side sheet a settings
  pane or a filters panel wants, with everything a dialog already does (the focus trap, the scroll
  lock, stacking, the service). A side panel takes its width from the size presets or `Width`, a
  top or bottom one half the viewport unless `Height` says otherwise; the window-facing corners
  are square, the inner ones stay round; `FullScreen` wins over any edge; `Draggable` and
  `Resizable` stay centering-only, since an anchored panel has nowhere to be dragged to. The
  position is on `MokaDialogOptions` too, so a service confirm can be a panel. For a panel that is
  not modal at all, `MokaDrawer` with `Overlay="false"` remains the tool.
- **Dialog backdrop effects.** `Backdrop` picks what sits between the dialog and the page:
  `Default` (the dimmed page with the standard blur, as before), `Dim` (no blur), `Frosted` (a
  lighter dim with a strong blur - the frosted-glass look), `Dark` (a heavier dim), and `None`
  (nothing painted at all; the backdrop still catches clicks, so the dialog stays modal). Three
  new tokens back them - `--moka-color-backdrop-strong`, `--moka-color-backdrop-frosted` and
  `--moka-backdrop-blur-strong` - in `moka.css` and `MokaTheme.ToCssVariables()` both, so the
  effects follow the theme like the base backdrop does.
- **The exit animation.** Closing a dialog plays a short exit now instead of blinking off: the
  centered box fades down, an edge panel slides back to its edge, the backdrop fades with it. The
  close itself is decided the moment it starts - the focus trap, the scroll lock, `OpenChanged`
  and `OnClose` have all gone by then - and a new `OnExited` fires once the dialog is really gone.
  `MokaDialogHost` keeps a service dialog mounted while its exit plays, so confirm and prompt
  dialogs animate out too, and a reopen mid-exit cancels the removal and plays the entrance again.
- **A responsive dialog.** Under 640px the size presets give way to the viewport (`Small`,
  `Medium` and `Large` go full width, side panels full width, top and bottom panels capped at
  90vh), the wrapper's padding shrinks, and heights are measured in `dvh` where the browser knows
  it, so a dialog fits whatever chrome a phone is showing.
- **The chart family** (`Moka.Red.Data.Chart`): `MokaSparkline`, `MokaLineChart`, `MokaBarChart`
  and `MokaDonutChart`. Pure SVG, token-themed, no charting dependency: grid lines, tick labels,
  native tooltips, legends, grouped or stacked bars, an area under the line or a filled donut
  ring, and a palette that rotates the theme's semantic colors when a series does not name one.
- **`MokaHeatmap`** (`Moka.Red.Data.Heatmap`): the calendar heatmap, one square per day colored
  by how much happened - weeks across, Monday to Sunday, month and weekday names from the
  culture, the scale pinned or read from the data, native tooltips on every cell.
- **`MokaCascader`** (`Moka.Red.Forms.Cascader`): a drill-down selector over a tree of options -
  province/city/district, category trees, folder choosers. Each choice opens the column of its
  children, the value is the whole path (two-way bindable), the trigger shows it as a breadcrumb,
  and the keyboard walks the columns (arrows within, right into children, left back out). A value
  set from code opens drilled down to it; `ChangeOnSelect` chooses a parent without waiting for a
  leaf.
- **`MokaImageCompare`** (`Moka.Red.Primitives.ImageCompare`): two images over each other with a
  draggable divider between them, before and after. The drag runs in the browser (no re-render
  per move, the position reported once at the end), the divider is a slider for the keyboard, and
  the split can run top-to-bottom or left-to-right.

## [0.1.22] - 2026-11-01

### Fixed
- **A JS interop report could end the render it reported for.** `MokaComponentBase`'s optional observer was looked up
  in a `try` that caught only `ObjectDisposedException`, so a component whose JS call finished while its scope was
  being torn down — a circuit ending under the render the call belongs to — threw past it, taking an `OnAfterRender`
  chain and the app with it; an app's start-up crash traced to exactly this. The lookup and the observer's
  callback are both guarded now: a report never breaks the component it reports for.
- **Every MokaCountdown test failed on the day the clocks changed** (1 November in their time zone): targets were
  built with wall-clock arithmetic, so "three hours from now" was four hours of remaining time across a fall-back.
  The targets are built on the instant and handed over in local time, DST-proof all year.

### Changed
- **`MokaSelect`'s dropdown reads like the menus beside it.** The chosen option carries a check mark of its own,
  single select included (a tint alone read as nothing in particular, and borrowed the accent's meaning), with the
  mark's gutter reserved so choosing never shifts a row's width. The panel is a raised surface like the tooltips and
  the context menu - border, soft shadow, accent ring - instead of a flat sheet over the content; it sizes to its
  content rather than the trigger, so a narrow trigger no longer squeezes long options; its scrollbar is the thin
  styled one instead of the browser's; rows breathe a little more and twelve fit before it scrolls; the trigger's
  chevron stands slightly prouder.

### Added
- **`MokaStatusBarSeparator`**, the thin vertical rule between a status bar's items, as a component: what apps had
  been drawing by styling the items' neighbours themselves (adjacent-sibling background hacks over the bar's own
  classes). It is a `role="separator"` with no tab stop, sized and coloured from the theme, and takes `Class` and
  `Style` like every component.

## [0.1.21] - 2026-10-18

### Added
- **`MokaMenuBar`**, the File/Edit/View row along the top of an app, with `MokaMenuBarMenu`, `MokaMenuBarItem` and `MokaMenuBarDivider`. It is one tab stop for the whole bar: Left and Right move between the menus and carry an open one with them, Down opens on the first item and Up on the last, the arrows and typing move inside a menu, Home and End jump, Escape closes and hands focus back to the label. A `role="menubar"` of `role="menuitem"` labels with `aria-haspopup`, `aria-expanded` and `aria-controls`, each popup a `role="menu"` named by its label. An item's `Shortcut` is drawn as key caps; choosing an item closes the menu before running the action, so an action that opens a dialog does not fight it for focus.
- **The hotkey registry**: `IMokaHotkeyService`, `MokaHotkey`, `MokaHotkeyHost` and `AddMokaHotkeys()` (which `AddMokaRed()` now calls). Registering a shortcut both binds it and lists it, so a shortcut cannot work without being documented or be documented without working. Registrations are `IDisposable`, re-registering an id replaces it in place, and `InvokeAsync(id)` runs one as a press would, so a menu item and its shortcut share an action. Matching happens in the browser, so a key that is not a shortcut never reaches .NET.
- **`MokaCheatsheet` builds itself from the registry.** With no `Groups` it lists the registered hotkeys, one group per `Group` in the order the groups first appear, with the keys split into caps. `MokaCheatsheet.FromRegistry` does the conversion on its own. Setting `Groups` still wins, so an app with its own list, or no registry at all, is unaffected.
- **Grouped rows in `MokaTable`**: `GroupBy` gathers rows under collapsible headings that span the table, with `GroupHeaderTemplate`, `GroupsCollapsible`, `InitiallyCollapsedGroups` and `OnGroupToggled`. Grouping gathers rather than reorders: a group appears where its first row landed and keeps the order the sort and filters gave it. Grouping wins over `Virtualize`, which has no room for headings between its rows.
- **`MokaValidationSummary`** lists every message the form's `EditContext` holds, above the fields. It renders nothing while the form is clean and is a `role="alert"`, so it is read out when it fills.
- **`MokaStatusBarItem.TooltipClass` and `TooltipStyle`** reach the tooltip element that wraps an item with a `Tooltip`. That element, not the item, is what the status bar's flex layout sees, so `min-width`, `flex-shrink` and `order` belong there; `Class` keeps styling the item itself.
- `MokaKeyValue.CopyLabel`, `CopiedLabel` and `CopyTooltipPosition`.

### Fixed
- **A list of copyable key-values gave a row of buttons all called "Copy".** A `MokaKeyValue` copy button is now named "Copy " and the key's `Label`, in its tooltip and for screen readers. The label's case is kept: lower-casing would mangle the acronyms these labels are full of (IP, API, SHA-256), and a name that matches the visible text is what WCAG's Label in Name asks for.
- `MokaInfiniteScroll` has tests for the first time, so every component in the library now has some.

### Changed
- The command palette's shortcut parser and matcher moved to Core's new `moka-hotkeys.js`, which the palette imports. The two had the same forty lines each, and a fix to one would have missed the other.
- `MokaComponentBase` gained a `SafeFocusAsync`, so components stop repeating the four catch blocks that moving focus needs.

## [0.1.20] - 2026-10-13

### Changed
- **Every icon-only control the library draws names itself with `MokaTooltip` instead of the browser's `title`.** A `title` showed the browser's own pale hint a second late, beside the Moka tooltips an app draws around its own buttons in the same row. Each control is named by `aria-label` and shows the same name in a `MokaTooltip` on hover and on keyboard focus, also while it is disabled. Converted from `title`: `MokaDockPanel`'s collapse, expand, undock and dock buttons; `MokaTabStrip`'s close and pin buttons and `TabInfo.Tooltip`; `MokaStatusBarItem.Tooltip`; a collapsed `MokaMenu`'s items; `MokaPagination`'s arrows; `MokaTable`'s column, export, refresh and density buttons and the reason a reorder handle is off; `MokaSelect`'s clear button; `MokaColorPicker`'s copy and eyedropper buttons and swatches; `MokaColorSwatch`'s swatches and custom colour button; `MokaFormBuilder`'s move and remove buttons; `MokaThemeToggle`, `MokaCopyButton`, `MokaScrollToTop`; `MokaSlashMenu`'s key hints. Named for screen readers before but with no hover name, and given a tooltip now: the close buttons of `MokaDialog`, `MokaDrawer`, `MokaAlert`, `MokaCallout`, `MokaNotice`, `MokaCheatsheet`, toasts and `MokaOnboarding`'s skip; the remove buttons of `MokaChip`, `MokaAttribute`, `MokaTagInput`, `MokaSelect` chips and `MokaFileUpload`; the clear buttons of `MokaTextField`, `MokaSearchInput`, `MokaAutoComplete`, `MokaTagInput` and `MokaTable`'s search; `MokaPasswordField`'s toggle; the date, time and colour pickers' toggles; `MokaCalendar`'s month arrows; the arrows and dots of `MokaCarousel` and `MokaInfiniteCarousel`; `MokaMediaGallery`'s lightbox buttons; `MokaChat`'s send; the expand toggles of `MokaTreeItem`, `MokaOrganizationChart`, `MokaPanel` and `MokaTable` detail rows; `MokaSplitButton`'s arrow; the notification bells and dismiss buttons; `MokaFloatingActionButton` when it shows only its icon. Given a name for the first time: `MokaDatePicker`'s month arrows (bare `<` and `>`), `MokaDateRangePicker`'s month arrows, `MokaTreeSelect`'s expand toggles (with `aria-expanded`), `MokaTransferList`'s arrows and `MokaColorSwatch`'s custom colour buttons.
- Tooltips follow the controls' places: below a row of buttons, lined up with the edge at a row's end; above a row at the bottom of a view (a status bar, a pager, a chat's input, toasts at the bottom); beside a column (a collapsed menu or dock strip, tree and table toggles, a list's remove buttons). A button that opens a popup in the same place (pickers, the column menu, the split button, the notification bells) shows no tooltip while it is open.
- **`MokaTooltip` ships in `Moka.Red.Primitives`**, under its old namespace `Moka.Red.Feedback.Tooltip`, so every package can draw it. `Moka.Red.Feedback` forwards `MokaTooltip` and `MokaTooltipPosition` there, and references Primitives already, so nothing that compiles against Feedback changes.
- **A tooltip shows only its own text.** The shown state matched every tooltip inside the hovered trigger, so a tooltip around a closable chip also showed the chip's "Remove". It matches the trigger's own popup now.
- `MokaStatusBarItem.Tooltip` and `TabInfo.Tooltip` wrap at 20rem and keep line breaks; on an item or tab that shows text they are its accessible description, as the `title` was. Each tab now sits inside its tooltip's element (`.moka-tab-tooltip`), with or without a `Tooltip`, and the tab's tooltip gives way while the pointer is on a button inside the tab. A status bar item with a `Tooltip` sits inside its tooltip's element (`.moka-statusbar-item-tooltip`): app CSS that relied on items being adjacent siblings (`.moka-statusbar-item + .moka-statusbar-item`) or that sets an item's flex behaviour in the bar (`min-width`, `flex-shrink`) moves to that element, for example `.moka-statusbar-item-tooltip:has(> .my-item)`. The same goes for every wrapped control: the tooltip's element is what its parent lays out.
- **`MokaScrollToTop` and `MokaFloatingActionButton` have a root element that holds their place.** The fixed button inside a tooltip would have left the tooltip behind in the page, so the root takes the fixed position, `Class`, `Style` and the margin (a style still moves the button), and the button keeps `Id`, attributes and, for the FAB, the padding and rounding. `MokaThemeToggle` and `MokaCopyButton` keep `Class` and `Style` on the button.
- Buttons placed inside an input, at the edge of a carousel or lightbox, under an org chart card, and the centred toast hosts are positioned with auto margins instead of a `transform`, which would have made them the box their tooltip's fixed popup is placed in.
- `MokaCodeBlock`'s copy button lost its `title`, which only repeated its visible "Copy" label. Library buttons that had no `type` and sit where a form could submit (`MokaCallout`, `MokaAlert`, `MokaDialog` and toast close buttons, `MokaFormBuilder`'s move and remove buttons) are `type="button"`.

### Added
- **`MokaToastHost` offsets**: `OffsetTop`, `OffsetRight`, `OffsetBottom` and `OffsetLeft` keep a strip of the window clear, such as an app's 48px title bar or a 24px status bar. Each moves only the edge it names, for the positions against that edge, on top of the existing padding; the centred positions stay centred between the side offsets. They are written as `--moka-toast-offset-top` and the rest, only when set, so an app can also set them from its own CSS on the host or around it. `MokaToastHost` also takes `Class` and `Style`.
- **`MokaTooltip.MaxWidth`**: text longer than the given width wraps, and a line break in `Text` starts a new line. Without it a tooltip stays on one line, as before.
- `MokaThemeToggle.TooltipPosition`, `DarkModeLabel` and `LightModeLabel`, and `MokaCopyButton.TooltipPosition`.

## [0.1.19] - 2026-10-12

### Changed
- **A tooltip is a raised surface instead of an inverted box.** It was `on-surface` on `surface`, which in the dark theme is a near-white block that glared in a dark title bar. It now uses the surface, outline and popup shadow the context menu uses (a red-tinted ring and glow in the dark theme), and `--moka-tooltip-bg`, `--moka-tooltip-color` and `--moka-tooltip-border` let an app retune it.

## [0.1.18] - 2026-10-12

### Fixed
- **A tooltip stayed up after its button was clicked.** The shown state matched `:focus-within`, and a button keeps focus after a mouse click, so the tooltip stayed once the mouse had gone and came back whenever a menu or dialog closed and handed focus back to the button that opened it. Keyboard focus (`:focus-visible`) shows it now; a click does not.
- **Leaving a tooltip's trigger waited as long as hovering it did.** The delay was a `transition-delay` on the popup itself, so it applied in both directions and a tooltip trailed the mouse onto the next button. `Delay` now sets `--moka-tooltip-delay`, which only the shown state reads.
- **A tooltip inside a container that clips its overflow was cut off, and one at the window's edge ran past it.** Where the browser supports CSS anchor positioning the popup is placed against the window next to its trigger (`position-anchor`, `position-area`), and `position-try-fallbacks` moves it to the side with room: a `Top` tooltip at the top of the window shows below, a `Right` one at the right edge shows on the left. Each tooltip names its own anchor. Browsers without anchor positioning keep the old placement.

## [0.1.17] - 2026-10-11

Everything reported while building an app on 0.1.16.

### Fixed
- **A split pane nested in another took both axes' styles.** The direction rules reached their parts with descendant selectors, and a nested split is the same component with the same CSS-isolation scope, so a vertical split inside a horizontal one matched both: in a pane grid the column handles came out a few pixels square. Every rule that styles a split's own handle, grip and halves is a child selector now.
- **A tooltip near the window's edge could scroll the page sideways.** A hidden tooltip was `visibility: hidden`, which still takes part in layout, so a centred one on the right-most button of a toolbar reached past the window and made the page scrollable; a focus or `scrollIntoView` then shifted the whole layout. A hidden tooltip generates no box at all now, and the fade is kept with `transition-behavior: allow-discrete` and `@starting-style`.
- **A context menu opened with Enter or Space landed in the top-left corner.** `IMokaContextMenuService.Show(MouseEventArgs, items)` saw that the event came from the keyboard but still used its position, which a keyboard click reports as 0,0. The menu now opens under whatever has focus, measured while it positions itself and before it takes focus. The context-menu key and Shift+F10 are unchanged: the browser positions those on the focused element already.
- **A segmented control hid the options that did not fit.** The track clipped its overflow and never wrapped, so in a narrow row the last options were gone with nothing on screen saying so. It wraps instead.
- **A split pane measured its first pane once**, on its first render, so one laid out hidden or at another size kept a stale pixel size that every later drag started from. It measures again whenever its own size changes, and `MeasureAsync()` forces it.
- **`MokaSearchInput` asked a flex parent for the browser's default input width** (about 200px) and would not shrink below it. It follows its container.

### Changed
- **A split pane's handle drag runs in the browser** and reports back once, when the drag ends. It used to run a .NET handler per `pointermove`, re-rendering both panes and everything in them on every move; the listener was also attached while nothing was being dragged, so merely moving the pointer across a split cost a round trip. Without the module the old path still works.
- The command palette footer, the slash menu hints and the rest of 0.1.16's key caps are unchanged; this release adds no new caps.

### Added
- **`MokaDialog` header slots**: `Icon`, `TitleContent` (markup in place of the title text, inside the heading the dialog is named by) and `HeaderActions` (controls between the title and the close button). All three are on `MokaDialogOptions` too, so a service dialog gets the same header.
- **`MokaDialog` body and size control**: `BodyPadding` and `ScrollBody` turn off the padding and the body's own scrollbar, so a view that scrolls itself shows the only scrollbar, the way `MokaDockContent` already worked. `MokaDialogSize.ExtraLarge` is 1200 by 900 with each side kept inside the window, and `Width`, `MaxWidth` and `Height` take any CSS length. All on `MokaDialogOptions` as well.
- **`MokaTooltipPosition.TopStart`, `TopEnd`, `BottomStart` and `BottomEnd`** line a tooltip up with one edge of its trigger instead of centring it, for a trigger at the edge of the window.
- **`MokaRadioGroup.AriaLabel`** names a group that already sits under a heading of its own, without drawing a second one. Without it the group is still named by `Label`.
- **`MokaFieldWrapper.LabelIdFor`** is public, so a control named by `aria-labelledby` rather than `<label for>` can work out the field label's id.
- **`MokaCalloutType.Info`**, an alias for `Note` under the name callers coming from other libraries look for first.
- **`MokaSplitPane.MeasureAsync()`** measures the first pane again, for a split shown after something the automatic watch cannot see.

## [0.1.16] - 2026-10-06

### Changed
- **Every shortcut hint in the library is drawn as key caps.** The context menu already did; now `MokaCommandPalette` splits a command's `Shortcut` the same way and draws a `MokaKbd` per key, its footer hints (arrows, Enter, Esc) are caps, `MokaSlashMenu`'s header hints are caps, and `MokaSearchInput`'s `/` hint is one. The palette's shortcut chip and the slash menu's hand-rolled key style are gone, so the same `Ctrl+S` looks the same wherever it appears.
- The command palette footer is dimmed with a text colour rather than `opacity`, which washed the caps out along with the labels.

### Added
- **`ShortcutKeys.Split`** in `Moka.Red.Core.Utilities` reads a hint such as `"Ctrl+Shift+P"` as the keys it names, so a consumer can draw caps the way the library does. Spaces around the separator are dropped and an empty piece between separators is the plus key itself, so `"Ctrl++"` is Ctrl and plus. The context menu's private copy of this is gone.

### Fixed
- **A dock panel's resize splitter had almost no hit area**, so hovering a panel edge rarely showed the resize cursor. The grab zone was a pseudo-element centred on the edge, reaching outside the panel, and `MokaDockPanel` clips its overflow, so the outer half was cut away and about a pixel was left to aim at. The grab zone is the splitter's own width now (6px, inside the panel) and nothing changes on screen, since the panel's border still draws the line.

## [0.1.15] - 2026-09-28

Re-release of 0.1.14. Only the version strings changed, so there is nothing here to upgrade for if
you are already on 0.1.14.

## [0.1.14] - 2026-09-28

### Changed
- **A context menu draws a shortcut hint as one key cap per key** instead of a run of monospace text, so it reads the way the cheatsheet and the rest of the library already do. `MokaContextMenuItem.Shortcut` is unchanged, still a `string?`: the split happens at render time, and an empty piece between separators is the plus key itself, so `"Ctrl++"` is Ctrl and plus rather than Ctrl and two separators.

## [0.1.13] - 2026-09-19

### Added
- **MokaTabContainer.StorageKey** saves the open tabs after every change and restores them the first time a container renders in a new session, so a reload brings them back. It goes through `ITabStorageProvider`, which shipped with a browser implementation that nothing used: `AddMokaTabs` now registers it against `sessionStorage` unless you registered a provider of your own. A container mounted again in the same circuit keeps the live tabs, and a session that cannot be read is never overwritten.
- **OTP, PIN, IP and MAC inputs take part in `EditForm` validation.** They accept `ValueExpression` (which `@bind-Value` supplies) and `Required`, show the field's validation message, carry the `modified`, `valid` and `invalid` classes, and report `aria-invalid`, `aria-required` and `aria-describedby` on every box. The group is named by its label, and OTP and IP boxes are named one by one. `MokaPinInput` now renders `Label`, `HelperText` and `ErrorText`, which it used to ignore.
- **MokaSelect.IsOpen** is a two-way bindable parameter. `IsOpenChanged` existed, but the list could not be opened from markup.
- The date, time, colour, date range and tree pickers open with ArrowDown or Space on their field, report `aria-haspopup` and `aria-expanded`, and give focus back to the field when Escape closes them.
- **Context menu submenus work from the keyboard.** Right, Enter or Space moves focus into a submenu and highlights its first enabled item, Left or Escape closes only that submenu and returns to its item, and nested submenus work the same way. Items with children report `aria-expanded`, and each submenu is named by its item.
- A keyboard click on a `MokaContextMenuTrigger` opens the menu under the trigger's content instead of in the top-left corner.
- **Keyboard and screen reader support** for components that only worked with a mouse:
  - `MokaRating` is one slider: a single tab stop, the arrow keys, Home and End, and `aria-valuenow` and `aria-valuetext` ("3 of 5"). A read-only rating keeps its tab stop, a disabled one leaves the tab order.
  - `MokaAvatar` and `MokaStatusBarItem` with `OnClick`, and a `Clickable` `MokaCard`, are buttons: a tab stop, a focus ring, and Enter or Space to activate. A collapsible card's title area is its toggle, with `aria-expanded`.
  - `MokaMediaGallery` thumbnails are buttons named by their `Alt` or `Caption`. The lightbox is a modal dialog: focus moves in and stays there, the arrow keys and Escape work straight away, and closing returns focus to the thumbnail.
  - `MokaThemeSwitcher` is a menu button with a checked item per theme: the arrow keys, Home, End, Enter or Space to pick, and Escape or Tab to close.
- **MokaCheatsheet and MokaDrawer take focus when they open**, keep Tab inside and give focus back when they close, so Escape works without a click first. A drawer without `Overlay` is no longer announced as modal.
- **moka-drag.js `makeResizable` takes a `target`**: `'track'` (the default) resizes the grid track, as the dock needs, and `'element'` resizes the element itself. Its new `resolveLength` understands px, rem, em, %, vw and vh.
- `preventKeys` in `moka-keys.js` takes `unlessModified`, which leaves a key alone while Ctrl, Alt or Meta is held.
- **More keyboard and screen reader support**:
  - `MokaMenuItem` renders links and buttons that Tab reaches, a parent is a disclosure button with `aria-expanded`, the active link has `aria-current="page"`, and a collapsed group is `inert`. `Disabled` now works: a disabled link loses its `href`.
  - Each `MokaStep` header is a button with `aria-current="step"`, disabled when the step cannot be reached.
  - `MokaDropdown` follows the menu button pattern: Enter, Space or Down open it on the first item, Up on the last, the arrows, Home and End move, Escape and Tab close, and choosing an item closes the menu before its action runs.
  - `MokaSplitButton`'s arrow is a named menu button (`ToggleLabel`, default "More options") with the same keys, and choosing an item closes the menu.
  - `MokaNotificationCenter` and `MokaNotificationBell` open as disclosures, their notifications are buttons, and focus moves sensibly on Escape, Clear and dismiss.
  - `MokaVirtualList` is a listbox with one tab stop: the arrows, Page Up/Down, Home and End move the active item and Enter or Space raise `OnItemClick`.
  - Enter on a `MokaTable` cell raises `OnRowClick` (editable cells keep Enter for editing).
  - `MokaTable`'s sortable headers hold a real button: Tab reaches it, Enter or Space sorts (with Shift, adds a column in a multi-sort), and the header of the first sorted column has `aria-sort`. The mouse still sorts from anywhere in the header, and a column drag still starts there, in Firefox too.
  - Required form fields report `aria-required`.
  - `MokaKnob` is a working slider: the arrows move one `Step`, Page Up/Down ten, Home and End go to the ends, and it is named by `Label` or an `aria-label`.
  - `MokaRangeSlider` thumbs have a focus ring and names ("Price start", "Price end"), and `MokaSlider`'s ring now shows in Firefox too.
  - `MokaCreditCardInput`'s fields each have a name, and the group is labelled.
  - `MokaPagination`: every button is named (the compact pager's arrows had none), the current page has `aria-current`, the page size select is labelled, and the pager is a navigation region.
- **MokaOnboarding** scrolls an off-screen target into view and keeps the spotlight on it while the page scrolls or resizes. The step card is a modal dialog that takes focus, Escape skips the tour (when `ShowSkipButton` allows it), and a step whose target is missing shows its card centred instead of leaving an overlay with nothing to click.
- **MokaSignaturePad** draws a `Value` passed in by the parent, and clearing it from the parent clears the drawing.
- **MokaCountdown**'s `Flip` style animates each digit that changes, as its documentation always said.
- **MokaResizable** handles work from the keyboard: the right and bottom edges are focusable separators, the arrow keys resize by 10px (50px with Shift), and Home and End go to the limits.
- **MokaBottomSheet** takes focus when it opens, keeps Tab inside and gives focus back on close. Dragging its handle down past about a third of its height closes it. It is named by `Header` or an `aria-label`, and `Id` and extra attributes land on the dialog element.
- **Context menus**: Tab closes the menu and puts focus back; a menu opened from the keyboard highlights its first item; a menu without room below opens above the pointer or trigger. `IMokaContextMenuService` has a `Show(x, y, items, openedFromKeyboard, anchorTop)` overload and `OpenedFromKeyboard` and `AnchorTop` members, with default implementations.
- **MokaStepper shows the active step's content**: below the steps when horizontal, under the step when vertical. `ChildContent` was documented and never rendered.
- **MokaPopover.AriaLabel** names the popup; without it the popup is named by the trigger's text. The trigger reports `aria-haspopup`, `aria-expanded` and `aria-controls`.
- **Shared page scroll lock** in Core (`moka-scroll-lock.js`), which `moka-dialog.js` re-exports, so dialogs, bottom sheets and the `MokaMediaGallery` lightbox share one count.
- **An overlay MokaSidebar works like a modal dialog.** Opening it moves focus inside, Tab and Shift+Tab stay inside, Escape closes it (raising `OpenChanged`) and focus goes back to the opener. Turning `Overlay` off while it is open only lets go of Tab.
- **MokaSlashMenu.ListboxId and ActiveOptionId** give the host textarea its `aria-controls` and `aria-activedescendant`, so screen readers hear the highlighted row while focus stays in the editor.
- **MokaScrollToTop.ScrollContainerSelector** watches and scrolls an inner panel instead of the window, for dock layouts and app shells where the window never scrolls. `Label` names the button (default "Scroll to top").
- `MokaStatusDot.Live` makes a dot a polite live region, `MokaSegmentedControl.AriaLabel` names the group, and `MokaDiffViewer.AddedLabel` and `RemovedLabel` set the word screen readers hear before a changed line.
- `.moka-visually-hidden` in `moka.css` hides text from the eye but not from screen readers.
- `.moka-fill-width` and `.moka-fill-height` in `moka.css` fill the container with the element's margin inside it (`stretch`, with the vendor keywords and 100% as fallbacks).
- `MokaFieldWrapper.Style`, `Class` and `CustomControl`: the field-wrapped inputs use `Style` for their margin, `MokaFileUpload` (which has no element of its own) uses `Class`, and `CustomControl` keeps the label's id but drops its `for`, for a control that `aria-labelledby` names instead, and `MokaSegmentedInputBase.SegmentStyle`, the radius each box of a segmented input takes.
- **Backdrop tokens**: `--moka-color-backdrop` (the theme background at 85%) and `--moka-backdrop-blur` (8px). Every modal backdrop uses them: dialog, bottom sheet, drawer, command palette, cheatsheet and overlay sidebar.
- **MokaThemeSerializer.TryFromJson** returns the theme or a readable reason (a wrong type, a null, a syntax error with its line and position) instead of throwing. The import box shows the reason.
- **IMokaJsInteropObserver** in Core hears about every JS interop call `MokaComponentBase`'s helpers make, with its duration, when one is registered. Moka.Red.Diagnostics registers one, which fills its Network tab.
- **CssValues** in Core (`Moka.Red.Core.Utilities`): the checks the library uses before a string reaches SVG markup, a `url()`, a data URI or a style block. `IsColor`, `IsLength`, `IsLengthList`, `IsSafe`, `IsSelfContained`, `ColorOrDefault`, `LengthOrDefault`, `TryParsePixels`, `Url`, `SvgDataUrl` and `EscapeXml`.
- **UrlValues** in Core: `HasBlockedScheme` and `SafeHref`, which drop a `javascript:`, `vbscript:` or `data:` link the way a browser reads the scheme (tabs and newlines inside it, leading spaces and control characters ignored).
- The diagnostics popup on Blazor Server shows the live data of the window that opened it. It runs its own circuit, so it used to show its own, empty data.

### Changed
- **An open popup keeps Escape to itself.** `MokaSelect`, `MokaAutoComplete`, `MokaTagInput` suggestions, `MokaPopover`, the pickers above and `MokaContextMenu` stop the key, so a surrounding `MokaDialog` no longer closes along with them.
- **MokaFormBuilder** sends every change through `FieldsChanged` as a new list instead of editing the list passed to `Fields`.
- `MokaDateRangePicker` shows a range as `start - end`.
- `MokaCodeBlock`, `MokaTerminal`, `MokaInfiniteScroll` and the diagnostics overlay use the shared `.moka-thin-scrollbar` and `.moka-hide-scrollbar` utilities instead of their own scrollbar rules.
- `MokaSelectBase`: the protected open state is now `DropdownOpen`, since `IsOpen` is the parameter.
- **Components keep the user's change when the parent renders again**, and only a new value from the parent replaces it: `Open` on `MokaDialog`, `MokaBottomSheet`, `MokaDrawer` and `MokaCheatsheet`, `Visible` on `MokaCookieConsent` (an answered banner came back); the value or state parameters of `MokaRating`, `MokaThemeSwitcher`, `MokaCard`, `MokaPanel`, `MokaDockPanel` (`Collapsed`, `Floating` and its position), `MokaResizable`, `MokaPagination`, `MokaOnboarding`, `MokaSlashMenu`, `MokaWizard`, `MokaColorWheel`, `MokaCreditCardInput`, `MokaKnob`, `MokaSearchInput`, `MokaSignaturePad`, `MokaSlider`, `MokaRangeSlider`, `MokaToggleGroup`, `MokaCommandBar`, `MokaSidebar`, `MokaAttribute`, `MokaCarousel`, `MokaChip`, `MokaColorSwatch`, `MokaConfetti`, `MokaInfiniteCarousel`, `MokaSegmentedControl`, `MokaTreeItem`, `MokaThemeToggle`, `MokaThemeEditor`, and `Value` on the OTP, PIN, IP and MAC inputs. Each used to write the user's change into its own parameter, and the next parent render put the old value back. With one-way binding, a parent that wants to reopen or reset one of them has to pass a different value, or bind it with `@bind-`.
- `MokaRating.ValueChanged` and `MokaThemeSwitcher.SelectedThemeChanged` no longer fire when the pick equals the current value.
- A dock panel collapsed to zero size is `inert`, so its header, actions and content leave the tab order and the accessibility tree. An empty `CollapsedSize` counts as zero instead of dropping the grid track.
- `IMokaNotificationService.Push` with an `Id` that is already listed replaces that notification in its place, so `MarkAsRead` and `Remove` always mean one entry.
- `MokaStepper` puts its steps in an inner `.moka-stepper__steps` list, so the active step's content can sit below them.
- `MokaIcon` with `Color="MokaColor.Surface"` draws in the text colour on a surface instead of the surface colour itself, which made it invisible.
- The dialog and bottom sheet backdrop now sits beside the box instead of under a full-screen wrapper, so a stacked service dialog dims the one below it.
- A collapsed dock panel strip shows only its title and the expand button; the undock button and `Actions` are hidden (still mounted) until it expands.
- `--moka-z-appbar` is 1035, below every overlay. At 1100 the app bar and `MokaStatusBar` drew over open dialogs, and a dialog dragged to the top hid its header under the bar.
- **MokaWatermark** sizes its tiles from the text and `Gap` (a fixed 300x200 tile cut long text off and ignored `Gap`), uses the theme's font instead of the browser's serif, and paints in `var(--moka-color-on-surface)` by default instead of black, which barely showed on the dark theme. `Color` now accepts tokens and `var()`.
- `makeDraggable` in `moka-drag.js` reacts to the primary button only, ends a drag on `pointercancel`, and does not report a press that never moved.
- `MokaSignaturePad` applies `Height` (default 200px), which it never did: pads were a third of their width tall. The drawing buffer keeps a width of 600, so saved signatures keep their width, and takes its height from the displayed shape.
- Focus handling in `moka-dialog.js`: Tab and Shift+Tab always move through the dialog's tabbable elements from wherever focus is, and closing an overlay returns focus to where it was even when that was inside another overlay.
- **MokaSegmentedControl is a radio group.** Each segment is a native radio, so Tab reaches the selected segment and the arrow keys move the selection. It was a tablist without the tab keys or panels. `Id` and unmatched attributes on a `MokaSegment`, such as `aria-label` and `title`, now go on its radio; `Class` and `Style` stay on the segment.
- **MokaDiffViewer** computes the diff with Myers' algorithm instead of an LCS table. A 50,000-line file with a few hundred edits takes milliseconds, and the 2,000-line cap is gone; a step budget stops a huge, very different pair from freezing a render. A block of added or removed lines that could sit in several places goes as far down as it can, like git: an appended function no longer shows as starting with the previous function's closing brace.
- `MokaStatusDot` is no longer a live region by default, since a table of dots all announcing at once talked over each other. Set `Live` for a single status that changes. A dot without `Label` but with an `aria-label` is `role="img"`.
- `MokaSelectionBar` announces the count ("3 files selected") from a hidden live region that is always on the page, instead of `aria-live` on the toolbar, which a bar that appeared already filled never announced.
- `MokaLoadingOverlay` makes its content `inert` and `aria-busy` while loading, and the alert layer no longer carries `aria-busy`, which could stop screen readers from announcing it.
- `MokaSidebar` sits at `--moka-z-modal` over a `--moka-z-modal-backdrop` backdrop tinted with `--moka-color-background`, and animates over `--moka-transition-slow`. An inline sidebar no longer sets `z-index: 100`, which covered popups from the page next to it; `Elevated` lifts it one layer so its shadow shows.
- `Margin`, `Padding` and `Rounded` on inputs: the margin goes on the field's outer wrapper, the padding and radius on the element that draws the border (the input, the select trigger, the tag container). On a checkbox or switch the radius shapes the box or track. On `MokaMeter` and linear `MokaProgress` the radius shapes the track, and the fill follows it.
- **Theme export and import cover every property.** JSON and C# export write every theme, palette, typography and spacing value; they are written from one table per record, so a property added later cannot be left out. Import matches names in any case, takes a missing value from the built-in light or dark theme (whichever `isDark` names), and skips keys it does not know, so a theme exported by a later version still imports.
- The extra ThemeGen presets work out the colours they do not set (surface and text steps, dim fills, glow and border tokens) from their own palette instead of taking the default theme's.
- **Moka.Red.Diagnostics is optional where it is used.** Without `AddMokaDiagnostics()` the overlay renders nothing and the diagnostics page says the services are not registered; both used to throw. The Memory tab's cards are "Allocated" and "Heap (last GC)", with what each measures.
- The z-index of every popup is on the token scale: the pickers, select, autocomplete and tag input suggestions sit at `--moka-z-dropdown` (they were at 100, under sticky headers and app bars), the notification panel at `--moka-z-dropdown`, context menus at `--moka-z-popover`, the media gallery lightbox at `--moka-z-modal` and `MokaScrollToTop` at `--moka-z-fixed`. Context menus and the lightbox were at 999999, over toasts and tooltips.
- The drawer, bottom sheet and command palette backdrop was a flat 50% black, and the dialog's a near-black that was just as dark on the light theme. All now use `--moka-color-backdrop`, which dims a dark theme and frosts a light one, with the same blur.
- `MokaToggleGroupItem` is a plain toggle button with `aria-pressed`; it also had `role="option"`, which belongs in a listbox.
- `MokaTimeline`'s `Alternate` layout applies from 641px up; below that the items stay on one side of the line.
- **MokaTable columns are identified by the column itself**, not by `Title`: the column toggle, column moves and resized widths work for columns without a title, and two columns with the same title no longer share them. Sorting and filters still name a column by `Title`. A column's `Visible` is the state it starts in: the toggle can show a column that starts hidden, and a new `Visible` from the parent replaces the user's choice.
- **MokaTable sorting**: a new `SortColumn` or `SortDirection` from the parent replaces the current sort, a multi-column one included, and goes back to page 1; a value that `@bind-` hands back is not new, so it no longer loads the rows a second time. `SortComparer` works in multi-column sorts and needs no `Field`, and a header that has nothing to sort by shows no sort icon.
- `MokaTable` row reordering: the handles are off while a sort, search or filter is active, and `OnRowReordered` reports positions in `Items`, so `RemoveAt(OldIndex)` then `Insert(NewIndex, Item)` applies the move.
- `MokaTable.SelectionActions` receives a copy of the selection, and `ServerData` copies of the sort descriptors, so neither can change the table's state behind its back.
- `MokaTable` marks drop targets for column and row drags in `moka-table.js` instead of calling .NET on every `dragover`, which re-rendered the table many times a second. Drag handlers are only attached while dragging is on.
- **Id, Class and extra attributes on the Forms inputs land on the control.** A consumer's `Id` becomes the id of the focusable control on every field-wrapped input, and the label's `for` and the ids built from it (`{Id}-label`, `{Id}-listbox`) follow it; `MokaCheckbox` and `MokaSwitch` put it on their checkbox, `MokaRadioGroup` on its radio group. Unmatched attributes such as `name`, `autocomplete` or `aria-describedby` go on the control in `MokaDatePicker`, `MokaTimePicker`, `MokaColorPicker`, `MokaSelect` and `MokaRating`, on the group in `MokaRadioGroup` and on the file input in `MokaFileUpload`. `MokaDateRangePicker` and `MokaTreeSelect` move `Id` and extra attributes from their outer element to their text input and trigger button.
- `MokaTheme.ToCssVariables()` leaves out a token whose value holds `;`, `{`, `}`, `<`, `>` or `\`, so the `moka.css` default applies. A font name written with CSS escapes is dropped too: write the characters instead.
- `MokaVideoEmbed` puts a YouTube or Vimeo address in an iframe only when it is an http, https or protocol-relative URL; anything else goes to a `video` element.
- A closed `MokaSidebar` drops its margin and padding, so a closed sidebar leaves no strip or gap; the overlay sidebar is sized by `top` and `bottom`. `MokaCheatsheet` is centred by a flex wrapper, and a full-screen `MokaBottomSheet` stretches in CSS, so a margin no longer pushes either off the screen.
- `MokaTable` attaches its row click, row context menu and cell double-click handlers only when `OnRowClick`, `OnRowContextMenu` or an editable column needs them. Every click on a row used to go to .NET and render the whole table again.
- `MokaTable` column drags and row drags draw the drop marker on the side the item will land on.
- `MokaColorInput`'s swatch shows only hex colours (`#rgb`, `#rgba`, `#rrggbb`, `#rrggbbaa`), the values the input is for. It used to show CSS colour names too.
- `MokaTreeSelect`'s button is named by its label and its current choice ("Department Engineering"), `MokaRating` and `MokaSelect` by their label through `aria-labelledby`: a label's `for` cannot name a `div`.
- **MokaPopover**'s root class is `moka-popover` (it was `moka-popover-wrapper`), built from its root class like every component, and `Id` goes on it. Rename any CSS aimed at `.moka-popover-wrapper`. `MokaDropdown` passes its `Id` there too: its own root takes no part in the layout.
- A fixed `MokaSelectionBar` sits in a fixed strip along the bottom of the screen, centred by flexbox, and may use the whole width less a small gap (it was capped at half). Clicks beside the bar reach the page.
- **Diagnostics**: the Network and Render tabs' sortable headers are buttons with `aria-sort`, the Theme tab's token rows are buttons with a "Copied" announcement, the Console and Theme filters are labelled, and a component that has not rendered shows "never".
- **StyleBuilder** drops a value that could end its own declaration or swallow the next one: a `;` outside quotes and brackets, a brace, an unclosed string, bracket, comment or `url(`, or a trailing `\`. A `;` inside quotes, brackets or `url(...)`, as in a data URI, is fine. `AddStyle(style)`, which takes a consumer's own `Style` text, is unchanged. The built string no longer ends with `;`.
- **Link parameters drop `javascript:`, `vbscript:` and `data:` URLs**: `MokaLink`, `MokaButton`, `MokaCard`, `MokaListItem`, `MokaBreadcrumbItem`, `MokaMenuItem`, `MokaBlockquote.CitationHref` and `MokaCommand.Href`. A blocked button, card or row renders as its non-link form. Relative URLs, fragments, `http`, `https`, `mailto`, `tel` and other schemes are untouched.
- Theme import rejects a value the theme cannot use, with the reason: `'palette.primary' must be a CSS color, like #ef5350 or rgb(239 83 80).`, and the same for lengths and fonts.

### Removed
- `MokaToggleBase.IsChecked` (protected), which only repeated `CurrentValue`.
- `MokaSidebar.CollapsedChanged`, which was never raised: nothing inside the sidebar collapses it. `@bind-Collapsed` no longer compiles; pass `Collapsed` one way.
- `MokaLoadingOverlay.LoadingChanged` and `MessageChanged`, which were never raised. Pass `Loading` and `Message` one way.

### Fixed
- **Security: markup injection through SVG parameters.** `MokaBarcode` (`ForegroundColor`, `BackgroundColor`, `TextSize`), `MokaQRCode` (both colours) and `MokaIdenticon` (`Palette`, `Background`) wrote parameter strings into SVG they render as markup without escaping, so a quote ended the attribute and what followed became markup. `MokaWatermark` wrote `Text`, `Color`, `FontSize` and `ImageSrc` into its SVG unescaped. Colours are now checked (hex, keywords and colour functions such as `rgb()`, `oklch()` or `var()`; `url()` is refused), lengths are checked, and every value is escaped. An invalid value falls back to the default. Do not pass untrusted input to these parameters on older versions.
- **Security: CSV injection in the MokaTable export.** A cell starting with `=`, `+`, `-`, `@`, a tab or a carriage return went into the CSV as it was, so a spreadsheet ran it as a formula when the file was opened (`=HYPERLINK(...)` and worse). Such cells now start with `'`, apart from plain numbers such as `-5`, and a cell holding a carriage return is quoted.
- **Security: script injection through `MokaVideoEmbed.Src`.** Any address containing "youtube.com" went into an iframe, so `javascript:...//youtube.com` ran script in the page as soon as the component rendered.
- **Security: CSS injection** through `MokaGridBackground` (`PatternColor`, `DashArray`, `HighlightColor`, `BackgroundColor`), `MokaParallax.BackgroundImage`, theme values, which `MokaThemeProvider` writes into a `<style>` element (a `}` in a colour could restyle the whole page), and the colour inputs (`MokaColorInput`, `MokaColorPicker`, `MokaColorWheel`), which wrote typed text straight into a `style` attribute. Each value is checked and escaped, and an invalid one falls back to its default.
- **Security: `javascript:` links.** The `Href` of `MokaLink`, `MokaButton`, `MokaCard`, `MokaListItem`, `MokaBreadcrumbItem` and `MokaMenuItem`, `MokaBlockquote.CitationHref` and `MokaCommand.Href` took `javascript:`, `vbscript:` and `data:` URLs, so a link built from user input ran script when clicked (the command palette navigated to it).
- **Security: CSS injection through style parameters.** A string parameter that reached a `style` attribute, such as a colour or a width, could add declarations of its own with a `;` (a full-page overlay, a tracking `url()`). `StyleBuilder` now drops such values, the style strings `MokaColorSwatch`, `MokaKanbanBoard`, `MokaLogViewer`, `MokaMeter`, `MokaTerminal`, `MokaTabStrip`, `MokaThemeSwitcher`, `MokaSpinner`, `MokaProgress` and the ThemeGen editors built by hand go through it, and colour parameters are checked.
- **MokaTabStrip**: a middle click closed the tab on release but left the press alone, so Windows started auto-scroll once the tabs overflowed. Every middle press in the strip is now cancelled.
- **A parent re-render undid the user's change** in `MokaPopover` (`Open`), `MokaDateRangePicker` (`StartDate`, `EndDate`), `MokaTreeSelect` (`Value`, `SelectedValues`) and `MokaAutoComplete` (`Value`). Each wrote the user's change into its own parameter, and the next render passed the old value back in.
- **MokaFormBuilder**: fields that shared an `Id` made Blazor throw on the next render, and selecting one highlighted both.
- **Inputs leaked their `EditContext` subscription.** Blazor calls only `DisposeAsync` on a component that has one, so `InputBase`'s own cleanup never ran and a form kept every input removed from it alive.
- **OTP, PIN, IP and MAC inputs** left a rejected character on screen, such as the "." typed after "10" in an IP box, where it also counted against the box's length. On Blazor Server, typing fast dropped characters: moving to the next box waited for a server round trip, so the next key hit the full box. The browser now moves focus itself (`moka-segments.js`, new in Forms), and the separator key moves on without being typed.
- **Responsive breakpoints**: `MokaFlexbox` ignored `RowGap` and `RowGapValue` at a breakpoint. A breakpoint value containing `;`, braces, `<`, `>` or a backslash could break out of the generated style element; such values are now dropped.
- **Context menus**: End with every item disabled pointed `aria-activedescendant` at a row that does not exist, and closing a submenu from the mouse dropped keyboard focus on the page.
- **MokaPanel and MokaAccordionItem** cut off content taller than 1000px and 500px: the body opened to a fixed `max-height`. It now opens to the content's own height. A collapsed body stayed in the tab order; it is now `inert`. The panel's toggle had no name and neither toggle reported its state; both have `aria-expanded` and `aria-controls` now. An accordion item's `Id`, `Style` and extra attributes were dropped.
- **MokaCard**: a `HeaderActions` button also toggled a collapsible card and clicked a clickable one, toggling a clickable card also clicked it, and a card with `Href` never raised `OnClick`.
- **MokaAvatarGroup** never overlapped its avatars or drew their ring: its rules could not reach the child components.
- **MokaIpAddressInput** ignored `Size`.
- **MokaThemeSwitcher**'s button had no `type`, so it submitted a surrounding form.
- **MokaResizable** inside a CSS grid resized the grid track instead of itself, and snapped back to its starting width when the parent passed `Width` one way. `MinWidth` and `MaxWidth` with units other than px were misread.
- **Dock layout**: `MinSize` and `MaxSize` applied to the panel element rather than its grid track, so a panel could sit smaller than its track; the dock imported its JS module twice; a dock panel's collapse button did not report its state.
- **MokaDialog** closed by the parent kept its drag state, so it could not be dragged after reopening and came back where it was left. **MokaBottomSheet** created open imported its module twice and locked page scroll twice, so the page stayed locked after it closed.
- **Styles that never applied.** Rules for a component's own root were written behind `::deep`, or targeted a child component without it, so browsers never matched them: `MokaSidebar` (its layout, `Bordered`, `Elevated`, `Overlay`, the closed state and the backdrop), `MokaMenu` (`Bordered`, `Dense`, `Collapsed`), `MokaStepper` (horizontal steps were stacked), `MokaBreadcrumb`, and the error border of `MokaTextField`, `MokaTextArea`, `MokaPasswordField`, `MokaNumericField`, `MokaSelect`, `MokaAutoComplete` and `MokaTagInput`. `MokaButtonGroup`'s rules were malformed since 0.1.4, so grouped buttons never joined up.
- **MokaTable**: keys pressed in a control inside a `CellTemplate` also reached the cell, so arrows typed in an input moved to another cell, Enter on a button started an edit and Space selected the row.
- The tree's context-menu key opened a context menu as if right-clicked, with nothing highlighted.
- `MokaNotificationCenter` dropped exceptions from its render after a service change.
- `MokaDrawer`'s close button and every `MokaPagination` button submitted a surrounding form.
- **MokaOnboarding** started again on its last step after finishing, and a tour on from the first render stayed dark until something else rendered it.
- **MokaCurrencyInput** reported the unclamped amount and then clamped silently, so the parent kept a value outside `Min`/`Max`.
- **MokaKnob** threw on a key or the wheel when `Max` was below `Min`, left the keys dead with a `Step` of 0, and gave values like 0.7000000000000001.
- **MokaRangeSlider**: a thumb dragged past the other stayed there; where the thumbs met, the end one always caught the mouse, so they could not be pulled apart downwards; `Id` and extra attributes were dropped.
- **MokaCreditCardInput**: typed letters stayed on screen, a CVV stayed at 4 digits after leaving Amex, and a Visa pasted over an Amex was cut to 15 digits.
- A `MokaSignaturePad` that started read-only or disabled could never be drawn on.
- **MokaCountdown**: with `ShowDays="false"`, 2 days and 3 hours showed as 03 hours; a new `TargetDate` after completion was ignored and one set while running showed only at the next tick; a UTC target was off by the local offset; `OnComplete` lost its exceptions and fired during initialization when the target had passed.
- **MokaIdenticon** redrew only when `Value` changed (size, palette and background changes did nothing), and `Rounded` only worked as `Full`.
- **MokaPriceDisplay** rendered "$F-1" for a negative `DecimalPlaces` and rounded the discount half to even.
- **MokaCopyButton** let a lost circuit's exception escape the click handler and changed its state off the renderer's thread.
- **`CloseOnBackdropClick` never worked** in a browser for `MokaDialog` and `MokaBottomSheet` (since 0.1.4): a full-screen wrapper sat over the backdrop and took the click. A click closes the overlay only when the press also started on the backdrop.
- **A draggable MokaDialog jumped** by half its size on the first drag, opened with its corner at the middle of the screen for the length of its open animation, and wrote its position with the current culture, which broke it under a decimal comma.
- **MokaDialog** could set up a second focus trap during a re-render and never release the first, and a click beside the box focused a wrapper outside the trap.
- **MokaBottomSheet**'s Escape did nothing until the user clicked into it.
- **Dock layout**: a panel collapsed to a strip clipped its expand button out of view but kept it in the tab order.
- **MokaResizable**: changing `Direction` left the new handle dead, limits changed after the first render never reached the drag, a touch drag scrolled the page, and a `%` limit on a grid item was taken of the whole grid.
- Escape in a `MokaMediaGallery` lightbox inside a dialog closed the dialog too, and a gallery removed with its lightbox open left the page scroll locked.
- **MokaConfetti** with a one-way `Active="true"` fired again on every parent render. **MokaThemeToggle** and **MokaPanel** without a binding did not redraw after a click. In **MokaSegmentedControl** and **MokaToggleGroup** the previous choice stayed highlighted. **MokaAttribute** kept its pill shape after `Pill` went false. **MokaCreditCardInput** showed no card brand for a number passed in by the parent.
- **`Margin`, `Padding` and `Rounded` work on every visual component.** About ninety ignored some or all of them: the typography components, `MokaStat`, `MokaNotice`, `MokaCallout`, `MokaBadge`, `MokaChip`, `MokaListItem`, `MokaMeter`, `MokaRibbon`, most Layout containers, every Forms input (the sliders, `MokaKnob`, `MokaSignaturePad`, `MokaCreditCardInput` and the OTP, PIN, IP and MAC inputs included), the overlays (`MokaBottomSheet`, `MokaCheatsheet`, `MokaPopover`, `MokaDropdown`, `MokaLoadingOverlay`, `MokaSidebar`), `MokaEmptyState`, `MokaSpinner`, `MokaSkeleton`, `MokaProgress`, `MokaNotificationBell`, `MokaMenuItem`, `MokaSegmentedControl`, `MokaStatusDot`, `MokaSplitButton`, `MokaThemeSwitcher`, `MokaVirtualList` and `MokaTable`. Where a component's root is not the box it draws, the radius goes on the box: the track of a slider or meter, each box of a segmented input, the dot of a status dot, the outer corners of the end buttons in `MokaButtonGroup` and `MokaSplitButton`, the panels of `MokaTransferList`, the units of `MokaCountdown` and the thumbnails of `MokaMediaGallery`.
- `MokaDatePicker`, `MokaTimePicker` and `MokaColorPicker` ignored `Style`, `MokaPopover` did too, and `MokaDropdown`'s `display: contents` root dropped the margin and `Style` it was given.
- **Escape inside a MokaDrawer or MokaCheatsheet** also closed a dialog or drawer around it.
- **The page behind an open MokaCheatsheet or modal MokaDrawer still scrolled.** Both take the shared scroll lock and give it back on every way out.
- A closed `MokaSidebar`'s links stayed in the tab order.
- `MokaLoadingOverlay`: Tab reached the controls under the overlay, and the text, rectangle and card skeletons came out zero wide.
- `MokaBootScreen`'s embedded scanline moved only its own 2px height instead of sweeping the container, and `moka-boot.css` kept animating with reduced motion on.
- `MokaSegmentedControl`, `MokaThemeToggle` and `MokaScrollToTop` ignored `Disabled`.
- `MokaTimeline`'s `Alternate` moved the line to the middle, under the items, instead of putting the items either side of it. A dot's icon was always drawn in the on-primary colour, and a `Surface` dot vanished into the page.
- `MokaDiffViewer` marked changed lines only with colour and a hidden marker, so screen readers read them as unchanged.
- `MokaScrollToTop` called .NET on every scroll event, a message per frame on Blazor Server.
- **Escape in a MokaDialog inside a drawer or dialog** closed the outer one too.
- The page behind an open overlay `MokaSidebar` still scrolled.
- **ThemeGen**: a hex field threw on text shorter than seven characters (only `#rgb` was handled), which ended the circuit; a palette value the native colour input could not read did the same. The field now takes `#rgb`, `#rgba`, `#rrggbb` and `#rrggbbaa` and puts the previous colour back on anything else.
- **ThemeGen**: export left out properties, so import brought back a different theme; the C# export did not escape strings and broke on `NaN` or infinity; buttons had no `type`, so they submitted a surrounding form; many inputs had no accessible name.
- **Diagnostics**: the Settings tab's log size and console level only applied after a restart; the Network tab never received a call; the popup ignored `<base href>`, so it failed under a sub-path; the Memory tab's two cards showed the same figure under two names.
- The DevApp answered 404 on a direct load of `/moka-diagnostics`: the page's assembly was missing from `AddAdditionalAssemblies`, which the docs now list as a step.
- **MokaTable**: dropping a column header moved the wrong column once the order had changed, because screen positions were taken as registration positions. A sort the parent set was ignored after a header click, the header icon did not follow it, and in client mode a sort set from the start never sorted.
- **MokaTable**: saving a `Format`ted cell unchanged reported an edit; the grid's tab stop could stay on a cell that a page change, filter or hidden column had removed; `@bind-PageSize` hid the pager after the user's pick, and a page size pick loaded the rows three times.
- **MokaTable**: hiding a filtered column kept its filter with no control left to clear it; `Sticky` and `HideOnMobile` missed the filter, skeleton and aggregate cells; toolbar buttons submitted a surrounding form; a cancelled drag left its highlight behind.
- **MokaTable** selection: with `SingleSelect`, unticking the selected row did not clear it, and a parent that handled only `SelectedItemsChanged` lost every tick on its next render. `Rounded` was ignored.
- **Forms inputs ignored `Id`**, nineteen of them, rendering a generated id instead, so a label or script could not find the control by it. `MokaDatePicker`, `MokaTimePicker`, `MokaColorPicker`, `MokaPhoneInput`, `MokaCurrencyInput` and `MokaFileUpload` ignored `Class`, and seven inputs dropped extra attributes. `MokaSlider` and `MokaTagInput` labels named no control.
- `MokaCodeBlock`'s copy button chained `ContinueWith`, let a lost circuit's exception escape and changed its state off the renderer's thread, like `MokaCopyButton` did.
- The diagnostics Settings controls had no names and its buttons no `type`, the popup page lacked the Tree, Network and Memory tabs, and form inputs' JS calls never reached the Network tab.
- **MokaTable**: Enter in a table nested in a detail row also reached the outer table, which raised its `OnRowClick`; a column parameter the parent changed (`Title`, `Width`, `Align` and the rest) showed one render late; with `Virtualize`, the tab stop could sit on a row that was not rendered, leaving the grid unreachable by Tab; turning `ShowFilters` off kept the filters on with no control to clear them; a column whose `Title` went away kept sorting the rows.
- **Forms validation classes**: `MokaDatePicker`, `MokaTimePicker`, `MokaColorPicker`, `MokaPhoneInput`, `MokaCurrencyInput`, `MokaCheckbox`, `MokaSwitch` and `MokaRadioGroup` never carried `modified`, `valid` and `invalid` in an `EditForm`. `MokaCurrencyInput` had no `aria-required`.
- **MokaFileUpload drag and drop never worked**: the drop zone cancelled every drop and nothing read the files. The invisible file input now covers the whole zone, border included, and takes the drop, so a dropped file arrives like a picked one. `Accept` is checked for both (it only filtered the dialog), a drop of several files without `Multiple` keeps the first, `MaxFiles` caps the whole list instead of losing an oversized pick, and the drag highlight no longer switches off early or stays on after a drop. A disabled upload could still open the dialog from the keyboard, remove files, or let a drop fall through and open the file in the tab. Its remove buttons are named after their files.
- `MokaCalendar` wrote `aria-selected` as a bare attribute, so screen readers heard no value.
- **Comma-decimal and other locales**: `MokaColorPicker`'s thumbs and alpha gradient broke; `MokaNumericField` showed 1.5 as "1,5" on a German page and read the next digit back as 152; `MokaFormBuilder`'s `Min` and `Max` printed a Unicode minus in Swedish, which the number input showed as empty, and lost negative values in Arabic. `MokaProgress` wrote "45,5%"; `MokaNumberTicker`'s digits stayed at 0 where the minus sign is U+2212; a `MokaSwipeActions` drag broke on a decimal comma; negative angles in `MokaMeteors` and `MokaRetroGrid`, negative `MokaPopover` offsets and `MokaGridBackground`'s numbers were dropped.
- The labels of `MokaRating`, `MokaSelect` and `MokaTreeSelect` named no control.
- A margin made a box sized at 100% overflow its container: `MokaNotice`, `MokaMenu`, an inline `MokaSidebar` (in height), `MokaCarousel`, `MokaInfiniteCarousel`, `MokaMediaGallery`, `MokaVideoEmbed`, `MokaSteps`, a linear `MokaProgress`, a `FullWidth` `MokaSegmentedControl` or `MokaButton`, `MokaMeter`, and a `MokaMenuItem` inside a menu. A margin also pushed a fixed `MokaSelectionBar` off centre.
- The diagnostics Theme tab wrote token values straight into its swatches' style attributes.
- `MokaGridBackground` drew nothing for a NaN or infinite number or a `CellSize` of zero or less; those fall back to the defaults.
- `MokaCopyButton` and `MokaCodeBlock`: after quick repeated copies, an earlier copy's timer reset the "Copied!" state early.

## [0.1.12] - 2026-09-18

### Added
- **Dialogs stack.** Each `IMokaDialogService` call opens its dialog straight away, on top of any open one, and returns its own result, so a dialog's action can await another dialog. New members: `OpenDialogs`, `Close(request, result)`, `CloseWithResult(request, result)` and `CloseAll()`, which cancels every open dialog. Escape and the backdrop close only the top dialog.
- **MokaTabStrip**: `OnTabContextMenu` (`MokaItemContextMenuArgs<TabInfo<TValue>>`) for an app's own tab menu, which keeps the built-in one closed; `CloseOnMiddleClick` (default on); keyboard support following the tabs pattern (arrow keys, Home, End, Enter or Space to activate, Delete to close). `MokaTabContainer` passes both parameters through.
- **MokaCommandPalette.Shortcut**, default `"Mod+K"` (Cmd on macOS, Ctrl elsewhere). Modifiers must match exactly, and null or empty turns it off. A shortcut that types a character, such as `/`, is ignored while the user types in a field, and an unknown modifier turns the shortcut off with a console warning.
- **MokaCheckbox.DisplayOnly** draws the box and label with no input, for a row or menu item that owns the checked state.
- **MokaThemeProvider.Nonce** for a strict content security policy: every style element the provider writes carries it, and the provider's tokens move out of the inline `style` attribute.
- **MokaDockPanel.Scrollable** and **MokaDockContent.Scrollable**. With `false` the region clips instead of scrolling and a single child fills it, for content such as a terminal or an editor that scrolls itself.
- **MokaTree** keyboard and screen reader support: one item in the tab order, the arrow keys, Home and End to move, Right and Left to expand, collapse and step between parent and child, Enter or Space to act, the context-menu key for an item's `OnContextMenu`, and `aria-expanded`, `aria-selected` and `aria-multiselectable`.
- `SafeModuleInvokeAsync<T>` on `MokaComponentBase`, the value-returning twin of `SafeModuleInvokeVoidAsync`.

### Changed
- **MokaThemeProvider renders `moka.css` and the `:root` tokens itself** instead of through `<HeadContent>`. The head shows one `HeadContent` at a time, so any other one on the page, `MokaTabContainer`'s included, removed them, and a host without a `HeadOutlet` (MAUI Blazor Hybrid) never had them. A provider nested in another one now themes only its subtree and leaves the page-wide styles to the outermost.
- **Tab styles ship in the scoped CSS bundle.** A `MokaTabStrip` on its own, in MAUI or without prerendering is styled from the first paint. The strip, its context menu and the container share one set of rules driven by the `--moka-tab-*` custom properties, and the strip applies `TabTheme` itself.
- The tab strip's pin and close buttons are out of the tab order, and the close button now shows on the active tab as well as on hover.
- **Context menus close before the chosen item's action runs**, in `MokaContextMenu` and in the tab strip's built-in menu, so an action that awaits a dialog no longer leaves the menu open over it.
- **MokaCommandBar** adapts to narrow widths: the start zone shrinks and clips, the search box keeps at least 8rem, and below 640px the search moves to its own row.
- `MokaTable` with `ShowPagination="false"` shows every row. `ServerData` is then asked for page 1 with a page size that covers the whole result set.
- Items under a disabled `MokaTreeItem` are disabled too. They already ignored the mouse; they now also report `aria-disabled` and ignore keys.

### Removed
- `_content/Moka.Red.Navigation/moka-tabs.css`. Its styles are in the scoped bundle; remove any `<link>` to it.

### Fixed
- **MokaRadioGroup**: picking an option did not redraw the items (the group cascaded itself with `IsFixed`), the radios could not be reached or changed with the keyboard, the checked state was not exposed properly, the hidden inputs shared no `name`, and a click on a label selected twice. Items are now native radio inputs inside their labels.
- **MokaDialog**: the focus trap ignored `autofocus` and `data-autofocus` and moved focus that content had already placed inside the dialog. A dialog created open could take its scroll lock twice. After several dialogs closed at once, focus fell to the page instead of going back to where it started. A service prompt now starts in its text field, which has an accessible name.
- **MokaTable**: `ShowPagination="false"` hid the pager but still showed one page. Row keys had no effect since 0.1.9, so a sorted or filtered row was rebuilt rather than moved and lost its state. Rows that share an `ItemKey` now render unkeyed instead of making Blazor throw.
- **MokaSortable** threw on its next render when two items shared a key, which includes equal items without an `ItemKey` (a list of strings with a repeat).
- **MokaTagInput** edited the list passed to `Values` in place. Changes now arrive as a new list through `ValuesChanged`.
- **MokaSelect** could not show a `null` item as the selection; it showed the placeholder instead.
- **MokaCommandPalette** opened on any Ctrl or Cmd+K, with Shift or Alt too, and always cancelled the key's default action. With `ShowGroups` on, Enter ran whichever command sat at the highlighted position in registration order rather than the highlighted one.
- **Dock layout**: a change to a panel's parameters reached the grid one render late; collapsing a panel unmounted its content and lost its state; `makeResizable` split grid templates on whitespace, which broke tracks such as `minmax()`, `calc()`, `repeat()` and named lines.
- **MokaTabStrip**: used without `MokaTabContainer` it was partly unstyled and its context menu not styled at all. `TabTheme` colours and a tab's `ActiveColor` were mostly overridden by the strip's own stylesheet. `aria-selected` rendered with an empty value, and `draggable` did too, which browsers read as "auto", so drag reorder never started. Plugin context-menu items (`IMokaTabPlugin.GetContextMenuItems`) were never shown. The built-in menu had no menu roles and could not be used or closed from the keyboard.
- **MokaThemeProvider**: `AutoDetectColorScheme` ran through `eval`, which a policy without `'unsafe-eval'` blocks, never noticed the OS setting change, and wrote the detected theme into `Theme`, where the next parent render undid it.
- `MokaOnboarding` and `MokaTerminal` no longer use `eval`. Onboarding built its script around the step's selector, which a quote or backslash could break out of.
- **MokaBreadcrumb** separators were near invisible on dark surfaces.
- **MokaCommandBar**: on a narrow bar the search box spread over the breadcrumb.
- Eleven components used `--moka-line-height-normal`, which is not a token, so their line height fell back to the inherited one. `MokaSidebar Elevated` and the table's filter popup used a shadow token that does not exist, and the popover's click-outside backdrop had no z-index.

## [0.1.11] - 2026-09-18

### Added
- `moka-keys.js` in Core, the shared answer to two things Blazor cannot do in .NET: cancel the browser's default action for a single key, and tell a key pressed on an element from one that bubbled out of a control inside it. `bindActivation` makes Enter and Space click a focused element the way they click a button; `preventKeys` cancels the default action of chosen keys and still lets the component's handlers see them. `moka-drag.js` re-exports both.
- `SafeModuleInvokeVoidAsync` on `MokaComponentBase` and `MokaInputBase`: calls a function on the component's JS module and swallows the exceptions a lost circuit or prerendering throws.

### Fixed
- **MokaDialog** was not named by its title for screen readers. The title now labels the dialog through `aria-labelledby`. Attributes passed to `MokaDialog`, such as an `aria-label` for a dialog without a title, now land on the `role="dialog"` element instead of being dropped, and so does `Id`.
- **MokaDialog took focus late on its first open.** It imported its JS module only once it opened, and set up scroll lock and dragging before the focus trap, so keys went to the page behind it for a moment. The module now loads while the dialog is still closed, and the trap goes first.
- **MokaSelect had no accessible name.** `<label for>` cannot name its `role="combobox"` div, so the trigger now points `aria-labelledby` at the label, falling back to an `aria-label` you pass and then to the placeholder. The option list is named the same way and linked with `aria-controls`. `aria-expanded` now always reads `true` or `false`; Blazor dropped the attribute entirely while the list was closed.
- **MokaSelect keyboard use.** Space and the arrow keys also scrolled the page while the trigger had focus, and Enter in the search box submitted a surrounding form. A searchable select never moved focus into its search box, and Tab from the trigger closed the list, so the search could not be reached from the keyboard; focus now moves in when the list opens and returns to the field when Enter or Escape closes it. With `GroupBy`, the arrow keys followed the order of `Items` rather than the order on screen. Enter or Space on the clear or chip-remove button also opened the list.
- **MokaSelect screen reader support.** The highlighted option was never announced (no `aria-activedescendant`), selected options rendered `aria-selected` with an empty value, the search box sat inside the listbox, and groups had no names. A disabled select stayed in the tab order, and its clear and chip-remove buttons still worked.
- **MokaAutoComplete**: Enter to pick a suggestion also submitted a surrounding form. `aria-expanded` rendered as a bare attribute, the list had no id or label, and the highlighted suggestion was not announced. With nothing highlighted, Enter still submits the form.
- **MokaChat stopped accepting typing after the first character.** Its input cancelled every keydown once it held any text, where only Enter was meant to be cancelled. Now plain Enter sends, Shift+Enter adds a line, and Enter that confirms an IME composition no longer sends.
- **MokaListItem could not be reached with the keyboard.** Rows with `OnClick` or `OnContextMenu` are now tab stops with a focus ring and a `moka-list-item--interactive` class, and `MokaList` activates them on Enter and Space. Keys pressed in a button or input inside a row do not activate it, and Space does not scroll the page. Link rows put `role="listitem"` on the `<a>`, which hid the link role; it now sits on a wrapper.
- **MokaBentoItem** and **MokaGlassCard**: a clickable card's key handler also fired for Enter or Space pressed in a button or input inside the card, and Space scrolled the page. Static cards carried `tabindex="-1"`, so a click inside one focused the card. Clickable cards now show the focus ring.
- **MokaContextMenu**: the arrow keys, Home, End and Space also scrolled the page behind the menu, and screen readers were not told which item was highlighted.
- **MokaToastHost** and **MokaDialogHost** handled service events in `async void` methods and changed their state on the calling thread. A toast or dialog raised from a background thread could throw mid-render and take the app down. Both now apply each change on the renderer's thread and pass any failure to Blazor's error handling.

## [0.1.10] - 2026-09-13

### Changed
- **MokaChip** uses the same variants as `MokaButton`. `Variant` defaults to `Soft`, a tinted background; `Filled` is a tinted border that fills on hover, `Outlined` a full-color border, `Text` neither. A selected chip gets a colored fill, border and inner glow on any variant, and an uncolored chip takes the primary color when selected. Chips used to ignore `Variant` and render as a plain outline, so existing chips change appearance.
- MokaChip sizes and margins use spacing tokens, and its disabled state uses `--moka-opacity-disabled`.

## [0.1.9] - 2026-09-12

### Added
- **Context menu service.** `IMokaContextMenuService` and `MokaContextMenuHost` show one shared menu, registered by `AddMokaRed()`. `MokaTable.OnRowContextMenu`, `MokaKanbanBoard.OnCardContextMenu` and `MokaSortable.OnItemContextMenu` pass `MokaItemContextMenuArgs<T>`; `MokaListItem`, `MokaTreeItem` and `MokaMenuItem` gained `OnContextMenu`.
- **New components:** `MokaStatusDot`, `MokaSelectionBar` and `MokaDiffViewer` in Primitives; `MokaBootScreen`, `MokaCheatsheet` and `MokaSlashMenu` in Feedback. `moka-boot.css` in Core gives host pages a matching splash before Blazor starts.
- **Runtime theming:** `MokaTheme.WithAccent`, `WithDensity` and `WithFontScale`, with the `--moka-density` and `--moka-font-scale` tokens, the semantic `-dim` fills and `--moka-color-primary-glow-faint`.
- **Sticky pagination:** `MokaPagination.Sticky` and `StickyPosition`, and `MokaTable.StickyPagination`.
- **Forms validation is wired to `EditContext`.** `MokaInputBase<TValue>` exposes `ValidationMessages`, `HasValidationError` and `ValidationErrorText`. Eleven input components combine `ErrorText` with the EditContext result and emit the framework's `modified`/`valid`/`invalid` classes on their root element. DataAnnotations messages inside an `EditForm` were previously invisible across the whole library.
- **MokaBarcode** now implements Code 39, EAN-13, EAN-8 and UPC-A as real encoders, with check-digit computation and validation, per-format quiet zones, and human-readable text that includes the computed check digit.
- **MokaTable**: the filter row, inline cell editing, keyboard cell navigation, row drag-reordering and column resizing are all wired to UI. New `ReloadAsync()`, `MokaTableState.ColumnFilters` and `MokaTableExportContext.IsCompleteSet`.
- **MokaCheckbox** and **MokaSwitch** gained `ErrorText`.
- **MokaDialog** traps focus while open and restores it on close. `PromptAsync` gained a `configure` overload.
- **IMokaToastService.Toasts** exposes the live list so a late-mounting host does not lose toasts.
- **IMokaNotificationService.Push(MokaNotification)** makes `Icon` and `OnClick` reachable.
- **MokaCommand.Href** now navigates.
- **IMokaTabSessionState** gained `RemoveTabAsync(tabId, force)`, `ValueSerializer`, `ValueDeserializer` and `LastRestoreWarnings`.
- **MokaIconDefinition.Filled**, honoured by `MokaIcon`, so solid glyphs are distinct from their outline twins. 12 new icons.
- `prefers-reduced-motion` support across every animation.
- `Moka.Red.Data.Tests` project. Test count went from 286 to 371.
- The four `dotnet new` template options that did nothing (`noHttps`, `allInteractive`, `pwa`, `supportBrowser`) now work.

### Fixed
- **MokaChip** ignored `Color` unless the chip was selected, so the documented color examples rendered as plain gray chips. An unselected chip now takes the color on its border and text; selecting it still adds the tinted fill.
- **QR mask selection** was missing spec penalty rule 3 (the 1:1:3:1:1 finder lookalike, +40 each).
- **MokaMarquee never scrolled.** Its `animation-duration` used `calc(100vw / var(--speed) * 1s)`; CSS `calc` cannot divide a length by a length, so the declaration was dropped.
- **MokaTable** rendered a row-reorder header cell with no matching body cell, so every data row was one cell short. Also: `<Virtualize>` inside `<tbody>` without `SpacerElement="tr"`, an unchecked `ICollection<T>` cast, boxing that made expand rows never open for struct items, skeleton rows that ignored two columns, and `SelectedItems` being aliased rather than copied.
- **Only one dialog could ever be shown.** A second request overwrote the pending `TaskCompletionSource` and the first `await` never completed. Requests now queue. `Close(false)` resolved to `null` instead of `false`.
- **MokaScrollToTop** and **MokaCommandPalette** leaked JS listeners across component instances; either one's `dispose()` tore down the other's.
- **`lockBodyScroll`** had no reference counting, so the first of a stack of dialogs to close unlocked scrolling for all.
- **MokaSplitPane** and **MokaInfiniteScroll** built JS source by interpolating a caller-supplied `Id` into `eval`, with fallbacks that could measure an unrelated element.
- **MokaResizable**'s corner handle was rendered but never wired, and `MokaResizeResult` always reported `0` for one axis.
- **MokaTransferList** and **MokaCalendar** mutated internal state without a render, so checkbox toggles, search input and month navigation did nothing.
- **MokaCallout**'s five per-type icon colours and **MokaStat**'s three size variants used duplicate bare selectors, so only the last rule in each applied.
- **`.moka-dark`** did not override seven tokens, giving white-on-light text in a CSS-only dark toggle.
- **`.moka-thin-scrollbar`** thumb faded out on hover instead of in.
- **`ToCssClass`** hyphenated before every capital, so `EAN13` became `e-a-n13` and `UPC` became `u-p-c`.
- **`MokaResponsiveStyleBuilder`** ordered breakpoints by string, so `1024px` sorted before `768px` and the wider breakpoint lost the cascade.
- **`MokaIconDefinition.GetHashCode()`** threw on `default`. `Star`/`StarOutline` and `Heart`/`HeartOutline` had identical path data and rendered identically.
- **`downloadCsv`** ran `atob` over a UTF-8 base64 string, corrupting every non-ASCII CSV export.
- **Context menu**: the focus highlight landed on the wrong row when a divider was present, keyboard navigation did not work until the menu was clicked, submenus used a hardcoded `X + 200` offset with no viewport clamping, and nested backdrops swallowed clicks.
- **Tabs**: `TogglePin`'s two branches were identical, the three bulk-close methods were never called, `TabAdded` was never invoked, and `RestoreStateAsync` silently dropped most of `TabInfo`.
- **`SafeJsInvokeAsync`** now catches `ObjectDisposedException` and `OperationCanceledException`, both common during circuit teardown.
- Culture-dependent CSS lengths in `MokaSplitPane`, `MokaResizable`, `MokaDockPanel`, `MokaGridBackground` and `MokaConfetti`.
- Every raw inline `<svg>` outside the seven data-driven or animated exceptions converted to `MokaIcon`, and 17 hardcoded colours replaced with tokens (11 of them in `MokaMediaGallery`, whose lightbox rendered identically in light and dark). Doing so exposed 11 `.razor.css` rules that had been dead since an earlier icon migration, because Blazor CSS isolation scopes a selector to the last compound and a `MokaIcon`-rendered svg carries MokaIcon's scope. `MokaRating` now delegates to `MokaIcon` instead of hand-rendering its `Icon`/`FilledIcon` paths.

### Changed
- `MokaTextArea` moved from `MokaVisualInputBase<string>` to `MokaTextInputBase<string>`.
- `MokaTextField` routes `@oninput` through the base's debounce, so `DebounceDelay` works.
- `MokaSelect` no longer mutates the caller's `SelectedValues` list in place.
- `MokaCommandPaletteService` is thread-safe and dictionary-backed; `IsOpen`'s setter raises `OnToggle`.
- `MokaFieldWrapper.Size` is applied instead of ignored.
- `MokaNumericField` and `MokaPasswordField` stopped borrowing `MokaTextField`'s class names, which were scoped behind `::deep` and never matched.
- Dependencies: xunit.v3 4.0.0, xunit.runner.visualstudio 4.0.0, Microsoft.NET.Test.Sdk 18.10.0, bunit 2.10.3, ASP.NET Core Components 9.0.20 / 10.0.12. Tests now run on Microsoft.Testing.Platform via `global.json`.

### Removed
- **`MokaSortable.Group`** and the `window._mokaSortableGroups` registry. Cross-list drag was registered but never implemented.
- **`MokaPopupBase`** and its `PopupPosition` enum, **`MokaDataComponentBase<TItem>`**, **`MokaContainerBase`**. All three were public API with zero inheritors.
- `moka-dialog.js` `dispose()`; `registerShortcut`/`dispose` in `moka-command-palette.js` now take a handle.
- Seven empty `.gitkeep` placeholder folders.
- Bootstrap from the WasmApp sample.

### Breaking
- The three deleted base classes are public API in 0.1.8.
- `MokaSortable.Group` removed.
- `MokaNotification.Read` is `init`-only.
- `TabGroupInfo.BorderPosition` is now `BorderPosition?` so "unset" is distinguishable from an explicit `Left`.
- `IMokaTabSessionState<TValue>`, `IMokaToastService`, `IMokaNotificationService` and `IMokaDialogService` gained members. External implementers break; callers do not.
- `MokaContextMenuTrigger` routes through `IMokaContextMenuService` when a `MokaContextMenuHost` is mounted, so only one menu is open at a time.
- `MokaTabContainer.TabRemoved` now fires for every removal path, not just the close button.
- JS module signatures: `trapFocus`/`releaseFocus`, `registerShortcut`/`dispose`, `initAllColumnResize`, `constrainContextMenu`.
- CSS variable `--moka-marquee-speed` replaced by `--moka-marquee-duration`.

## [0.1.8] - 2026-04-11

### Fixed
- **MokaKanbanBoard** - `ItemTemplate` is now optional (nullable). When omitted, items render as their `ToString()` value. Previously crashed with NullReferenceException.
- **MokaKanbanBoard** - `ColumnWidth` is now nullable; avoids invalid `width: ; min-width: ;` inline styles when unset.
- **Docs preview host** - registered `AddMokaRed()` services in `Program.cs` to fix `IMokaToastService` injection error.
- **Docs preview host** - removed 404 references to non-existent `moka-reset.css` and `moka-tokens.css` (merged into `moka.css`).
- **Docs** - fixed 19 compilation errors in preview code blocks: record constructor syntax, wrong type names, wrong enum types, wrong icon category paths.

## [0.1.7] - 2026-04-10

### Added
- **Matrix dark theme** - complete overhaul of the dark palette: `#060608` background, `#0c0c10` surface, red-tinted borders (`rgba(239,83,80,0.06-0.24)`), glow rings instead of drop shadows, Inter + JetBrains Mono font stacks, 4/8/10/12px radius scale, 120/150/200ms transitions.
- **New palette tokens** - `SurfaceHover`, `Surface2`, `Surface3`, `PrimaryGlow`, `PrimaryGlowMd`, `PrimaryGlowStrong`, `PrimaryBorder`, `PrimaryBorderDim`, `OnSurfaceTertiary`, `OnSurfaceQuaternary`.
- **New CSS tokens** - `--moka-focus-ring`, `--moka-selected-glow`, `--moka-color-surface-hover`, `--moka-color-surface-2`, `--moka-color-surface-3`, `--moka-color-primary-glow*`, `--moka-color-primary-border*`, `--moka-color-on-surface-tertiary`, `--moka-color-on-surface-quaternary`.
- **MokaGridBackground** - decorative container with 6 grid patterns (Lines, Dots, Dashed, Cross, DiagonalLines, Honeycomb), fade edges, center glow highlight, customizable cell size/color/opacity.
- **MokaRetroGrid** - perspective vanishing-point grid with animated scroll, glowing horizon line, configurable angle/perspective/cell size.
- **MokaMeteors** - animated shooting star streaks with bright head dots, fading tails, thickness variation, configurable count/angle/color.
- **MokaOrbitingIcons** - icons revolving around center content with counter-rotation, orbit path ring, pause/reverse support.
- **MokaGlassCard** - glassmorphism card with backdrop-filter blur, translucent tint, optional glow border, keyboard accessible.
- **MokaBentoGrid** + **MokaBentoItem** - asymmetric bento-box grid layout with column/row spanning, clickable items, keyboard accessible.
- **MokaGridPattern** enum - Lines, Dots, Dashed, Cross, DiagonalLines, Honeycomb.
- Documentation pages for all 6 new components.

### Changed
- **Button CSS** - uppercase labels with `letter-spacing: 0.08em`, transparent backgrounds with colored border accents, glow hover/active states. All variants (filled, outlined, text, soft) updated.
- **Card CSS** - red-tinted borders, glow on hover instead of translateY, uppercase micro-label titles.
- **TextField CSS** - red-glow focus ring (`--moka-focus-ring`), monospace placeholders.
- **Dialog CSS** - backdrop blur, red-tinted border, uppercase header titles.
- **Toast CSS** - severity-colored glow shadows per toast type.
- **List CSS** - inset glow on selected items, surface-hover on hover.
- **Chip CSS** - uppercase labels, square radii (not pills), glow focus ring.
- **Accordion, Popover, Sidebar, Alert** - updated to matrix aesthetic.
- **Scrollbar styling** - uses red-tinted `--moka-color-primary-border` thumb color.

### Fixed
- **OrbitingIcons** - removed unnecessary `::deep` CSS selectors; uses scoped `__icon-wrap` div instead.
- **GlassCard/BentoItem** - added `role="button"`, `tabindex="0"`, and Enter/Space keyboard handlers for accessibility.
- **Hardcoded `10px` font sizes** - replaced with `var(--moka-font-size-xs)` in Card, GlassCard, BentoItem.
- **Meteors CSS** - replaced hardcoded `#ef5350` fallbacks with `var(--moka-color-primary)`.
- **Docs: progress.md** - fixed `Rounded` → `RoundedEnds` parameter name.
- **Docs: forms.md** - fixed `<MokaRadio>` → `<MokaRadioItem>` component name.
- **Docs: theme-switcher.md** - fixed outdated `#121212` → `#060608` dark palette color.

## [0.1.6] - 2026-04-08

### 🐛 Fixed
- **Actually** strips the implicit `Microsoft.AspNetCore.App` `FrameworkReference` from
  packed library nuspecs via a build-time `<Target BeforeTargets="ProcessFrameworkReferences">`
  in `Directory.Build.targets`. The 0.1.5 release intended this fix but only added the
  `Microsoft.AspNetCore.Components.Web` `PackageReference` substitution - the underlying
  `FrameworkReference` was still being implicitly added by the SDK and propagated into
  the published nuspecs, so consumers PackageReferencing Moka.Red from a Blazor WebAssembly
  app still hit `NETSDK1082` ("no runtime pack for browser-wasm"). Verified by inspecting
  `Moka.Red.0.1.6.nupkg`'s nuspec - no `<frameworkReferences>` group present.

### 🔧 Changed
- `docs/mokadocs.yaml` - drops the explicit `previewHost`, `references`, and
  `stylesheets` plugin options in favor of the new `library: Moka.Red@0.1.6` shape.
  The mokadocs-blazor-preview plugin (v3.x) auto-discovers / scaffolds / publishes
  the docs preview-host project transparently. Removes the cross-repo path that was
  pointing at the sibling `Moka.BlazorRepl` repo.
- Deletes `nuget.config` - restores default behavior of using only the global
  `nuget.org` source.

## [0.1.5] - 2026-04-05

### 🐛 Fixed
- Replaced `FrameworkReference` to `Microsoft.AspNetCore.App` with `PackageReference` to `Microsoft.AspNetCore.Components.Web` across all 12 library projects - fixes NETSDK1082 errors when consumers reference Moka.Red from Blazor WebAssembly projects

### 🔧 Changed
- Removed WASM workaround from `Directory.Build.targets` and WasmApp sample - no longer needed

## [0.1.4] - 2026-04-05

### ✨ New Components (55+)
- **Motion**: MokaFadeIn, MokaSlideIn, MokaScaleIn, MokaStagger, MokaTypewriter - CSS animation wrappers
- **Forms**: MokaCalendar, MokaColorWheel, MokaColorInput, MokaDateRangePicker, MokaInputGroup, MokaKnob, MokaIpAddressInput (IPv4+IPv6), MokaMacAddressInput, MokaPinInput, MokaPasswordStrength, MokaSchedulePicker, MokaToggleGroup, MokaTreeSelect, MokaFormBuilder (visual form designer with JSON/Razor export)
- **Primitives**: MokaTag, MokaSteps, MokaCodeBlock, MokaConfetti, MokaDataList, MokaFloatingActionButton, MokaGauge, MokaInfiniteCarousel, MokaKanbanBoard, MokaKeyValue, MokaLogViewer, MokaMarquee, MokaMeter, MokaNotice, MokaNumberTicker, MokaOrganizationChart, MokaParallax, MokaReveal, MokaSplitButton, MokaSwipeActions, MokaTerminal, MokaThemeSwitcher, MokaTransferList
- **Feedback**: MokaCookieConsent, MokaDrawer, MokaHoverCard, MokaOnboarding, MokaWizard, MokaNotificationBell
- **Layout**: MokaSplitPane
- **Navigation**: MokaCommandBar
- **Data**: MokaInfiniteScroll
- **Diagnostics**: NetworkPanel, ComponentTreePanel, MemoryPanel (3 new overlay panels, 10 total)

### 🏗️ Architecture
- `MokaSegmentedInputBase` - shared base class for OTP, PIN, IPv4, IPv6, MAC inputs
- `MokaVisualComponentBase` properties (Size, Variant, Color, Disabled, SizeValue) now `virtual` - subclasses use `override` for different defaults
- CssBuilder/StyleBuilder use inline `string[8]` array instead of `List<string>` - zero container allocation
- `MokaEnumHelpers.ToCssClass<TEnum>` cached via `ConcurrentDictionary` - zero allocation after warmup
- `GetJsModuleAsync` thread-safe via `SemaphoreSlim` double-checked locking
- `_parametersChanged` marked `volatile` for thread safety
- Shadow strings extracted as `const` fields - compile-time interned

### 🎨 Theming
- `ToCssVariables()` now generates ALL 90+ tokens (was 66) - added transitions, heights, z-index, semantic state tokens
- Theme CSS injected at `:root` via `<style>` tag - external libraries can now consume `--moka-*` tokens
- `.moka-dark` CSS overrides in `moka.css` for pure-CSS dark mode targeting
- Fluent `With*` API: `MokaTheme.Light.WithPrimary("#1976d2")`, `.WithFontFamily()`, `.WithDark()`
- `AutoDetectColorScheme` parameter on `MokaThemeProvider` - auto-detects OS `prefers-color-scheme`
- ThemeGen live preview fixed - now uses inline style instead of nested `MokaThemeProvider`

### 🧹 CSS Audit
- 9 shadow tokens (`--moka-shadow-0` through `--moka-shadow-4`, popup, popup-lg, modal, subtle)
- 211+ redundant `var(--moka-token, #hex)` inline fallbacks removed across 39 files
- Shimmer `@keyframes` deduplicated to single definition in `moka.css`
- Inline SVGs in MokaNotificationCenter replaced with `MokaIcon`
- CSS chevron hacks in Panel/Card/DockPanel replaced with `MokaIcon`
- Hardcoded font-size, gap, padding, border-radius, transition values replaced with tokens across 50+ files
- Hardcoded disabled opacity replaced with `var(--moka-opacity-disabled)` in 7 files
- Shared `.moka-thin-scrollbar` and `.moka-hide-scrollbar` utility classes

### 📦 Consumer Onboarding
- Single `AddMokaRed()` call registers all services (theme + feedback)
- `MokaThemeProvider` auto-injects `moka.css` via `<HeadContent>` - zero manual CSS links
- Merged `moka-reset.css` + `moka-tokens.css` + `moka-text.css` into single `moka.css`
- Blazor WebAssembly sample app proving WASM compatibility

### 🐛 Fixed
- `MokaSegmentedControl` both tabs showing active - removed `IsFixed="true"` from `CascadingValue`
- `MokaTag` runtime `InvalidOperationException` - removed `new` on `[Parameter]`, use `override`
- `MokaThemeProvider` `IsFixed="true"` prevented theme changes from cascading
- `MokaTooltip` missing `CssClass` override - `Class` parameter wasn't applied
- `MokaDialog`, `MokaAccordionItem`, `MokaRadioItem` using private CSS class instead of `CssClass` override
- `MokaProgress` changed to `MokaVisualComponentBase`, renamed `Rounded` to `RoundedEnds`
- Missing `ShouldRender()` on MokaKanbanBoard, MokaAlert, MokaTreeSelect
- FAB demo floating over viewport - use `position:absolute` in container
- 25 `NoWarn` suppressions removed by fixing actual code issues

### 📖 Documentation
- 55+ new component doc pages (80+ total)
- Consumer `_Imports.razor` convenience guide
- `mokadocs.yaml` navigation updated for all new components
- DevApp sidebar: All/Categories segmented toggle with 130+ component links with anchor scrolling

### 🧪 Testing
- 222 tests across 7 projects (was 124 across 2)
- 16 benchmarks across 3 classes
- Blazor WASM sample app

