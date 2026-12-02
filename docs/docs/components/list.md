---
title: List
description: Vertical list of rows with icons, secondary text, end content, links and keyboard-accessible click handling.
order: 87
---

# List

`MokaList` is a vertical list of `MokaListItem` rows. A row shows an optional icon, a primary and a secondary line of text, and trailing content. It can be static, a link (`Href`) or clickable (`OnClick`).

## MokaList Parameters

| Name | Type | Default | Description |
|------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | -- | The `MokaListItem` rows |
| `Dense` | `bool` | `true` | Tighter vertical padding |
| `Bordered` | `bool` | `false` | Border and rounded corners around the list |
| `Hoverable` | `bool` | `true` | Highlights rows on hover |
| `RowStyle` | `MokaListRowStyle` | `Standard` | `Tree` sizes the rows like `MokaTree`'s, for a list that sits with a tree in one sidebar. See [Rows that match a tree](#rows-that-match-a-tree) |
| `EndFit` | `MokaListEndFit` | `Keep` | Who gives way in a narrow row: `Keep` cuts the text, `Wrap` puts the text first and `Share` cuts both. See [Text first](#text-first) |
| `WrapSecondaryText` | `bool` | `false` | Every row's `SecondaryText` wraps onto more lines rather than ending in an ellipsis. A row's own `WrapSecondaryText` wins. See [Descriptions that wrap](#descriptions-that-wrap) |

## MokaListItem Parameters

| Name | Type | Default | Description |
|------|------|---------|-------------|
| `Text` | `string?` | -- | Primary line |
| `SecondaryText` | `string?` | -- | Smaller second line, one line ending in an ellipsis unless it wraps |
| `SecondaryKind` | `MokaTextKind` | `Fact` | `Help` when `SecondaryText` says what the row is for, so a theme with descriptions turned off hides it. See [Help and Facts](/getting-started/theming#help-and-facts) |
| `WrapSecondaryText` | `bool?` | `null` | `true` wraps `SecondaryText` onto more lines, `false` keeps it to one; null follows the list's `WrapSecondaryText` |
| `Timestamp` | `DateTimeOffset?` | `null` | A moment that tells the row apart, such as when a file arrived. Ends the second line, after `SecondaryText`, as "3 minutes ago", kept current, with the date and time in a tooltip. See [When Each Row Happened](#when-each-row-happened) (0.14.2) |
| `TimestampWords` | `Func<TimeSpan, string>?` | `null` | Writes `Timestamp` in place of the English words, given how long ago it was, negative for a moment to come |
| `Icon` | `MokaIconDefinition?` | -- | Leading icon |
| `IconContent` | `RenderFragment?` | -- | Anything in the leading icon's place, such as an emoji, a small picture or a `MokaIdenticon`, in the icon's box and spacing; something bigger, such as an avatar, widens the box. Wins over `Icon`; hidden from screen readers like the icon |
| `IconColor` | `string?` | -- | The leading icon's color: hex, a keyword or a color function such as `var()` |
| `Label` | `MokaLabelColor?` | -- | A color someone gave the item. By default the icon, or `IconContent`, takes it, and an item with no icon gets a dot before its name. `IconColor` wins on the icon |
| `LabelMark` | `MokaLabelMark` | `Icon` | How `Label` shows: `Icon`, `TintedIcon` (also a soft fill inside an outline icon) or `Dot` (a dot before the name, the icon keeps its color) |
| `EndIcon` | `MokaIconDefinition?` | -- | Trailing icon, shown when `EndContent` is not set |
| `EndContent` | `RenderFragment?` | -- | Trailing content such as a badge, switch or button |
| `ChildContent` | `RenderFragment?` | -- | Extra content under the text |
| `Href` | `string?` | -- | Renders the row as a link. A `javascript:`, `vbscript:` or `data:` URL is not rendered: the row stays a plain row |
| `Target` | `string?` | -- | Where `Href` opens: `_blank` for a new tab, or a window's name. Such a link gets `rel="noopener noreferrer"`, an external-link mark after its text and `NewTabText` for screen readers. See [Links](#links) |
| `NewTabText` | `string` | `"opens in a new tab"` | What screen readers hear after the row's text when its `Target` opens another tab, after a comma |
| `OnClick` | `EventCallback<MouseEventArgs>` | -- | Makes the row clickable |
| `OnContextMenu` | `EventCallback<MouseEventArgs>` | -- | Right-click handler. Suppresses the browser's own menu |
| `Active` | `bool` | `false` | Selected styling |
| `Divider` | `bool` | `false` | Line under the row |
| `Disabled` | `bool` | `false` | Dims the row and ignores clicks and keys |

## Basic List

```blazor-preview
<MokaList Bordered>
    <MokaListItem Text="Inbox" SecondaryText="5 unread messages" Icon="MokaIcons.Content.Filter" />
    <MokaListItem Text="Drafts" SecondaryText="2 drafts" Icon="MokaIcons.File.Document" Divider />
    <MokaListItem Text="Sent" Icon="MokaIcons.Navigation.ArrowRight" />
    <MokaListItem Text="Trash" Icon="MokaIcons.Action.Delete" Disabled />
</MokaList>
```

## Active Row and End Content

```blazor-preview
<MokaList Bordered>
    <MokaListItem Text="Dashboard" Icon="MokaIcons.Navigation.Home" Active />
    <MokaListItem Text="Settings" Icon="MokaIcons.Action.Settings" EndIcon="MokaIcons.Navigation.ChevronRight" />
    <MokaListItem Text="Profile" Icon="MokaIcons.Toggle.Eye">
        <EndContent>
            <MokaAttribute Size="MokaSize.Xs" Color="MokaColor.Success" Variant="MokaVariant.Soft">Online</MokaAttribute>
        </EndContent>
    </MokaListItem>
</MokaList>
```

## Anything Where the Icon Sits

`IconContent` takes the leading icon's place at the same size and spacing, for an emoji, a small picture or a
`MokaIdenticon`. A picture or an `svg` fills the icon's box, and text, with the `span` or `i` an emoji or an icon font
comes in, is set at the icon's size there. A box bigger than the icon, such as a `MokaAvatar`, widens the icon's box to
its own size rather than spilling over the text, so that row's text starts further along; a box the icon's size or
smaller keeps the icon's box, so mixed rows stay aligned. Give a component that has a size of its own, such as
`MokaIdenticon`, the icon's size (`SizeValue="16px"`, 14px under `RowStyle="Tree"`) to keep its row in line with the
others.

```razor
<MokaList>
    <MokaListItem Text="Reading list" Icon="MokaIcons.File.Folder" />
    <MokaListItem Text="Garden plans">
        <IconContent>&#x1F331;</IconContent>
    </MokaListItem>
    <MokaListItem Text="Dana Kim" SecondaryText="dana@example.com">
        <IconContent><MokaIdenticon Value="dana@example.com" SizeValue="16px" /></IconContent>
    </MokaListItem>
    <MokaListItem Text="Sam Lee" SecondaryText="Can edit">
        <IconContent><MokaAvatar Initials="SL" Size="MokaSize.Sm" /></IconContent>
    </MokaListItem>
</MokaList>
```

## Descriptions That Wrap

`SecondaryText` stays on one line and ends in an ellipsis. `WrapSecondaryText` lets it take as many lines as it needs,
a word longer than the row, such as a path, breaking inside it. Set it on `MokaList` for every row, or on a row; a row's
own setting wins either way, so `WrapSecondaryText="false"` keeps one row to a line in a list that wraps.

```blazor-preview
<div style="max-width: 18rem;">
    <MokaList Bordered WrapSecondaryText>
        <MokaListItem Text="Nightly backup" Icon="MokaIcons.File.DatabaseBackup"
                      SecondaryText="Copied 1,204 files to the backup server in 3 minutes, 2 skipped" />
        <MokaListItem Text="Share" Icon="MokaIcons.File.Folder" SecondaryText="/mnt/storage/shares/projects/quarterly-reports" />
    </MokaList>
</div>
```

## When Each Row Happened

`Timestamp` ends the second line with how long ago something happened, so two rows for the same file can be told apart.
It follows `SecondaryText` after a dot and keeps itself current, with the date and time in a tooltip. On one line the
description gives way to its ellipsis and the time stays whole; when descriptions wrap, the time follows the last word.
With `SecondaryKind="Help"` and descriptions turned off, the description and its dot hide and the time stays.

```blazor-preview
<div style="max-width: 22rem;">
    <MokaList Bordered>
        <MokaListItem Text="photo.jpg" Icon="MokaIcons.File.FileImage" SecondaryText="From Laptop · 2.1 MB"
                      Timestamp="DateTimeOffset.Now.AddMinutes(-42)" />
        <MokaListItem Text="photo.jpg" Icon="MokaIcons.File.FileImage" SecondaryText="From Laptop · 2.1 MB"
                      Timestamp="DateTimeOffset.Now.AddMinutes(-3)" />
    </MokaList>
</div>
```

A row whose list draws again draws again too, as a row with an `Icon` already does: Blazor can't tell that a
`DateTimeOffset` or an icon hasn't changed. The time itself redraws only when its words change, on one timer shared
by every time on the page.

## Label Colors

`Label` takes a [label color](/getting-started/label-colors), for lists, libraries and folders people color themselves. An item with an icon shows the label on its icon; one without gets a small dot before its name, the quietest way to show it. `LabelMark` picks: `Icon`, `TintedIcon` for the look of a colored folder, or `Dot`, which keeps the icon's own color.

```razor
<MokaList>
    <MokaListItem Text="Reading list" Label="MokaLabelColor.Indigo" />
    <MokaListItem Text="Garden plans" Label="MokaLabelColor.Orange" />
    <MokaListItem Text="Photos" Icon="MokaIcons.File.Folder" Label="MokaLabelColor.Blue" LabelMark="MokaLabelMark.TintedIcon" />
</MokaList>
```

## Text first

In a narrow row the text and the end content share what's left. `EndFit` decides who gives way:

| `EndFit` | What happens |
|----------|--------------|
| `Keep` (the default) | The end content keeps its width and the text is cut with an ellipsis |
| `Wrap` | The end content gives up its room first, wrapping down to its longest word, and only then is the text cut |
| `Share` | The text and the end content give way together, each in proportion to its width, both cut with an ellipsis |

```blazor-preview
<div style="max-width: 15rem;">
    <MokaList EndFit="MokaListEndFit.Wrap" Bordered>
        <MokaListItem Text="home-assistant">
            <EndContent><span>Running, 2 days</span></EndContent>
        </MokaListItem>
    </MokaList>
</div>
```

`Wrap` weighs the end content's `flex-shrink` a hundred times the text's, so it shrinks first; with `Wrap` and `Share` the text's own width is its starting size. Up to 0.12.11 a list always kept the end content whole.

## Rows That Match a Tree

A sidebar often has a list of places above a tree of folders. `RowStyle="MokaListRowStyle.Tree"` sizes the list's rows like `MokaTree`'s: its text size and regular weight, its smaller icon, its row height and rounded hover, and its indent, the icon set in past the tree's toggle column. The list's icons and names then line up with the tree's top level, and the two read as one sidebar. The current row looks like the tree's selected row. `Dense` doesn't apply to these rows.

```razor
<MokaList RowStyle="MokaListRowStyle.Tree">
    <MokaListItem Text="Recent" Icon="MokaIcons.Action.History" Active OnClick="ShowRecent" />
    <MokaListItem Text="Starred" Icon="MokaIcons.Toggle.Star" OnClick="ShowStarred" />
</MokaList>
<MokaCaption Micro>Libraries</MokaCaption>
<MokaTree>
    <MokaTreeItem Text="Photos" Icon="MokaIcons.Content.Book" />
    <MokaTreeItem Text="Work" Icon="MokaIcons.Content.Book" />
</MokaTree>
```

## Clickable Rows

Rows with `OnClick` work from the keyboard. Tab moves between them, and Enter or Space activates the focused row, the same as a button.

```blazor-preview
@code {
    string _selected = "none";
}

<MokaList Bordered>
    <MokaListItem Text="Inbox" Icon="MokaIcons.Content.Filter" OnClick="@(() => _selected = "Inbox")" />
    <MokaListItem Text="Drafts" Icon="MokaIcons.File.Document" OnClick="@(() => _selected = "Drafts")" />
    <MokaListItem Text="Trash" Icon="MokaIcons.Action.Delete" Disabled OnClick="@(() => _selected = "Trash")" />
</MokaList>

<p>Selected: @_selected</p>
```

A click on a button inside a row also reaches the row's `OnClick`, whether it came from the mouse or the keyboard. Stop it at the button when the two do different things:

```razor
<MokaListItem Text="Drafts" OnClick="OpenDrafts">
    <EndContent>
        <span @onclick:stopPropagation="true">
            <MokaButton Size="MokaSize.Xs" Variant="MokaVariant.Text" OnClick="ArchiveDrafts">Archive</MokaButton>
        </span>
    </EndContent>
</MokaListItem>
```

## Links

`Href` renders the row as an anchor, so it keeps the browser's link behavior: Enter follows it, and middle-click opens it in a new tab.

```blazor-preview
<MokaList Bordered>
    <MokaListItem Text="Getting started" Href="#" Icon="MokaIcons.File.Document" />
    <MokaListItem Text="Components" Href="#" Icon="MokaIcons.Navigation.Home" />
</MokaList>
```

`Target="_blank"`, or a window's name, opens the row in another tab, for a page outside the app. The link gets
`rel="noopener noreferrer"`, so the page it opens can't reach this one through `window.opener` and isn't told the address it
came from, and a small external-link mark after its text, before `EndContent`. Screen readers hear ", opens in a new tab"
after the text (`NewTabText`). A disabled row drops `target` and `rel` with its `href` and keeps the mark. The list's own
Enter and Space handling covers only clickable rows that aren't links, so Enter follows a link row once, the browser's way.

```razor
<MokaList Bordered>
    <MokaListItem Text="Status page" Href="https://status.example.com" Target="_blank" Icon="MokaIcons.Status.Info" />
    <MokaListItem Text="Invoices" Href="/invoices" Icon="MokaIcons.File.Document" />
</MokaList>
```

## Accessibility

- The list has `role="list"` and each row has `role="listitem"`. A link row keeps its link role: the listitem role sits on a wrapper around the `<a>`.
- Rows with `OnClick` or `OnContextMenu` join the tab order and show the focus ring. Static and disabled rows stay out of it.
- Enter and Space only act on the focused row itself. Keys pressed in a button or an input inside a row are left alone, and Space does not scroll the page.
- The keys are handled by the `MokaList`, with one listener for all of its rows, so a clickable `MokaListItem` needs a `MokaList` parent. On its own it does not take focus.
- The menu key or Shift+F10 on a focused row fires `OnContextMenu`.
