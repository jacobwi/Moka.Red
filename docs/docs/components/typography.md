---
title: Typography
description: Semantic text components for headings, body copy, code, links, captions, and more.
order: 3
---

# Typography

Moka.Red provides a full suite of semantic text components that map to HTML elements. All components inherit the theme font stack and spacing tokens, and accept `Color`, `Class`, and `Style` parameters.

## Components Overview

| Component | HTML Element | Purpose |
|-----------|-------------|---------|
| `MokaHeading` | `h1`-`h6` | Section headings |
| `MokaParagraph` | `p` | Body paragraphs |
| `MokaText` | `span` | Inline text with color/weight control |
| `MokaCaption` | `span` | Small secondary text |
| `MokaLabel` | `label` | Form labels |
| `MokaLink` | `a`, or `button` with `OnClick` and no `Href` | Styled anchor elements and inline text buttons |
| `MokaCode` | `code` / `pre` | Inline or block code |
| `MokaMark` | `mark` | Highlighted text |
| `MokaBlockquote` | `blockquote` | Pull quotes |
| `MokaKbd` | `kbd` | Keyboard shortcut keys |

## MokaHeading

```blazor-preview
<MokaHeading Level="1">Heading 1</MokaHeading>
<MokaHeading Level="2">Heading 2</MokaHeading>
<MokaHeading Level="3">Heading 3</MokaHeading>
<MokaHeading Level="4">Heading 4</MokaHeading>
<MokaHeading Level="5">Heading 5</MokaHeading>
<MokaHeading Level="6">Heading 6</MokaHeading>
```

### MokaHeading Parameters

| Name | Type | Default | Description |
|------|------|---------|-------------|
| `Level` | `int` | `2` | Heading level 1-6 |
| `Micro` | `bool` | `false` | The small uppercase look, on the element `Level` names. `SizeValue`, `Weight` and `Color` are ignored |
| `ChildContent` | `RenderFragment?` | - | Heading text |
| `Color` | `MokaColor?` | - | Text color |
| `Class` | `string?` | - | Additional CSS classes |

## MokaParagraph

```blazor-preview
<MokaParagraph>
    Moka.Red is a lightweight, performance-focused Blazor UI component library
    targeting .NET 10.
</MokaParagraph>
```

## MokaText

Renders a `<p>` by default, or the element `Element` names, such as `span` for a fragment of text. Useful for applying
color, weight or truncation to text.

```blazor-preview
<p>
    Status: <MokaText Element="span" Color="MokaColor.Success">Online</MokaText> -
    last seen <MokaText Element="span" Color="MokaColor.Secondary">2 minutes ago</MokaText>
</p>
```

### MokaText Parameters

| Name | Type | Default | Description |
|------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | - | The text |
| `Element` | `string` | `"p"` | The element it renders, such as `span` or `div` |
| `Color` | `MokaColor?` | - | Text color via CSS custom property |
| `Weight` | `MokaFontWeight?` | - | Font weight |
| `Mono` | `bool` | `false` | Monospace font |
| `Truncate` | `bool` | `false` | Cuts the text to one line with an ellipsis |
| `Lines` | `int?` | - | With `Truncate`, cuts the text to that many lines with an ellipsis. A word longer than the box breaks inside it, so the last line still ends in the ellipsis (0.14.2) |
| `Class` | `string?` | - | Additional CSS classes |

## MokaCaption

Secondary, reduced-size text for metadata, hints, or labels beneath other content.

```blazor-preview
<MokaCaption>Last updated 5 minutes ago</MokaCaption>
```

### MokaCaption Parameters

| Name | Type | Default | Description |
|------|------|---------|-------------|
| `Align` | `MokaTextAlign?` | - | Text alignment |
| `Micro` | `bool` | `false` | The small uppercase look. `SizeValue` and `Color` are ignored |
| `ChildContent` | `RenderFragment?` | - | Caption text |

## Micro labels

