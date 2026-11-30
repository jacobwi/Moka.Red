---
title: Drawer
description: Slide-in overlay panel for secondary content, navigation, or detail views.
order: 31
---

# Drawer

`MokaDrawer` renders a slide-in panel that overlays the main content from any edge of the viewport. It supports backdrop click and escape-key dismissal, an optional title bar with close button, and two-way binding on its open state.

## Parameters

| Name | Type | Default | Description |
|------|------|---------|-------------|
| `Open` | `bool` | `false` | Whether the drawer is visible. Supports two-way binding via `@bind-Open`. |
| `OpenChanged` | `EventCallback<bool>` | -- | Callback when the open state changes |
| `Position` | `MokaDrawerPosition` | `Left` | Which edge the drawer slides in from: `Left`, `Right`, `Top`, `Bottom` |
| `Width` | `string` | `"320px"` | Width of the drawer when `Position` is `Left` or `Right` |
| `Height` | `string` | `"40vh"` | Height of the drawer when `Position` is `Top` or `Bottom` |
| `Title` | `string?` | -- | Optional title displayed in the drawer header. It names the drawer for screen readers |
| `AriaLabel` | `string?` | -- | Names the drawer for screen readers when it has no `Title` |
| `ShowCloseButton` | `bool` | `true` | Shows a close button in the header |
| `CloseLabel` | `string` | `"Close"` | The close button's name, read by screen readers and shown in its tooltip |
| `CloseOnBackdropClick` | `bool` | `true` | Closes the drawer when the backdrop overlay is clicked |
| `CloseOnEscape` | `bool` | `true` | Closes the drawer when the Escape key is pressed |
| `Overlay` | `bool` | `true` | Shows a semi-transparent backdrop behind the drawer and makes it modal: it takes focus, holds Tab and stops the page behind it from scrolling |
| `PaneFrom` | `string?` | -- | The window width from which the drawer is a side pane where its markup sits, not modal. See [Side pane on a wide window](#side-pane-on-a-wide-window) |
| `PanePlacement` | `MokaPanePlacement` | `Stretch` | How a left or right pane sits in its row: as tall as the row, as tall as its content, or kept in view. See [Keeping the pane in view](#keeping-the-pane-in-view) |
| `ChildContent` | `RenderFragment?` | -- | Content rendered inside the drawer body |
| `Class` | `string?` | -- | Additional CSS classes |
| `Style` | `string?` | -- | Additional inline styles |

## Basic Left Drawer

```blazor-preview
<MokaButton OnClick="() => leftOpen = !leftOpen">Open Left Drawer</MokaButton>

<MokaDrawer @bind-Open="leftOpen" Title="Navigation">
    <MokaList>
        <MokaListItem Text="Dashboard" Icon="MokaIcons.Navigation.Home" />
        <MokaListItem Text="Settings" Icon="MokaIcons.Action.Settings" />
        <MokaListItem Text="Profile" Icon="MokaIcons.Action.Search" />
    </MokaList>
</MokaDrawer>

@code {
    bool leftOpen;
}
```

## Right Drawer

```blazor-preview
<MokaButton OnClick="() => rightOpen = !rightOpen">Open Right Drawer</MokaButton>

<MokaDrawer @bind-Open="rightOpen" Position="MokaDrawerPosition.Right" Title="Details">
    <MokaParagraph>Detail panel content slides in from the right.</MokaParagraph>
</MokaDrawer>

@code {
    bool rightOpen;
}
```

## Bottom Sheet Style

Using `Position="Bottom"` creates a bottom sheet effect.

```blazor-preview
<MokaButton OnClick="() => bottomOpen = !bottomOpen">Open Bottom Sheet</MokaButton>

<MokaDrawer @bind-Open="bottomOpen" Position="MokaDrawerPosition.Bottom" Height="30vh" Title="Actions">
    <div style="display:flex;gap:8px;padding:16px">
        <MokaButton Variant="MokaVariant.Outlined">Share</MokaButton>
        <MokaButton Variant="MokaVariant.Outlined">Copy Link</MokaButton>
        <MokaButton Variant="MokaVariant.Outlined" Color="MokaColor.Error">Delete</MokaButton>
    </div>
</MokaDrawer>

@code {
    bool bottomOpen;
}
```

## Without Overlay

Set `Overlay="false"` to allow interaction with the main content while the drawer is open.

```blazor-preview
<MokaButton OnClick="() => noOverlay = !noOverlay">Toggle Drawer</MokaButton>

<MokaDrawer @bind-Open="noOverlay" Overlay="false" Title="Side Panel">
    <MokaParagraph>The main page remains interactive behind this drawer.</MokaParagraph>
</MokaDrawer>

@code {
    bool noOverlay;
}
```

## Programmatic Open/Close

```blazor-preview
<div style="display:flex;gap:8px">
    <MokaButton OnClick="() => progOpen = true">Open</MokaButton>
    <MokaButton OnClick="() => progOpen = false" Variant="MokaVariant.Outlined">Close</MokaButton>
</div>

<MokaDrawer @bind-Open="progOpen" Title="Controlled Drawer"
            CloseOnBackdropClick="false" ShowCloseButton="false">
    <MokaParagraph>This drawer can only be closed via the external Close button.</MokaParagraph>
</MokaDrawer>

@code {
    bool progOpen;
}
```

## Side pane on a wide window

With `PaneFrom` the drawer is a side pane from that window width up: drawn where its markup sits, in the page's flow,
with its title, close button and content, and with no backdrop, focus trap or scroll lock, so the page beside it stays
usable. It's a `region` named by its title, not a `dialog`. `Width` (or `Height` at the top or bottom) still sizes it,
and `Position` says which side of it the content is on, which takes a line. Below that width it is the drawer, modal
when `Overlay` is on.

```blazor-preview
@code {
    bool _open = true;
}

<div style="display: flex; min-height: 14rem; border: 1px solid var(--moka-color-outline-variant);">
    <div style="flex: 1; padding: var(--moka-spacing-md);">
        <MokaButton OnClick="() => _open = !_open">@(_open ? "Hide" : "Show") details</MokaButton>
    </div>
    <MokaDrawer @bind-Open="_open" Position="MokaDrawerPosition.Right" PaneFrom="1000px" Width="18rem" Title="Details">
        <MokaText>Beside the page from 1000 px up, and a drawer below that.</MokaText>
    </MokaDrawer>
</div>
```

`PaneFrom` takes a CSS length, a bare number read as pixels; anything else keeps the drawer as it is, as null does.
The switch waits for the browser through a [media query](/layout/media-query), so the pane is drawn while
prerendering and on a static page. A window that turns narrow while it's open turns it into the drawer, with the trap
and the lock, and back again.

### Keeping the pane in view

By default the pane is as tall as the row it sits in, so beside a long list its header and content scroll out of view
with the page. `PanePlacement` changes that:

| Value | The pane |
|-------|----------|
| `Stretch` | As tall as the row (the default) |
| `Start` | As tall as its content, at the top of the row, scrolling with the page |
| `Sticky` | At the top of the row and kept in view while the page scrolls, below a fixed app bar and above an action bar, never taller than the window; its content scrolls inside it |

```razor
<MokaDrawer @bind-Open="_open" Position="MokaDrawerPosition.Right" PaneFrom="1000px" PanePlacement="MokaPanePlacement.Sticky">
    ...
</MokaDrawer>
```

It applies to left and right panes; a top or bottom pane takes the row's width whatever it says. `Start` and `Sticky` need the row not to stretch its items past them, which a flex or grid row allows, and `Sticky`
needs no scrolling box between the pane and the window.

## Keyboard and Focus

The drawer is a `dialog` named by its `Title` (`aria-labelledby` points at the title). Without a title, name it with
`AriaLabel`:

```razor
<MokaDrawer @bind-Open="_open" AriaLabel="Filters" ShowCloseButton="false">
    ...
</MokaDrawer>
```

The close button shows only an icon. It's named by `CloseLabel` ("Close" unless you change it) through `aria-label`
and a `MokaTooltip` below it, lined up with the drawer's edge. Set `CloseLabel` to word it in the app's language. Up to
0.3.10 it was always "Close drawer", and a drawer with a title had no name.

With `Overlay` on (the default) the drawer is modal (`aria-modal="true"`):

- Opening moves focus into the drawer: to an element marked `autofocus` or `data-autofocus` if there is one, otherwise its first control, usually the close button. Content that already took focus inside the drawer keeps it.
- Tab and Shift+Tab stay inside the drawer and wrap at the ends, wherever focus is in it.
- Escape closes it, unless `CloseOnEscape` is `false`.
- Closing it, by Escape, the close button, the backdrop or `Open` set to `false`, returns focus to where it was before the drawer opened.
- A dialog or cheatsheet opened from inside the drawer hands focus back into the drawer when it closes.
- The page behind doesn't scroll while the drawer is open. The lock is the one dialogs and bottom sheets take, counted, so closing the drawer over an open dialog leaves the dialog's lock in place. Every way the drawer closes gives the lock back, and so does removing the drawer while it is open.
- The page doesn't move sideways while it's locked: where the page shows a scrollbar that takes room, the lock keeps that room with `scrollbar-gutter: stable` on the root, so neither the page nor anything fixed to the window widens. A page with no scrollbar, overlay scrollbars, or a `scrollbar-gutter` of its own is left as it is. Up to 0.12.8 opening a drawer, dialog or sheet widened every layout by the scrollbar's width.
- The close button takes clicks and taps in at least 24 by 24 CSS pixels (`--moka-target-min`, WCAG 2.2 2.5.8), centred on it, though it's drawn at its usual size.

Without `Overlay` the drawer isn't modal. It leaves focus where it is, doesn't hold on to Tab, and the page behind stays usable and scrolls. Escape still closes it while focus is inside it.

While the drawer is open, keys pressed inside it don't reach Blazor `@onkeydown` handlers on elements around it, so Escape closes only the drawer and not a drawer or dialog it sits in. A cheatsheet opened inside the drawer stops its keys the same way, so its Escape leaves the drawer open. A listener added with JavaScript on the document still hears the keys.

The slide takes `--moka-transition-slow` and the backdrop's fade `--moka-transition-fast`, so they follow the theme.
With reduced motion asked for, the drawer and its backdrop appear without moving.

The close button is `type="button"`, so it doesn't submit a form the drawer sits in. Up to 0.1.12 it did, and opening a drawer left focus on the page behind it, so Escape did nothing until the user clicked inside the drawer. Escape inside a drawer also closed a drawer or dialog around it, and the page behind a modal drawer still scrolled.
