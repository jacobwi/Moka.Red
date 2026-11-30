---
title: Page Header
description: What a page starts with - its title, what is so right now, what the page is for, and its actions.
order: 121
---

# Page Header

`MokaPageHeader` is the top of a page. It keeps two kinds of text apart: `Said` is what is so right now, and always shows. `Lead` is what the page is for, and a person who knows the app can hide it.

## Setup

```razor
@using Moka.Red.Layout.PageHeader
```

## Parameters

| Name | Type | Default | Description |
|------|------|---------|-------------|
| `Title` | `string?` | - | The page's name, drawn as its one `h1` |
| `TitleContent` | `RenderFragment?` | - | Instead of `Title`, for a title with controls beside it. Include the `h1`: any `h1` in here takes the title's look |
| `Eyebrow` | `string?` | - | The small line above the title. It hides on a phone unless it links back |
| `EyebrowHref` | `string?` | - | Makes `Eyebrow` a way back, like "Devices" over one device. `javascript:`, `vbscript:` and `data:` addresses are dropped. The link takes clicks in at least 24 px of height, drawn as before |
| `Said` | `string?` | - | What is so right now, like "12 known, 8 online". It always shows |
| `SaidMono` | `bool` | `false` | Draws `Said` in the monospace font with figures of one width, for counts and sizes that change in place. See [Counts in mono](#counts-in-mono) |
| `Lead` | `string?` | - | What the page is for. `MokaTheme.WithDescriptions(false)` hides it |
| `LeadContent` | `RenderFragment?` | - | Instead of `Lead`, for a description with links in it |
| `Actions` | `RenderFragment?` | - | Buttons and controls beside the titles, and full width below them on a phone |
| `Media` | `RenderFragment?` | - | A picture to the left of the titles, such as a `MokaAvatar` with `Tile` |
| `ChildContent` | `RenderFragment?` | - | Under the lead, for tags or facts |
| `TitleInTopBar` | `bool` | `false` | The app's top bar already names the page on a phone, so the title hides there and stays for screen readers |
| `TitleSize` | `MokaTitleSize?` | - | This header's title size: `Display`, or `Compact`, a dialog title's size, for a header used as a status line inside a page. Null keeps the theme's (`MokaTheme.WithTitleSize`). Works on both designs. In `Moka.Red.Core.Theming` |
| `Class` | `string?` | - | Additional CSS classes on the header |
| `Style` | `string?` | - | Additional inline styles on the header |

`Margin`, `Padding` and `Rounded` land on the header too.

## Basic

```razor
<MokaPageHeader Eyebrow="Network"
                Title="Devices"
                Said="14 known, 9 online, 1 needs you."
                Lead="Everything that has joined your network, and what each one may reach.">
    <Actions>
        <MokaButton Variant="MokaVariant.Outlined" Color="MokaColor.Secondary">Scan now</MokaButton>
        <MokaButton Color="MokaColor.Primary">Add device</MokaButton>
    </Actions>
</MokaPageHeader>
```

## A way back, a picture and tags

```razor
<MokaPageHeader Eyebrow="Devices" EyebrowHref="/devices"
                Title="Office desktop"
                Said="Online for 3 days, on the home network.">
    <Media>
        <MokaAvatar Icon="MokaIcons.Navigation.Home" Tile />
    </Media>
    <Actions>
        <MokaButton Variant="MokaVariant.Outlined" Color="MokaColor.Secondary">Pause</MokaButton>
    </Actions>
    <ChildContent>
        <MokaFlexbox Direction="MokaDirection.Row" Gap="MokaSpacingScale.Sm" Wrap>
            <MokaTag Text="Allowed" Color="MokaColor.Success" Size="MokaSize.Md" />
            <MokaTag Text="Windows" Size="MokaSize.Md" />
        </MokaFlexbox>
    </ChildContent>
</MokaPageHeader>
```

## A title with a control beside it

```razor
<MokaPageHeader Said="6 installed, 1 update ready.">
    <TitleContent>
        <h1>Plugins</h1>
        <MokaBadge Tone="MokaBadgeTone.Ready" Content="1" />
    </TitleContent>
</MokaPageHeader>
```

## Counts in mono

For a line of counts and sizes, `SaidMono` draws `Said` in the monospace font with figures of one width, so a
number that ticks up doesn't shift the rest of the line. `Lead` keeps the text font.

```razor
<MokaPageHeader Title="Photos" Said="1,204 files, 38.2 GB, 3 shared" SaidMono
                Lead="Everything in the library, newest first." />
```

## Hiding what a page is for

Text that says what a thing is for helps the first time and gets in the way after that. Turn it off for the whole app with the theme:

```razor
<MokaThemeProvider Theme="MokaTheme.Default.WithDescriptions(false)">
```

`Lead` and `LeadContent` go, and `Said` stays. Warnings and empty states never hide. Your own help text can follow the same choice by carrying the `moka-about` class, and a field's helper text, a list row's second line or a card's subtitle by being marked help: see [Help and Facts](/getting-started/theming#help-and-facts).

## A compact title

The title is the theme's page title size: 30 px on the new design, or 20 px with small text. `MokaTheme.WithTitleSize(MokaTitleSize.Compact)` makes it 17 px, a dialog title's size, for dense tools; with `WithTitleFont(MokaTitleFont.Inter)` and `WithCorners(MokaCorners.Tight)` it gives the quieter page `MokaTheme.Ember` has. A level 1 `MokaHeading` and a chart's large title follow it too.

```razor
<MokaThemeProvider Theme="MokaTheme.Default.WithTitleSize(MokaTitleSize.Compact)">
```

## On a phone

Below 30rem of its own width the header stacks: the title drops to 24 px (a compact title stays at its size), a plain eyebrow hides, and the actions take the full width. Its own width decides, so a header in a narrow panel stacks and one in a small desktop window doesn't. If the app's top bar already shows the page's name, set `TitleInTopBar` so it isn't said twice below 720 px of window width, where the top bar shows.
