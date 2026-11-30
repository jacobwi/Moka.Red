---
title: Bento Grid
description: Asymmetric grid layout where items can span multiple rows and columns for dashboard and feature layouts.
order: 86
---

# Bento Grid

`MokaBentoGrid` and `MokaBentoItem` create an asymmetric grid layout inspired by bento box designs. Items can span multiple rows and columns, making it ideal for feature showcases, dashboards, and marketing layouts. With `Board` set, the grid is a board of cards the person reorders, resizes and hides (see [Board customizing](#board-customizing)).

## Setup

```razor
@using Moka.Red.Layout.BentoGrid
```

## MokaBentoGrid Parameters

| Name | Type | Default | Description |
|------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | - | `MokaBentoItem` children. Not drawn on a board |
| `Columns` | `int` | `4` | Number of grid columns, each an equal share of the width. Not used on a board |
| `MinColumn` | `string?` | - | The narrowest a column may get, such as `"16rem"` or `"var(--tile-min)"`: as many columns as fit. Overrides `Columns`. Not used on a board |
| `Gap` | `MokaSpacingScale` | `Md` | Gap between items. Not used on a board |
| `GapValue` | `string?` | - | Custom gap value (overrides `Gap`). Not used on a board |
| `RowHeight` | `string` | `"auto"` | Grid row height. Not used on a board |
| `MinRowHeight` | `string` | `"120px"` | Minimum row height. Not used on a board |
| `Board` | `IReadOnlyList<MokaBoardCard>?` | - | Makes the grid a board: its cards in order, hidden ones included |
| `BoardChanged` | `EventCallback<IReadOnlyList<MokaBoardCard>>` | - | Raised with the whole new layout after every change |
| `CardTemplate` | `RenderFragment<MokaBoardCard>?` | - | Draws one card. Put a `MokaBentoItem` with `Card` in it |
| `DefaultBoard` | `IReadOnlyList<MokaBoardCard>?` | - | What "Back to the default" puts back. Without it there is no such button |
| `Customizing` | `bool` | `false` | Customize mode: tools on each card, the tray of hidden cards, and the bar with "Done" |
| `CustomizingChanged` | `EventCallback<bool>` | - | Raised when "Done" ends customize mode |
| `CardTitle` | `Func<string, string>?` | - | Names a card by its id, for the tray and for a card with no `Title`. Default: the id |
| `CustomizeContent` | `RenderFragment?` | - | At the start of the customize bar, such as whether the last change was saved |
| `DoneText` | `string` | `"Done"` | Text of the button that ends customize mode |
| `ResetText` | `string` | `"Back to the default"` | Text of the button that puts `DefaultBoard` back |
| `TrayLabel` | `string` | `"Hidden"` | The label over the tray of hidden cards |
| `TrayEmptyText` | `string` | `"Nothing hidden"` | What the tray says when no card is hidden |
| `StretchCards` | `bool` | `false` | On a board, cards in one row are as tall as the tallest of them. Off, each card is as tall as its content |
| `Flow` | `MokaBoardFlow` | `Dense` | How a board lays out its cards: `Dense` on a grid, where a later card moves up into a hole, or `Rows`, which keeps their order and lets the cards of a row grow to fill it. Not used without a board |

`MokaBentoGrid` inherits from `MokaVisualComponentBase` (see [Base Classes](../api/base-classes)). `Class`, `Style`, `Id`, other attributes, `Margin`, `Padding` and `Rounded` land on the grid, on a board too. `Size`, `SizeValue`, `Color`, `Variant` and `Disabled` have no effect on it.

## MokaBentoItem Parameters

| Name | Type | Default | Description |
|------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | - | Item content |
| `ColSpan` | `int` | `1` | Number of columns to span, no more than fit with `MinColumn`. Not used on a card |
| `RowSpan` | `int` | `1` | Number of rows to span. Not used on a card |
| `ColStart` | `int?` | - | Explicit column start position, moved back to the last column that fits with `MinColumn` |
| `RowStart` | `int?` | - | Explicit row start position |
| `Title` | `string?` | - | Item title. On a card, the card's name in its head |
| `Description` | `string?` | - | Item description text |
| `DescriptionKind` | `MokaTextKind` | `Fact` | `Help` when `Description` says what the item is for, so a theme with descriptions turned off hides it. See [Help and Facts](/getting-started/theming#help-and-facts) |
| `Clickable` | `bool` | `false` | Makes the item a button: hover effect, pointer cursor, tab stop, Enter and Space |
| `OnClick` | `EventCallback` | - | Click callback |
| `Card` | `MokaBoardCard?` | - | The board card this item draws. Sets its size, and adds its tools while the board is customized |
| `Icon` | `MokaIconDefinition?` | - | An icon in the head, before the title |
| `IconContent` | `RenderFragment?` | - | Anything drawn in the icon's place, such as a small picture or an identicon, in the icon's 16 px box. Wins over `Icon` and is hidden from screen readers |
| `Source` | `string?` | - | A small tag after the title saying where the card comes from, such as "Plugin" |
| `Href` | `string?` | - | Where the head's Open link goes. Without it there is no link |
| `OpenText` | `string` | `"Open"` | Text of the head's Open link |
| `Target` | `string?` | - | Where the Open link opens, such as `_blank`. Only used with `Href`. One that opens another tab gets `rel="noopener noreferrer"`, and the link's name ends in `NewTabText` |
| `NewTabText` | `string` | `"opens in a new tab"` | What screen readers hear after `OpenText`, after a comma, when `Target` opens another tab |
| `EndContent` | `RenderFragment?` | - | Content at the end of the head, before the Open link, such as a count or a status dot |

Setting `Card`, `Icon`, `IconContent`, `Source`, `Href` or `EndContent` gives the item a head: the icon, the title in 14 px, the source tag, the end content and the Open link in one row. Without any of them the item renders as it always has.

## Basic Bento Layout

```blazor-preview
<MokaBentoGrid Columns="3">
    <MokaBentoItem ColSpan="2" Title="Feature One" Description="Spans two columns">
        Main feature content here.
    </MokaBentoItem>
    <MokaBentoItem Title="Metric">
        <MokaStat Title="Users" Value="1,234" />
    </MokaBentoItem>
    <MokaBentoItem Title="Item A">Detail A</MokaBentoItem>
    <MokaBentoItem Title="Item B">Detail B</MokaBentoItem>
    <MokaBentoItem Title="Item C">Detail C</MokaBentoItem>
</MokaBentoGrid>
```

## Multi-Row Spanning

```blazor-preview
<MokaBentoGrid Columns="4" MinRowHeight="100px">
    <MokaBentoItem ColSpan="2" RowSpan="2" Title="Hero Block">
        This item spans 2 columns and 2 rows.
    </MokaBentoItem>
    <MokaBentoItem Title="Top Right 1">Small cell</MokaBentoItem>
    <MokaBentoItem Title="Top Right 2">Small cell</MokaBentoItem>
    <MokaBentoItem Title="Bottom Right 1">Small cell</MokaBentoItem>
    <MokaBentoItem Title="Bottom Right 2">Small cell</MokaBentoItem>
</MokaBentoGrid>
```

## Columns that follow the width

Every column takes an equal share of the width (`minmax(0, 1fr)`), so content wider than its column, such as a long
word, a table or a picture, is cut at the item's edge instead of widening its column and pushing the grid past its own.
(They used to be `1fr`, which grows to fit its content.)

`MinColumn` lets the width decide how many columns there are: as many as fit at that width, sharing what's left, and one
in a grid narrower than it. It takes a length or a `var()`, as `MokaGrid.MinColumn` does, and wins over `Columns`.
An item's `ColSpan` and `ColStart` are capped at the columns that fit, so a hero block that spans three columns spans two
when two fit, and one on a phone, and never pushes the grid past its edge. The grid works the count out in CSS from its
own width, with no script, through `calc()` dividing one length by another (CSS typed arithmetic). A browser that can't
do that division can't count the columns, so there an item spanning more than one column takes a whole row instead.

```blazor-preview
<MokaBentoGrid MinColumn="12rem" GapValue="12px" MinRowHeight="80px">
    <MokaBentoItem ColSpan="3" Title="Hero">Three columns where three fit</MokaBentoItem>
    <MokaBentoItem Title="Uptime">99.98%</MokaBentoItem>
    <MokaBentoItem Title="Devices">42</MokaBentoItem>
    <MokaBentoItem ColSpan="2" Title="Traffic">Two columns where two fit</MokaBentoItem>
    <MokaBentoItem Title="Alerts">None</MokaBentoItem>
</MokaBentoGrid>
```

## Clickable Items

```blazor-preview
@code { string _clicked = "None"; }
<MokaText>Last clicked: @_clicked</MokaText>
<MokaBentoGrid Columns="3" Gap="MokaSpacingScale.Sm">
    <MokaBentoItem Title="Analytics" Clickable OnClick="@(() => _clicked = "Analytics")">Click me</MokaBentoItem>
    <MokaBentoItem Title="Reports" Clickable OnClick="@(() => _clicked = "Reports")">Click me</MokaBentoItem>
    <MokaBentoItem Title="Settings" Clickable OnClick="@(() => _clicked = "Settings")">Click me</MokaBentoItem>
</MokaBentoGrid>
```

A clickable item is a button to the keyboard and to screen readers. It joins the tab order with the focus ring, and Enter or Space activate it, the same as a click. Keys pressed in a control inside it are left alone, and Space does not scroll the page.

## Board customizing

A board is a page of cards each person arranges for themselves: in what order, how big, and which ones show. Give the grid a `Board` and a `CardTemplate`, and it draws the shown cards in that order on 4 columns, 2 below 1180 px and 1 on a phone. A `Small` card takes one column, `Wide` two and `Full` a row, packed so they leave no holes. How they are packed is `Flow` (see [Cards in their order](#cards-in-their-order)).

A board is a list of `MokaBoardCard(Id, Size, Hidden)` records, hidden cards included, so it can be stored as it is. Storing it is the app's job: every change draws at once and is raised through `BoardChanged` with the whole new layout.

```razor
<MokaButton Variant="MokaVariant.Outlined" Color="MokaColor.Secondary" OnClick="() => _customizing = !_customizing">
    Customize
</MokaButton>

<MokaBentoGrid Board="_board" BoardChanged="SaveAsync" @bind-Customizing="_customizing"
               DefaultBoard="Defaults" CardTitle="TitleOf">
    <CardTemplate Context="card">
        <MokaBentoItem Card="card" Icon="IconOf(card.Id)" Href="@($"/{card.Id}")">
            <HomeCardBody Id="@card.Id"/>
        </MokaBentoItem>
    </CardTemplate>
</MokaBentoGrid>

@code {
    private static readonly IReadOnlyList<MokaBoardCard> Defaults =
    [
        new("internet", MokaBoardSize.Wide),
        new("devices", MokaBoardSize.Small),
        new("security", MokaBoardSize.Small),
        new("traffic", MokaBoardSize.Full),
        new("plugins", MokaBoardSize.Small, Hidden: true)
    ];

    private IReadOnlyList<MokaBoardCard> _board = Defaults;
    private bool _customizing;

    private async Task SaveAsync(IReadOnlyList<MokaBoardCard> next)
    {
        IReadOnlyList<MokaBoardCard> before = _board;
        _board = next;
        if (!await Preferences.SaveBoardAsync(next))
        {
            _board = before;
        }
    }
}
```

### Customize mode

While `Customizing` is on, each card gets a dashed ring and a row of tools: a grip to drag it by, earlier and later, its size (a click goes Small, Wide, Full), and hide. Above the board sit "Back to the default", which puts `DefaultBoard` back, and "Done", which ends customize mode and raises `CustomizingChanged`. Under them, the tray lists the hidden cards; picking one puts it back after the last card shown.

`CustomizeContent` goes at the start of that bar, for a word on whether the last change was saved.

### Dragging and the keyboard

Dragging a card by its grip, with a mouse, a pen or a finger, never moves the page's own elements. A copy of the card follows the pointer and a bar marks where it would land: beside a card in a row, above or below a card that takes the whole row. With `Flow` set to `Rows` the bar goes by the row the card will land in (see [Cards in their order](#cards-in-their-order)). Only the drop reaches .NET. Escape cancels a drag, and near the edge of whatever scrolls, it scrolls.

On the grip, the arrow keys move the card one place, Left and Up earlier, Right and Down later. After any move, focus goes back to the tool that did it on the moved card, or to its grip when that tool is now disabled. Hiding a card moves focus to its place in the tray, and putting it back moves focus to its grip.

### Putting a refused change back

The board keeps the change it drew until the app passes a layout whose cards differ from the last one it passed. So an app that sets its field to the new layout before saving puts a refused change back by setting the field to the one it had, as `SaveAsync` above does. An app that never changes the field it passes has to pass a new list to put one back.

### Cards in their order

By default a board is a dense grid: when a card is hidden, or a wide card doesn't fit at the end of a row, a later card that fits moves up into the hole. The board has no holes, but a card can show ahead of one that comes before it.

`Flow="MokaBoardFlow.Rows"` keeps the cards in their order instead. They fill rows one after another, and each card starts from its size's share of a row: a quarter for `Small`, half for `Wide`, the whole row for `Full`, on the same 4 columns, 2 below 1180 px and 1 on a phone. A row takes cards while they fit, and its cards then grow into the room it has left, in proportion to their shares, so a wide card stays about twice as wide as a small one beside it. A hidden card, or one that doesn't fit and starts the next row, leaves no hole and moves no card ahead of another.

```razor
<MokaBentoGrid Board="_board" BoardChanged="SaveAsync" Flow="MokaBoardFlow.Rows">
    ...
</MokaBentoGrid>
```

A card alone in its row grows to fill it, wherever on the board that row is. That is the point of `Rows`: a row ends early because the next card doesn't fit, and anything less would leave the hole `Rows` is there to remove. So a small card followed by a full one, or the last card on the board, can be as wide as the board. A page that wants it narrower can make that card `Wide`, or put another card beside it.

The rows are a wrapping flexbox, so the cards are as tall as their content, or as tall as their row with `StretchCards`, as on the grid. While dragging, the bar shows where the card will land: beside a card when it will join that card's row, above or below it when it won't fit there. Over a card with others in its row the pointer's left or right half picks the side; over a card alone in its row, the upper or lower half.

`Flow` applies to a board only. A plain grid already keeps its children in their order, and its row spans and start positions have no meaning in a row.

### Cards of one height

A card on a board is as tall as its content, so a short card beside a tall one leaves a gap under it. `StretchCards`
makes every card in a row as tall as the tallest, so their edges line up; the card's body takes the extra height.

```razor
<MokaBentoGrid Board="_board" BoardChanged="SaveAsync" StretchCards="true">
    ...
</MokaBentoGrid>
```

### The card's head

A card's head holds its `Icon`, its title, an optional `Source` tag and an Open link to `Href`. The title is `Title`, or what `CardTitle` gives for the card's id. The card is an `article` named by its title.

```razor
<MokaBentoItem Card="card" Title="Plugins" Icon="MokaIcons.Content.Copy" Source="Plugin" Href="/plugins">
    ...
</MokaBentoItem>
```

`Target` opens the Open link somewhere else, such as `_blank` for a card about another site. A target that opens another tab gives the link `rel="noopener noreferrer"` and words for screen readers after its text ("Open, opens in a new tab"), which `NewTabText` changes. `_self`, `_parent` and `_top` add nothing.

```razor
<MokaBentoItem Card="card" Title="Status" Href="https://status.example.com" Target="_blank">
    ...
</MokaBentoItem>
```

#### Head slots

`IconContent` draws anything in the icon's place, such as a small picture, an identicon or an emoji, in the same 16 px box and spacing as `Icon`, which it wins over. Pictures and SVG fill the box and text is set at its size. It's hidden from screen readers, since the title names the card. `EndContent` sits at the end of the head, before the Open link, for a count or a status dot. Written as child elements, as below, they need the card's body in `ChildContent` too.

On a `Clickable` item a click on a control in `EndContent` (a button, a link, a field, a tooltip's trigger) runs that control and doesn't click the item, while a click on plain content there, such as a count, clicks the item as anywhere else on it. Both slots work on a plain item too: like `Icon` and `Href`, either one gives it the head, with `Title` as its heading.

```razor
<MokaBentoItem Card="card" Title="Team" Href="/team">
    <IconContent><img src="/img/team.png" alt="" /></IconContent>
    <EndContent><MokaBadge Content="3" Tone="MokaBadgeTone.NeedsYou" /></EndContent>
    <ChildContent>...</ChildContent>
</MokaBentoItem>
```
