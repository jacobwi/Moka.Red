---
title: Sortable
description: A list people reorder by dragging or from the keyboard, in a column or a row, with drag handles and disabled items.
order: 12
---

# Sortable

`MokaSortable<TItem>` is a list people reorder by dragging an item, or its handle, or from the keyboard. It works with any `IList<TItem>` and moves the item in the list itself on a drop, then raises `OnReorder` once with the old and new indices so you can save the order.

## Parameters

| Name | Type | Default | Description |
|------|------|---------|-------------|
| `Items` | `IList<TItem>` | **required** | The mutable list to render and reorder |
| `ItemTemplate` | `RenderFragment<TItem>?` | - | Custom item renderer |
| `OnReorder` | `EventCallback<(int OldIndex, int NewIndex)>` | - | Fired after a successful reorder |
| `DragHandle` | `bool` | `false` | Only the grip handle starts a drag. The grip is 14 px with a 24 px hit area. Keyboard moves start from the item either way |
| `ItemLook` | `MokaSortableItemLook` | `Framed` | `Framed` draws each item as a bordered row; `Plain` draws no border, padding or background, for templates that are cards. See [Cards](#cards-with-their-own-grip) |
| `Horizontal` | `bool` | `false` | Lays the items out in a row that wraps. From the keyboard Left and Right move an item (swapped right to left), and Up and Down in a column |
| `IsItemDisabled` | `Func<TItem, bool>?` | - | Per-item disabled predicate. A disabled item can't be dragged, picked up or reached with Tab |
| `ItemKey` | `Func<TItem, object>?` | - | Identifies an item across renders, so a moved item keeps its DOM and state. Without it the item itself is the key. Items that share a key render unkeyed instead of throwing |
| `ItemLabel` | `Func<TItem, string?>?` | - | An item's name for screen readers when it shows more than its name, such as a task's title. Unset, the item's text names it |
| `Text` | `MokaSortableText?` | - | The words a screen reader hears while an item moves. English unless set. See [Keyboard](#keyboard) |
| `Disabled` | `bool` | `false` | Stops items from moving: no dragging and no keyboard moves, and the items leave the tab order |
| `Class` | `string?` | - | Additional CSS classes on the container |
| `Style` | `string?` | - | Additional inline styles |

## Basic Vertical List

```blazor-preview
@code {
    List<string> _items = ["Alpha", "Beta", "Gamma", "Delta", "Epsilon"];
}

<MokaSortable Items="_items">
    <ItemTemplate Context="item">
        <div class="moka-sortable-item">@item</div>
    </ItemTemplate>
</MokaSortable>
```

## Horizontal Orientation

```blazor-preview
@code {
    List<string> _columns = ["Name", "Status", "Priority", "Assignee"];
}

<MokaSortable Items="_columns" Horizontal>
    <ItemTemplate Context="col">
        <div style="padding:8px 16px;background:var(--moka-color-surface-2);border-radius:4px;cursor:grab">
            @col
        </div>
    </ItemTemplate>
</MokaSortable>
```

## Drag Handle

When `DragHandle` is true the list draws a grip at the start of each item, and only the grip starts a drag. The rest of the item takes the pointer as usual, so text can be selected and controls inside it clicked. The grip is 14 px, with a 24 px hit area around it (WCAG 2.2, 2.5.8) that doesn't move the layout.

```blazor-preview
@code {
    record TaskItem(string Id, string Title);
    List<TaskItem> _tasks = [
        new("1", "Design system audit"),
        new("2", "Update dependencies"),
        new("3", "Write release notes"),
        new("4", "Deploy to staging"),
    ];
}

<MokaSortable Items="_tasks" DragHandle ItemKey="t => t.Id" ItemLabel="t => t.Title">
    <ItemTemplate Context="task">
        <span>@task.Title</span>
    </ItemTemplate>
</MokaSortable>
```

## Cards with their own grip

A template that is a card in its own right, such as a tall card with a header, wants the grip in its header and no second frame round its border. Place a `MokaSortableHandle` where the grip should go: with `DragHandle` on, it starts a drag like the list's own grip, and an item whose template places one gets no grip from the list. `ItemLook="MokaSortableItemLook.Plain"` drops the item's border, padding and background, and the template fills the item's width; the focus ring and the picked-up shadow still go round the item.

```razor
<MokaSortable Items="_sections" DragHandle ItemLook="MokaSortableItemLook.Plain" ItemKey="s => s.Id" ItemLabel="s => s.Title">
    <ItemTemplate Context="section">
        <MokaCard>
            <Header>
                <MokaSortableHandle />
                <span>@section.Title</span>
            </Header>
            <ChildContent>@section.Summary</ChildContent>
        </MokaCard>
    </ItemTemplate>
</MokaSortable>
```

`MokaSortableHandle` is 14 px with a 24 px hit area and hidden from screen readers, since items move from the keyboard on the item itself. `Icon` changes its glyph. Without `DragHandle` the whole item still starts a drag, and a placed handle is only a mark. Up to 0.12.14 the list always drew its own grip at the start of the item, centred down its height.

## Keyboard

Every item is a tab stop, described to screen readers by `MokaSortableText.Instructions`. A disabled item isn't.

| Key | Action |
|-----|--------|
| Space | Pick the focused item up. It stays in place, raised, and a bar shows where it would land |
| Up / Down | Move where it would land, in a column |
| Left / Right | Move where it would land, in a row (`Horizontal`). Right to left, Left moves it on |
| Home / End | Move it to the start or the end |
| Space / Enter | Drop it there. Focus follows it to its new place |
| Escape / Tab | Put it back where it was |

Keys pressed on a control inside an item are the control's, and keys with Ctrl, Alt or Cmd are left to the page. While an item moves nothing reaches .NET: the browser moves the bar and speaks each step through a status region. Only the drop calls .NET, which moves the item in `Items` and raises `OnReorder` once, as a drag does.

`Text` holds what a screen reader hears. Its announcements are templates: `{item}` is the item's `aria-label` (from `ItemLabel`), else its text, `{position}` the place counted from 1, and `{count}` how many items the list holds.

```blazor-preview
@code {
    List<string> _files = ["report.pdf", "photo.jpg", "notes.txt"];
    MokaSortableText _words = new()
    {
        Instructions = "Space picks the file up, the arrows move it, Space drops it, Escape puts it back.",
        PickedUp = "{item} picked up, {position} of {count}.",
        Moving = "{position} of {count}.",
        Dropped = "{item} dropped, {position} of {count}.",
        Cancelled = "{item} back at {position}."
    };
}

<MokaSortable Items="_files" Text="_words">
    <ItemTemplate Context="file">
        <span>@file</span>
    </ItemTemplate>
</MokaSortable>
```

## OnReorder Callback

The list is mutated in place before `OnReorder` fires. Use the callback to persist the new order.

```blazor-preview
@code {
    List<string> _items = ["First", "Second", "Third", "Fourth"];
    string _log = "";
}

<MokaSortable Items="_items">
    <ItemTemplate Context="item">
        <div style="padding:8px 12px;border:1px solid var(--moka-border-color);border-radius:4px">
            @item
        </div>
    </ItemTemplate>
</MokaSortable>
@if (!string.IsNullOrEmpty(_log))
{
    <MokaCaption>@_log</MokaCaption>
}
```

## Disabled Items

Items for which `IsItemDisabled` returns `true` render with a `moka-sortable-item--disabled` class and cannot be dragged.

```blazor-preview
@code {
    record Priority(string Name, bool Locked);
    List<Priority> _list = [
        new("Critical", true),
        new("High", false),
        new("Medium", false),
        new("Low", false),
        new("Backlog", true),
    ];
}

<MokaSortable Items="_list" IsItemDisabled="p => p.Locked" ItemKey="p => p.Name">
    <ItemTemplate Context="p">
        <div style="display:flex;align-items:center;gap:8px;padding:8px 12px;
                    border:1px solid var(--moka-border-color);border-radius:4px">
            @if (p.Locked)
            {
                <MokaIcon Icon="MokaIcons.Toggle.Lock" Size="MokaSize.Sm" Color="MokaColor.Secondary" />
            }
            @p.Name
        </div>
    </ItemTemplate>
</MokaSortable>
```

## Moving Items Between Lists

`MokaSortable` reorders within a single list. To move items between two lists, handle
`OnReorder` on each and move the item yourself, or use `MokaKanbanBoard`, which is built
for exactly that.

```blazor-preview
@code {
    List<string> _todo = ["Design", "Development", "Testing"];
    List<string> _done = ["Planning", "Research"];

    void Promote(string item)
    {
        _todo.Remove(item);
        _done.Add(item);
    }
}

<div style="display:flex;gap:24px">
    <div>
        <MokaLabel>To Do</MokaLabel>
        <MokaSortable Items="_todo">
            <ItemTemplate Context="item">
                <div style="display:flex;gap:8px;align-items:center;padding:8px 12px;background:var(--moka-color-surface-2);border-radius:4px">
                    <span>@item</span>
                    <MokaButton Size="MokaSize.Xs" OnClick="() => Promote(item)">Done</MokaButton>
                </div>
            </ItemTemplate>
        </MokaSortable>
    </div>
    <div>
        <MokaLabel>Done</MokaLabel>
        <MokaSortable Items="_done">
            <ItemTemplate Context="item">
                <div style="padding:8px 12px;background:var(--moka-color-surface-2);border-radius:4px">
                    @item
                </div>
            </ItemTemplate>
        </MokaSortable>
    </div>
</div>
```