`Micro` on `MokaLabel`, `MokaCaption` or `MokaHeading` draws the small uppercase label that sits over a group of values: 11px, bold, tracked, in the faint text color. It sets the size, weight and color itself. Use `MokaLabel` when it names an input, `MokaHeading` when it titles a group, so screen readers can jump to it, and `MokaCaption` otherwise.

```razor
<MokaCaption Micro>Last check</MokaCaption>
<MokaLabel Micro For="zone-input">Zone</MokaLabel>
<MokaHeading Level="3" Micro>Connected devices</MokaHeading>
```

`MokaHeading` keeps the `h1` to `h6` element its `Level` names, so the outline of the page stays right. The look comes from the `moka-micro-label` class in `moka.css`, which `MokaCaption` uses too.

## MokaLabel

Renders a `<label>` with optional `For` binding to an input id.

```blazor-preview
<MokaLabel For="email-input">Email address</MokaLabel>
<input id="email-input" type="email" />
```

### MokaLabel Parameters

| Name | Type | Default | Description |
|------|------|---------|-------------|
| `For` | `string?` | - | The `id` of the associated input |
| `Required` | `bool` | `false` | Appends a required indicator |
| `Micro` | `bool` | `false` | The small uppercase look. `Size`, `SizeValue`, `Weight` and `Color` are ignored |
| `ChildContent` | `RenderFragment?` | - | Label text |

## MokaLink

Renders an `<a>` with consistent styling and optional external-link icon. `External` opens it in a new tab with
`rel="noopener noreferrer"` and a small external-link mark, and screen readers hear ", opens in a new tab" after its text
(`NewTabText`), since the mark is hidden from them.

```blazor-preview
<MokaLink Href="https://github.com" External="true">View on GitHub</MokaLink>
```

### MokaLink Parameters

| Name | Type | Default | Description |
|------|------|---------|-------------|
| `Href` | `string?` | - | URL. Left unset, the link points to `#`, or is a button when it has `OnClick`. A `javascript:`, `vbscript:` or `data:` URL is not rendered, so the link has no `href` |
| `OnClick` | `EventCallback<MouseEventArgs>` | - | Raised on a click. Without `Href` the link renders as a button |
| `Disabled` | `bool` | `false` | Disables the button. A link with `Href` ignores it |
| `External` | `bool` | `false` | Opens the link in a new tab with `rel="noopener noreferrer"`, shows an icon and adds `NewTabText` for screen readers |
| `NewTabText` | `string` | `"opens in a new tab"` | What screen readers hear after the text of an `External` link, after a comma |
| `Underline` | `MokaLinkUnderline` | `Hover` | `Always`, `Hover` or `None` |
| `Weight` | `MokaFontWeight?` | - | Font weight |
| `Size` | `MokaSize` | - | The link's text size, written only when passed. Left unset, the link takes the size of the text around it |
| `SizeValue` | `string?` | - | Any CSS font size. Wins over `Size` |
| `Color` | `MokaColor?` | `Primary` | Link color |
| `ChildContent` | `RenderFragment?` | - | Link text |

### Size

A link sits in running text, so by default it writes no size of its own and takes the size of the text around it: a link in a heading is the heading's size, in a caption the caption's, in a table cell the cell's. `Size` or `SizeValue` sets one; `Size="MokaSize.Md"` written out still gives the base size. Up to 0.12.13 every link wrote the base size, whatever text it sat in.

```blazor-preview
<MokaHeading Level="3">Release notes <MokaLink Href="#">on GitHub</MokaLink></MokaHeading>
<MokaCaption>Updated today. <MokaLink Href="#">See every change</MokaLink></MokaCaption>
<MokaParagraph>A link sized on its own: <MokaLink Href="#" Size="MokaSize.Lg">larger</MokaLink>.</MokaParagraph>
```

### Text button

With `OnClick` and no `Href`, `MokaLink` renders a `<button type="button">` that reads as the text around it: inline, no box or padding, the surrounding font, the link color, `Underline` and `Weight`, and a focus ring for the keyboard. Use it for an action inside a sentence. `Disabled` dims it and stops the click.

```razor
<p>
    3 devices are hidden.
    <MokaLink OnClick="ShowAll">Show them</MokaLink>
</p>
```

With both `Href` and `OnClick` it stays a link and raises `OnClick` as well.

## MokaCode

Inline `<code>` or block `<pre><code>` for code snippets.

```blazor-preview
<p>Call <MokaCode>ToastService.ShowSuccess("Done!")</MokaCode> after saving.</p>

<MokaCode Block>
    var result = await dialog.ConfirmAsync("Delete this item?");
    if (result) await DeleteAsync();
</MokaCode>
```

### MokaCode Parameters

| Name | Type | Default | Description |
|------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | - | Code content |
| `Block` | `bool` | `false` | Renders as `<pre><code>` block instead of inline |
| `Language` | `string?` | - | Language hint for syntax highlighting integrations |

## MokaMark

Highlights text with a background color, like a marker.

```blazor-preview
<p>The <MokaMark>important term</MokaMark> is highlighted here.</p>
```

## MokaBlockquote

```blazor-preview
<MokaBlockquote>
    "Performance is a feature, not an afterthought."
</MokaBlockquote>
```

`Citation` adds a footer naming the source, and `CitationHref` links it. A `javascript:`, `vbscript:` or `data:` URL is not rendered, so the citation shows as plain text.

`CitationTarget` says where the link opens, such as `_blank` or a window's name. One that opens another tab gives the
link `rel="noopener noreferrer"`, so the page it opens can't reach this one, and screen readers hear ", opens in a new
tab" after the citation (`NewTabText`). `_self`, `_parent` and `_top` render as given and add nothing. Without
`CitationHref` it does nothing.

```razor
<MokaBlockquote Citation="Grace Hopper" CitationHref="https://example.com/hopper" CitationTarget="_blank">
    It is easier to ask forgiveness than it is to get permission.
</MokaBlockquote>
```

### MokaBlockquote Parameters

| Name | Type | Default | Description |
|------|------|---------|-------------|
| `Citation` | `string?` | - | The source, in a `cite` element after the quote |
| `CitationHref` | `string?` | - | Links the citation. A `javascript:`, `vbscript:` or `data:` URL is not rendered |
| `CitationTarget` | `string?` | - | Where the citation's link opens. One that opens another tab gets `rel="noopener noreferrer"` and `NewTabText` |
| `NewTabText` | `string` | `"opens in a new tab"` | What screen readers hear after the citation when `CitationTarget` opens another tab, after a comma |
| `Accent` | `bool` | `true` | The accent edge |
| `Filled` | `bool` | `false` | A subtle background fill |

## MokaKbd

Renders a single key as a raised cap: monospace text, a heavier bottom border and an inset shadow.
One cap per key, so a combination is several of them.

```blazor-preview
<p>Press <MokaKbd>Ctrl</MokaKbd> + <MokaKbd>K</MokaKbd> to open search.</p>
```

`Key` names the key as a shortcut names it. `Mod`, the key a shortcut such as `"Mod+K"` means on every
platform, reads Ctrl, and Cmd on a Mac, iPhone or iPad once the page has started, matching what the hotkey
registry binds. `Key` wins over the content.

```blazor-preview
<p>Press <MokaKbd Key="Mod" /> + <MokaKbd Key="K" /> to open search.</p>
```

Every shortcut hint in the library is built from this component: `MokaContextMenu`, `MokaMenuBarItem`,
`MokaDropdownItem`, `MokaTooltip` and `MokaCommandPalette` split a `Shortcut` string on `+` and draw a cap
per key, `MokaCheatsheet` draws one per entry in `Keys`, and `MokaSlashMenu` and `MokaSearchInput` use it
for their key hints. To split a hint the same way in your own markup, call `ShortcutKeys.Split`:

```razor
@foreach (string key in ShortcutKeys.Split("Mod+Shift+P"))
{
    <MokaKbd Key="@key" />
}
```
