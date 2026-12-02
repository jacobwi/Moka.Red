---
title: "Theming"
description: "Customise colours, typography, and spacing in Moka.Red"
order: 3
---

# Theming

Moka.Red's theming system is built entirely on CSS custom properties. `MokaThemeProvider` generates a set of `--moka-*` variables as an inline style on a wrapping `<div class="moka-root">` element, making every token available to child components without any runtime style injection or JavaScript.

## MokaThemeProvider

Wrap your application (or a subtree) in `MokaThemeProvider` to activate theming:

```blazor-preview
<MokaThemeProvider>
    <MokaButton>Hello from themed context</MokaButton>
</MokaThemeProvider>
```

By default the provider applies `MokaTheme.Default`, dark graphite with a red accent. The provider also renders the global stylesheet (`_content/Moka.Red.Core/moka.css`) and a `:root` block with the theme's tokens. Without a provider, link `moka.css` yourself: every `--moka-*` variable has a fallback there, so components still work.

### Parameters

| Parameter | Type | Default | Description |
|---|---|---|---|
| `Theme` | `MokaTheme` | `MokaTheme.Default` | The active theme record, while `AutoDetectColorScheme` is off |
| `AutoDetectColorScheme` | `bool` | `false` | Follow the OS light or dark setting, including changes while the app runs |
| `DarkTheme` | `MokaTheme` | `MokaTheme.Default` | Theme used when the OS asks for dark |
| `LightTheme` | `MokaTheme` | `MokaTheme.DefaultLight` | Theme used when the OS asks for light |
| `Nonce` | `string?` | - | Content security policy nonce for the style elements the provider writes |
| `LoadFonts` | `bool` | `true` | Link `moka-fonts.css`, which holds Inter, Space Grotesk and JetBrains Mono |
| `FontFiles` | `MokaFontFiles` | `Variable` | Which files of those fonts to link: `Variable` (`moka-fonts.css`) or `Static`, a file per weight (`moka-fonts-static.css`, in the `Moka.Red.StaticFonts` package), for an app that prints or saves PDFs. See [Fonts in PDFs](#fonts-in-pdfs) |
| `LoadFlagFont` | `bool` | `true` | Link `moka-flags.css`, the flag font `MokaFlag` and `MokaCountrySelect` draw with, whatever `LoadFonts` says |
| `ChildContent` | `RenderFragment` | - | Content to wrap |

### Where the Styles Go

The provider renders the stylesheet link and the `:root` tokens in its own markup rather than through `<HeadContent>`. The head shows only one `HeadContent` at a time, so a page with its own `HeadContent` used to remove them, and hosts without a `HeadOutlet` (a MAUI `BlazorWebView`) never got them. To have the stylesheet before the first paint in an app without prerendering, also link it in `index.html`; the second copy is harmless.

### Fonts

Inter, Space Grotesk and JetBrains Mono ship with `Moka.Red.Core` (SIL Open Font License) and the outermost provider links them, so nothing calls a third party and an app works offline. The browser fetches a font file only when text on the page uses that font, and only the Latin or Latin Extended file that text needs. If your app brings its own fonts, turn the link off:

```razor
<MokaThemeProvider LoadFonts="false">
    @Body
</MokaThemeProvider>
```

The flag font that draws `MokaFlag` and the country select's flags is a stylesheet of its own, `moka-flags.css`, so it stays with `LoadFonts` off. The browser fetches it only once a flag is on screen. `LoadFlagFont="false"` leaves it out too, for an app that declares that font itself.

### Fonts in PDFs

The fonts ship as variable files, one per font and script. Chromium can't embed a variable font in a PDF, so a page it prints or saves as a PDF (the print dialog, Playwright's `page.pdf`, a headless print) holds its text as Type 3 glyphs: the text still copies, but PDF tools, text extractors and applicant tracking systems handle it worse than ordinary embedded fonts, and the file is larger. An app that makes PDFs can link static files instead, one per weight from 300 to 700, under the same font names. They come in a package of their own, so an app that never prints doesn't ship them:

```bash
dotnet add package Moka.Red.StaticFonts
```

```razor
<MokaThemeProvider FontFiles="MokaFontFiles.Static">
    @Body
</MokaThemeProvider>
```

Without the package the link finds nothing and the text falls back to the system fonts. Up to 0.12.16 the static files shipped inside `Moka.Red.Core`, so every app published them whether it used them or not.

### Pages Without a Provider

A page that renders outside `MokaThemeProvider`, such as a print layout or a standalone HTML page rendered for a PDF, links the stylesheets itself. `MokaStylesheets` holds their paths, so the page follows the package when a file moves rather than keeping a path of its own:

```razor
<link rel="stylesheet" href="@Assets[MokaStylesheets.StaticFonts]" />
<link rel="stylesheet" href="@Assets[MokaStylesheets.Base]" />
```

`Base` is `moka.css`, `Fonts` the variable fonts, `StaticFonts` the per-weight files, `Flags` the flag font and `Boot` the splash a host page shows before Blazor starts. `@Assets` gives the fingerprinted address when the app maps static assets with `MapStaticAssets`.

The static set is about 570 KB in all against the variable set's 230 KB, and as before the browser fetches only the files the page's text uses, here one per weight. A weight outside 300 to 700 takes the nearest one. Use it on the pages that print, or app-wide in an app built around printed documents.

### Nested Providers

A nested provider stays inside its parent. Only the outermost one fills the window, so a provider can theme a small preview in a card.

A provider inside another one themes its own subtree: its tokens go on its `.moka-root` element. The page-wide stylesheet and `:root` tokens come from the outermost provider only, so a dark sidebar inside a light app leaves overlays rendered elsewhere on the page alone.

A nested root writes only the tokens that differ from the provider around it, and the ones that read those, since every other token reaches it inherited. A preview with the same theme as the page writes none, and one that changes the corners writes a handful. Themes compare by value, so `Theme="MokaTheme.Gate.WithAccent(color)"` in markup, a new but equal theme on every render, isn't worked out again.

### Following the OS Colour Scheme

`AutoDetectColorScheme` shows `DarkTheme` when the OS asks for dark and `LightTheme` otherwise, and switches when the setting changes. `Theme` isn't used while it's on. The detected theme is kept apart from the parameters, so a parent re-render does not undo it.

```razor
<MokaThemeProvider AutoDetectColorScheme="true" DarkTheme="MyThemes.Dark" LightTheme="MyThemes.Light">
    @Body
</MokaThemeProvider>
```

The provider writes both themes' tokens in one style element, each under a `prefers-color-scheme` media query, so the browser picks the right one before any script runs:

- **Prerendering and static pages.** The first paint already shows the scheme the OS asks for. A static page follows the OS too, changes included, with no script.
- **Interactive rendering.** The first interactive render writes the same markup as the prerendered one, so nothing flashes when it takes over. Once the browser has answered, the cascaded theme and the root's `moka-dark` class follow it. The tokens stay as they are, so nothing is sent again.

Until the browser has answered, components that read the cascaded theme get `DarkTheme`, and the root carries `moka-scheme-auto` in place of `moka-dark`. Each of the library's rules on `.moka-dark` has a twin on `.moka-scheme-auto` under the dark media query. A rule of your own that has to apply from the first paint needs the same twin:

```css
.moka-dark .my-panel {
    border-color: var(--moka-color-outline-strong);
}

@media (prefers-color-scheme: dark) {
    .moka-scheme-auto .my-panel {
        border-color: var(--moka-color-outline-strong);
    }
}
```

The first paint is exact when the two themes share a look and style choices, as every preset pair and `MokaAppearance.ToThemes` do. With a new-design theme for dark and an original-design one for light, the tokens still follow the OS from the first paint, but the root's classes are `DarkTheme`'s until the browser answers.

A fixed appearance passes the same theme as both. The provider then has nothing to follow and draws that theme as it would through `Theme`. A provider nested inside one that follows the OS declares what differs from either of its themes, so it lands on its own theme in both schemes.

The first render weighs about what one theme did. A provider used to write its tokens twice, on `:root` and on its root, and now writes each theme once for both: 27.3 KB in place of 26.8 KB for the Red pair.

### Content Security Policy

The provider needs no `'unsafe-eval'`. By default the subtree's tokens go in an inline `style` attribute, which a policy without `'unsafe-inline'` for styles blocks. Pass the nonce your host puts in its `Content-Security-Policy` header, and every style element the provider writes carries it, with the subtree's tokens moved into a nonced style element scoped to the provider:

```razor
<MokaThemeProvider Theme="MokaTheme.Dark" Nonce="@CspNonce">
    @Body
</MokaThemeProvider>
```

The nonce covers what the provider writes. Component stylesheets (`{AssemblyName}.styles.css` and `moka.css`) load under `style-src 'self'`, but some components set inline `style` attributes for computed sizes and positions, which a policy without `'unsafe-inline'` also blocks. Allow those with `style-src-attr 'unsafe-inline'` if you use them.

### Testing with bUnit

The provider writes its token styles one way on a static render and another on an interactive one, so it reads `RendererInfo`. Blazor's static renderer HTML-encodes text, and a style element never decodes it, so on prerendered and static pages the styles go out as markup. An interactive render writes them as text, which reaches the page as written. bUnit throws when a component reads `RendererInfo` that a test didn't set, so a test that renders a `MokaThemeProvider`, or a component holding one, sets it first:

```csharp
public class MyPageTests : BunitContext
{
    public MyPageTests() => SetRendererInfo(new RendererInfo("Server", isInteractive: true));
}
```

Setting it starts bUnit's service provider, so register services before calling it.

## Colors and Style

A theme is two separate choices: its **colors**, and its **style**. Pick the colors from a preset, then change any part of the style. Changing one leaves the other alone.

### Colors

| Preset | Light partner | Colors |
|---|---|---|
| `MokaTheme.Red` (also `MokaTheme.Default`) | `MokaTheme.RedLight` (also `MokaTheme.DefaultLight`) | Neutral graphite with a red accent |
| `MokaTheme.Gate` | `MokaTheme.GateLight` | Blue-grey with a blue accent |
| `MokaTheme.Crisp` | `MokaTheme.CrispLight` | The same as Gate, with the style choices set tight (below) |
| `MokaTheme.Matrix` | `MokaTheme.MatrixLight` | Near black with red-tinted borders and a red accent |
| `MokaTheme.Ember` | `MokaTheme.EmberLight` | Matrix's colors, with the Moka principles chosen as style (below) |

```razor
<MokaThemeProvider Theme="MokaTheme.Gate">
    @Body
</MokaThemeProvider>
```

Colors mean something on all of these. Green says allowed or good, amber limited, red blocked or wrong, blue your own or automatic, and the accent is for primary actions and what's selected. `WithDark` stays on the theme's colors, so `MokaTheme.Red.WithDark(false)` gives `RedLight`'s palette.

To change only the colors of a theme you've already styled, use `WithSurfaces` and `WithAccent`:

```csharp
MokaTheme theme = styled.WithSurfaces(MokaSurfaces.NearBlack).WithAccent(MokaAccent.Red);
```

### Style

| Choice | Method | Values (first is the default) |
|---|---|---|
| Density | `WithDensity(MokaDensity)` | `Comfortable`, `Compact` |
| Text size | `WithTextSize(MokaTextSize)` | `Normal` (14 px), `Small` (13 px) |
| Corners | `WithCorners(MokaCorners)` | `Soft` (20 px cards), `Medium` (14 px), `Tight` (10 px) |
| Depth | `WithElevation(MokaElevation)` | `Shadow`, `Glow` (a thin accent ring and a faint accent glow), `Line` (the panel's own border alone). How popups, menus, dialogs, floating bars and anything else that floats stand off the page, through `--moka-shadow-3`, `-4`, `-popup`, `-popup-lg` and `-modal`. Cards keep their shadow |
| Main button | `WithMainButton(MokaMainButton)` | `Solid`, `Tinted`, `Outline` |
| Text buttons | `WithTextButtons(MokaTextButtonColor)` | `Accent`, `Neutral` (quiet text that takes the accent on hover and keyboard focus). Text buttons at the primary color, such as Cancel; one given another `Color` keeps it |
| Buttons and titles | `WithLetterCase(MokaLetterCase)` | `Sentence`, `Uppercase`, `Controls` (buttons, chips, tabs and card titles uppercase, while page titles, dialog titles and other headings stay as written with the tight spacing of `Sentence`) |
| Title font | `WithTitleFont(MokaTitleFont)` | `SpaceGrotesk`, `Inter`, `JetBrainsMono` |
| Page titles | `WithTitleSize(MokaTitleSize)` | `Display` (30 px, 20 px with small text), `Compact` (17 px). `MokaPageHeader`'s title, a level 1 `MokaHeading` and a chart's large title |
| Numbers | `WithNumberFont(MokaNumberFont)` | `Title` (the title font), `Mono` (JetBrains Mono). Big numbers apart from titles: `MokaStat` values, fact tiles included, and `MokaGauge` readings |
| Selected and focused | `WithSelection(MokaSelection)` | `Ring`, `Flat`, `Glow` |
| Current page | `WithCurrentPlace(MokaCurrentPlace)` | `Ring` (drawn like a selected row), `Solid` (filled with the accent, with a soft glow), `SolidInset` (filled, with its glow held inside the row). Where you are in the app: the current page in the rail and side menu, the account card when one of its pages shows, and a settings list's current section. Rows picked in tables and lists keep `WithSelection` |
| Status bar | `WithStatusBar(MokaStatusBarLook)` | `Standard`, `Accent`, `Hairline`, `Floating`, `Chips`, `Segments`, `Terminal`. For bars that don't set a `Look` of their own |
| Descriptions | `WithDescriptions(bool)` | Shows or hides text saying what a thing is for, such as `MokaPageHeader.Lead` and anything with the `moka-about` class. Lines that can say either take a `MokaTextKind`: see [Help and Facts](#help-and-facts) |
| Label colors | `WithLabelTone(MokaLabelTone)` | `Vivid`, `Muted`, `Pastel`. How strong the named label colors are (`MokaLabelColor`, see [Label colors](/getting-started/label-colors)) |
| Toasts | `WithToasts(MokaToastLook)` | `Standard`, `ToneEdge`, `Tinted`, `IconTile`, `Snackbar`, `Pill`, `Terminal`. For toast hosts that don't set a `Look` of their own |
| Toast stack | `WithToastStacking(MokaToastStacking)` | `List`, `Pile` (newer toasts cover older ones and the pile fans out on hover or focus) |
| Notifications | `WithNotifications(MokaNotificationLook)` | `Standard`, `Inbox`, `Cards`, `Compact`, `Grouped`, `Timeline`, `Terminal`. For notification centers and bells |
| Popups | `WithPopups(MokaPopupLook)` | `Standard`, `Flat`, `Elevated`, `Glass`, `AccentTint`, `Contrast`, `Terminal`. Menus, context menus, popovers, hover cards and the box around lists that open from a field |
| Lists | `WithLists(MokaListLook)` | `Standard`, `Check`, `Solid`, `Attached`, `Radio`, `Compact`, `Terminal`. The rows of lists that open from a field, such as `MokaSelect`'s |
| Dialogs | `WithDialogs(MokaDialogLook)` | `Standard`, `Bands`, `IconLead`, `Centered`, `Terminal` |
| Buttons | `WithButtons(MokaButtonLook)` | `Standard`, `Raised`, `Soft`, `Pill`, `Glow`, `Offset`, `Gradient`, `Ghost`. The main button, corners and letter case still apply on top |
| Disabled buttons | `WithDisabledButtons(MokaDisabledButtonLook)` | `Faded` (the default), `Muted`, `Outline`. Muted and Outline draw every disabled button in neutral colors whatever its look. See [Button](/components/button#disabled-looks) |
| Pressed Quiet buttons | `WithPressedButtons(MokaPressedButtonLook)` | `Tint` (the default), `Raised`, `AccentIcon`, `Ring`, `Bar`. How a pressed `Quiet` toggle is drawn. See [Button](/components/button#pressed-looks) |
| Pressed button fill | `WithPressedButtonFill(MokaPressedButtonFill)` | `Tinted` (the default), `Solid`. How a pressed toggle of any other variant is drawn |
| Control heights | `WithControlHeights(MokaControlHeights)` | `Standard` (the default: a medium button is 38 px beside a 40 px field), `Matched` (buttons, toggle groups and segmented controls take a field's height at every `Size`, from `--moka-control-height` and its steps, so a row of mixed controls lines up). Every provider sets it for what it holds |
| Tooltips | `WithTooltips(MokaTooltipLook)` | `Standard`, `Flat`, `Elevated`, `Glass`, `AccentTint`, `Contrast`, `Terminal`, the popup looks sized for a tooltip. Chart tooltips take the look's colors, border, corners, shadow, blur and font too. See [Tooltip](/components/tooltip#looks-and-styles) |
| Tooltip arrows | `WithTooltipArrows(bool)` | Off, on. An arrow at the trigger, which follows the tooltip when the browser moves it to another side for room |
| Tooltip motion | `WithTooltipMotion(MokaTooltipMotion)` | `Fade`, `Slide` (a few pixels away from the trigger), `Grow` (from the trigger's side), `Instant`. With reduced motion asked for, `Slide` and `Grow` fade |
| Tooltip size | `WithTooltipSize(MokaTooltipSize)` | `Standard`, `Compact`, `Roomy` |
| Callouts | `WithCallouts(MokaCalloutLook)` | `Standard` (filled with the severity's tint), `Edge` (a 3 px edge in the severity's color over a 6% tint). `MokaCallout`, and `MokaAlert` unless it's outlined |
| Switches | `WithSwitches(MokaSwitchLook)` | `Standard` (a solid track), `Tinted` (a tint of the switch's color in a ring, and a knob in that color with a small glow). A switch's `Color` still sets its tone |
| Settings headers | `WithSettingsHeaders(MokaSettingsHeaderLook)` | `Standard`, `Tinted` (the icon on a tint of the accent in a ring, and what's set now as a quiet monospace line under the title). `MokaSettingsForm` |
| Component style | `WithComponentStyle(MokaComponentStyle)` | `Standard`, `Soft`, `Terminal`. Sets toasts, notifications, popups, lists, dialogs and buttons in one step, leaving the toast stack and the tooltips alone. `Soft` is icon tile toasts, an inbox, elevated popups, check lists, icon lead dialogs and soft buttons; `Terminal` is every one of them `Terminal`, with glowing buttons |
| Charts | `WithCharts(MokaChartLook)` | `Standard`, `Quiet`, `Dense`, `Soft`, `Bold`. How every chart is drawn: grid, ticks, legend, points, tooltips and the keyboard together. A chart's own `Look` wins. See [Chart Looks](/components/chart-looks) |
| Chart colors | `WithChartPalette(MokaChartPalette)` | `Standard` (the theme's colors in turn), `Reference` (eight hues checked for color-blind readers on light and dark), `AccentFirst` (the accent, then the reference hues), `Muted` |
| Chart texture | `WithChartTexture(MokaChartTexture)` | `None`, `Hatched` (each series hatched at its own angle on screen, so series tell apart without color). A chart's own `Texture` wins |
| Chart print | `WithChartPrint(MokaChartPrint)` | `AsShown`, `Hatched` (colors kept, every series hatched), `Ink` (no color, ink hatching). How charts print and how they show under forced colors |

```csharp
MokaTheme theme = MokaTheme.Red
    .WithDensity(MokaDensity.Compact)
    .WithCorners(MokaCorners.Medium)
    .WithTitleFont(MokaTitleFont.Inter)
    .WithSelection(MokaSelection.Flat);
```

The component looks work the same way. A component style sets six of them, and a later call changes one:

```razor
<MokaThemeProvider Theme="_theme">
    @Body
</MokaThemeProvider>

@code {
    private readonly MokaTheme _theme = MokaTheme.Red
        .WithComponentStyle(MokaComponentStyle.Soft)
        .WithPopups(MokaPopupLook.Glass)
        .WithToastStacking(MokaToastStacking.Pile)
        .WithTooltips(MokaTooltipLook.Elevated)
        .WithTooltipArrows(true);
}
```

A component's own `Look` parameter wins over the theme's choice for that one component. `MokaAppearancePanel` offers all of these to the person using the app, with `MokaAppearanceRows.ComponentStyle` and `MokaAppearanceRows.Components` (the tooltip rows included), and the chart choices with `MokaAppearanceRows.ChartsGroup` (see [Appearance Panel](/components/appearance-panel)).

`MokaTheme.Crisp` is Gate's colors with `Compact`, `Small`, `Tight`, `Inter` and `Flat` already chosen, for tools that need to show a lot at once. Each of those can still be changed.

`MokaTheme.Ember` is Matrix's near-black colors with the Moka principles already chosen: `WithElevation(Glow)`, `WithTextButtons(Neutral)`, `WithNumberFont(Mono)`, `WithCallouts(Edge)`, `WithCorners(Tight)`, `WithTitleFont(Inter)`, `WithTitleSize(Compact)`, `WithCurrentPlace(SolidInset)`, `WithSwitches(Tinted)` and `WithSettingsHeaders(Tinted)`. Red stays an accent rather than a fill, and floating panels glow instead of casting a shadow. Each choice can still be changed on top:

```csharp
MokaTheme theme = MokaTheme.Ember.WithNumberFont(MokaNumberFont.Title);
```

### Help and Facts

`WithDescriptions(false)` hides text saying what a thing is for and keeps text saying what is so. A line under a name can be either: a field's helper text may say what the setting does, or give a rule, a warning or an example. Such a line says which with a `MokaTextKind`. `Fact`, the default, always shows. `Help` carries the `moka-about` class, so the theme hides it.

```razor
<MokaSwitch @bind-Value="_snapshots" Label="Snapshots"
            HelperText="A copy of the folder at each hour you pick." HelperKind="MokaTextKind.Help" />
<MokaTextField @bind-Value="_name" Label="Name" HelperText="Lowercase letters, digits and dashes." />
<MokaListItem Text="Backups" SecondaryText="Copies of your folders" SecondaryKind="MokaTextKind.Help" />
```

| Line | Says which with | Default |
|------|-----------------|---------|
| Helper text of every field in `Moka.Red.Forms` | `HelperKind` | `Fact`. An error always shows |
| `MokaRadioItem.Hint` | `HintKind` | `Fact` |
| `MokaListItem.SecondaryText` | `SecondaryKind` | `Fact` |
| `MokaCard.Subtitle`, `MokaGlassCard.Subtitle` | `SubtitleKind` | `Fact` |
| `MokaBentoItem.Description` | `DescriptionKind` | `Fact` |
| `MokaStat.HelpText` | `HelpTextKind` | `Fact` |
| `MokaCommand.Description` in the command palette | `DescriptionKind` | `Fact` |
| `MokaAppearanceRow.Hint` | `HintKind` | `Fact` |
| The lines under `MokaAppearancePanel`'s palette cards and System mode | `HintKind` on the panel | `Fact` |
| A `MokaSchemaForm` setting's `description` | `DescriptionKind` on the form, `"x-always-show-description": true` on a setting | `Help`, since JSON Schema's `description` says what a setting is for |

Always help: `MokaPageHeader.Lead` and `LeadContent`, `MokaSettingsForm.Lead`, `MokaSettingsGroup.Help`, and a `MokaDataList` item's `Help` unless `AlwaysShowHelp` is set. Never hidden: warnings, errors, empty states, `MokaPageHeader.Said` and `MokaSettingsForm.Now`.

A hidden help line under a field is still the field's `aria-describedby`, so a screen reader reads it with the field.

### The Original Design

`MokaTheme.Dark` and `MokaTheme.Light` are the original design, and they render exactly as they always have: near-black or light surfaces, glow rings, uppercase, small, outlined buttons. An app that names them keeps that look when it upgrades. The style choices above do nothing on them. For those colors with the style choices, use `MokaTheme.Matrix`.

`MokaTheme.Look` says which design a theme belongs to: `MokaLook.Matrix` for the original, `MokaLook.Gate` for everything else.

> A provider nested inside another one takes its colors and style tokens, but a `MokaLook.Matrix` theme nested inside any other theme still gets the new design's component rules. Nest the other way round if you need both on a page.

### Toggling at Runtime

Bind to a boolean state field to support a user-controlled toggle:

```razor
<MokaThemeProvider Theme="_isDark ? MokaTheme.Default : MokaTheme.DefaultLight">
    <MokaToolbar>
        <MokaButton OnClick="() => _isDark = !_isDark">Toggle Theme</MokaButton>
    </MokaToolbar>
</MokaThemeProvider>

@code {
    private bool _isDark = true;
}
```

### Accents

Seven presets ship as `MokaAccent.Blue`, `Violet`, `Cyan`, `Orchid`, `Pink`, `Silver` and `Red`. Red is the default theme's accent, and on it a primary button and an error share a color, so errors stay apart by their icons and words.

```csharp
MokaTheme theme = MokaTheme.Gate.WithAccent(MokaAccent.Cyan);
```

Any other color works too. It's read as a hue and a saturation, and each shade is found by its contrast, so every hue stays readable in both schemes. That means `Palette.Primary` can differ from the color you pass. On `MokaTheme.Dark` and `Light` the color you pass becomes the primary as it is.

```csharp
MokaTheme theme = MokaTheme.Gate.WithAccent("#3cc8e6");
MokaAccent accent = MokaAccent.FromHue(250, saturation: 0.6);
```

### Contrast

`WithHighContrast()` swaps in stronger secondary text and borders, and `WithHighContrast(false)` gives back exactly what was there before, your own colors included. It has no effect on `MokaTheme.Dark` or `Light`.

A theme keeps the accent you gave it through a change of scheme, so the order of the calls doesn't matter:

```csharp
MokaTheme theme = MokaTheme.Gate.WithAccent(MokaAccent.Violet).WithDark(false); // still violet
```

### Checking Contrast

`CheckContrast()` measures every text-on-background and line-on-background pair the library draws from a theme: body and secondary text on each surface, links, the accent's and meanings' text, code colors, label inks and the edges of controls. Each check has the token names, the colors they resolve to, the WCAG ratio, APCA's Lc and what the pair needs (4.5:1 for text, 3:1 for icons and control lines). On the original design (`MokaTheme.Dark` and `Light`) the edges of controls are informational, since that design keeps the look it has, unless a seed asks for more contrast; `Dark` and `Light` pass their own report.

```csharp
MokaContrastReport report = theme.CheckContrast();

foreach (MokaContrastCheck failure in report.Failures)
{
    Console.WriteLine($"{failure.Foreground} on {failure.Background}: {failure.Ratio:0.00}, needs {failure.RequiredRatio}");
}
```

`TryResolveColor` works a single token or value out the same way, `var()` and `color-mix()` included:

```csharp
theme.TryResolveColor("--moka-color-primary-row", out MokaSrgb row);
```

## Themes From a Seed

`MokaTheme.FromSeed` derives a whole new-design theme from a few colors. Surfaces, borders and text are worked out in OKLCH against the derived surfaces, so every text color meets its contrast target by construction, and the accent you pass is the primary color as it is.

```csharp
var seed = new MokaThemeSeed
{
    Accent = "#7c3aed",
    Neutral = "#1c1917",          // warm stone surfaces; leave it out for pure greys
    Success = "oklch(0.72 0.17 150)",
    Contrast = MokaSeedContrast.More // 7:1 text, 3:1 for every control line
};

MokaTheme dark = MokaTheme.FromSeed(seed, dark: true);
MokaTheme light = dark.WithDark(false);
```

`Neutral` sets the hue and strength of the greys, and `NeutralChroma` how much of it they take. The meanings (`Success`, `Warning`, `Error`, `Info`) are kept as given where they read and moved in lightness where they don't; left out, they take the new design's colors.

A seeded theme takes every style choice like a preset, and keeps its seed: `WithDark`, `WithHighContrast` and `WithAccent` derive it again, and `WithAccent` takes any CSS color there. `WithSeed` and `WithNeutral` turn a theme you already have into a seeded one, keeping its style choices:

```csharp
MokaTheme theme = MokaTheme.Red.WithCorners(MokaCorners.Tight).WithNeutral("#111723");
```

To design one by eye, [`MokaThemeStudio`](/components/theme-studio) does all of this in a page: pick a start, change the seeds, pick the style choices, pin tokens, read the contrast report on a sample app in both schemes, and copy the theme out as C#, JSON or CSS.

## Pinning a Token

`WithToken` holds one token at a value of your own, whatever the palette and style choices give it. The value is checked against the token's kind, a pin stays through every later change, including a change of scheme or accent, and `WithoutToken` lets it go. `Pins` lists them.

```csharp
MokaTheme theme = MokaTheme.Red
    .WithToken("--moka-radius-card", "6px")
    .WithToken("--moka-color-paper", "#fafaf5");
```

A pinned color doesn't move with the scheme, so pin one that reads on both, or pin it again after `WithDark`. `MokaTokens.All` lists every token with what it is for and its `moka.css` fallback, and `ToTokenMap()` gives a theme's values by name.

`WithDensity(0.75)` also still works: it scales the spacing tokens as well as swapping the layout tokens for their compact values.

## Custom Themes

A theme is composed of three records:

```csharp
MokaTheme
  ├── MokaPalette - colour tokens
  ├── MokaTypography - font family, sizes, weights, line heights
  └── MokaSpacing - spacing scale and border radius
```

### Creating a Custom Palette

`MokaPalette` exposes a static factory method and `with`-expression support:

```csharp
// Use the built-in light palette as a starting point
var palette = MokaPalette.Light with
{
    Primary     = "#1565c0",   // deep blue
    PrimaryDark = "#003c8f",
    Secondary   = "#6a1b9a",   // purple
    Success     = "#2e7d32",
    Error       = "#c62828",
};
```

### Creating a Custom Theme

```csharp
var myTheme = new MokaTheme
{
    Palette    = palette,
    Typography = MokaTypography.Default with { FontSizeBase = "14px" },
    Spacing    = MokaSpacing.Default,
};
```

### Applying the Theme

Pass the theme instance to `MokaThemeProvider`:

```blazor-preview
<MokaThemeProvider Theme="_theme">
    <MokaButton Color="MokaColor.Primary">Custom Blue Theme</MokaButton>
</MokaThemeProvider>

@code {
    private static readonly MokaTheme _theme = new()
    {
        Palette = MokaPalette.Light with
        {
            Primary     = "#1565c0",
            PrimaryDark = "#003c8f",
        },
    };
}
```

### Storing Themes in a Service

For larger apps, define themes centrally and inject them where needed:

```csharp
// Services/AppThemeService.cs
public sealed class AppThemeService
{
    public MokaTheme Light { get; } = new()
    {
        Palette = MokaPalette.Light with { Primary = "#1565c0" },
    };

    public MokaTheme Dark { get; } = new()
    {
        Palette = MokaPalette.Dark with { Primary = "#42a5f5" },
    };
}
```

```csharp
// Program.cs
builder.Services.AddSingleton<AppThemeService>();
```

```razor
@inject AppThemeService Themes

<MokaThemeProvider Theme="_isDark ? Themes.Dark : Themes.Light">
    @Body
</MokaThemeProvider>

@code {
    private bool _isDark;
}
```

### Theme Values From Outside the App

The provider writes the tokens into a `<style>` element, where a value holding `}` could end the `:root` rule and style the whole page. `ToCssVariables()` therefore leaves out any token whose value holds one of `; { } < > \`, and the value from `moka.css`, or from an outer provider, applies instead. This matters when theme values come from outside your code, such as an imported theme file or a color a user picked. A font family name written with CSS escapes (`\5FAE\8F6F`) is left out too: write the characters themselves. To reject a bad color up front, check it with `CssValues.IsColor` from `Moka.Red.Core.Utilities`.

## CSS Custom Properties

Every token `MokaThemeProvider` emits follows a `--moka-{category}-{name}` naming convention. You can consume these properties in your own CSS anywhere inside `.moka-root`.

### Colour Tokens

| Property | Description |
|---|---|
| `--moka-color-primary` | Primary brand colour |
| `--moka-color-primary-dark` | Darker shade of primary (hover states) |
| `--moka-color-on-primary` | Text colour on primary backgrounds |
| `--moka-color-secondary` | Secondary brand colour |
| `--moka-color-error` | Error / destructive colour |
| `--moka-color-warning` | Warning colour |
| `--moka-color-success` | Success / confirmation colour |
| `--moka-color-info` | Informational colour |
| `--moka-color-surface` | Card and panel background |
| `--moka-color-background` | Page background |
| `--moka-color-on-surface` | Primary text colour |
| `--moka-color-on-surface-variant` | Secondary/muted text colour |
| `--moka-color-outline` | Border and divider colour |
| `--moka-color-outline-variant` | Subtle border colour |
| `--moka-color-outline-strong` | Border that must show, such as on buttons and key caps |
| `--moka-color-outline-hover` | A border under the pointer |
| `--moka-color-surface-raised` | Row hover and floating bars |
| `--moka-color-neutral-bg` | Neutral pills and the selected segment |
| `--moka-color-on-surface-2` | Text a step quieter than the main colour, such as field labels |
| `--moka-color-icon` | Icons that are not the point of what they sit in |
| `--moka-color-primary-bg` | The tint behind something selected |
| `--moka-color-primary-text` | Text on that tint |
| `--moka-color-primary-row` | The active row |
| `--moka-color-primary-focus` | The accent at a fifth of its strength, for the soft glow that joins a field to its open list |

Success, warning, error and info each have a tint and three colours to use on it, here for success: `--moka-color-success-bg` (the tint), `--moka-color-success-ink` (short text), `--moka-color-success-text` (longer text) and `--moka-color-success-line` (a border). `--moka-color-error-soft` is for counts and field errors that sit directly on a surface.

Highlighted code has ten colors of its own: `--moka-code-text`, `-tag`, `-attribute`, `-string`, `-keyword`, `-type`, `-number`, `-comment`, `-punctuation` and `-directive`. They read the theme's roles and the label inks, so they follow the accent, the scheme and the label tone. Each reads 4.5:1 on a code block in every built-in theme, and comments and punctuation, which step back, 3:1.

### Typography Tokens

| Property | Description |
|---|---|
| `--moka-font-family` | Base font stack |
| `--moka-font-family-display` | Page titles and big numbers |
| `--moka-font-family-number`, `--moka-number-tracking` | Big numbers such as a stat's value: the title font and its tracking, unless `WithNumberFont` gives numbers their own |
| `--moka-font-family-figure` | Numbers in small places, such as a fact tile's value: the text font unless `WithNumberFont` says otherwise |
| `--moka-font-size-root` | The size text gets when nothing else sets one |
| `--moka-font-size-heading`, `--moka-font-size-card-title`, `--moka-font-size-dialog` | A level 1 heading, a card title and a dialog title |
| `--moka-font-size-menu`, `--moka-font-size-mono` | A row in a side menu, and an address or key among other text |
| `--moka-font-weight-heading` | Headings at levels 1 to 3 |
| `--moka-font-size-display` | Page titles (default `30px`) |
| `--moka-font-size-base` | Base font size (default `13px`) |
| `--moka-font-size-sm` | Small text |
| `--moka-font-size-lg` | Large text |
| `--moka-font-weight-normal` | Regular weight (400) |
| `--moka-font-weight-medium` | Medium weight (500) |
| `--moka-font-weight-bold` | Bold weight (700) |
| `--moka-line-height-base` | Base line height |
| `--moka-control-case`, `--moka-control-tracking` | `text-transform` and `letter-spacing` of buttons, chips and tags |
| `--moka-title-case`, `--moka-title-tracking` | The same for page, dialog, drawer and sheet titles |
| `--moka-card-title-case`, `--moka-card-title-tracking` | The same for card, panel and settings titles. They read the two above unless `MokaLetterCase.Controls` sets them |
| `--moka-chart-title-tracking` | The `letter-spacing` of a chart's title. Reads `--moka-heading-tracking` unless `MokaLetterCase.Controls` points it at the card titles' |

### Spacing Tokens

| Property | Description |
|---|---|
| `--moka-spacing-xs` | Extra-small spacing unit |
| `--moka-spacing-sm` | Small spacing unit |
| `--moka-spacing-md` | Medium spacing unit (base) |
| `--moka-spacing-lg` | Large spacing unit |
| `--moka-spacing-xl` | Extra-large spacing unit |
| `--moka-radius-sm` | Small border radius |
| `--moka-radius-md` | Medium border radius |
| `--moka-radius-lg` | Large border radius |
| `--moka-radius-full` | Pill / fully-rounded radius |
| `--moka-radius-card` | The corners of a card |
| `--moka-radius-popup` | The corners of dialogs, popovers and menus |

### Layout Tokens

| Property | Description |
|---|---|
| `--moka-page-gap` | Gap between the blocks of a page |
| `--moka-card-padding`, `--moka-card-gap` | A card's padding and the gap between its parts |
| `--moka-grid-gap` | Gap between the cells of a grid of cards |
| `--moka-panel-padding` | Padding of a panel inside a card |
| `--moka-inner-padding` | Padding of an inner card |
| `--moka-row-padding`, `--moka-item-padding` | Padding of a list row and of a small item |
| `--moka-control-height` | Height of a medium control |
| `--moka-control-height-xs`, `--moka-control-height-sm`, `--moka-control-height-lg` | Height of a control at the other sizes: the medium height less `--moka-spacing-xl`, less `--moka-spacing-md`, plus `--moka-spacing-md`. Fields, selects and pickers read them |
| `--moka-target-min` | The smallest width and height of something to click or tap, 24px as WCAG 2.2 asks (2.5.8). It doesn't follow density. The `moka-hit-target` class gives a small control a hit area of this size, centred on it, without changing how it looks. The library puts it on its close, dismiss and clear buttons, copy buttons and the page header's back link. It works on an element that doesn't clip its overflow and draws no `::after` of its own |
| `--moka-main-padding` | Padding of the main area of a page |
| `--moka-main-padding-top`, `--moka-main-padding-bottom` | Its top and bottom, read from it the way CSS reads a padding shorthand, for a `calc()` |
| `--moka-menu-row` | Height of a row in a side menu |
| `--moka-button-height`, `--moka-button-height-sm`, `--moka-button-height-lg` | Height of a button at each size |
| `--moka-button-padding`, `--moka-button-padding-sm` | Side padding of a button |
| `--moka-input-padding` | Side padding of a text input |
| `--moka-segment-height` | Height of a segment in a segmented control |
| `--moka-cell-padding` | Padding of a table cell |
| `--moka-pill-padding` | Padding of a tag, chip or pill |
| `--moka-button-primary-bg`, `-color`, `-border`, `-hover-bg`, `-hover-border` | How a primary button is drawn, set by `WithMainButton` |
| `--moka-button-text-color`, `--moka-button-text-hover-color` | A text button at the primary color, at rest and hovered, set by `WithTextButtons` |
| `--moka-callout-fill`, `--moka-callout-edge`, `--moka-callout-edge-radius` | How much of the filled look a callout or filled alert shows (`100%` or `0%`), how wide the edge down its start side is, and the corners beside it, set by `WithCallouts`. The component mixes its own severity colors by these |
| `--moka-switch-on-track`, `--moka-switch-on-ring`, `--moka-switch-on-knob`, `--moka-switch-on-knob-shadow` | A switch that is on, set by `WithSwitches`. They mix the switch's tone in through `currentColor`, which the track carries |
| `--moka-focus-ring` | The ring a focused control draws (a box-shadow). It is solid accent past a hairline of surface, at least 3:1 against cards, panels and the page on every built-in theme (`MokaTheme.Dark` keeps a soft glow inside it). `--moka-focus-ring-error` is the same ring in the error color, for a field in error. Under forced colors, where box-shadows are dropped, the control's transparent `--moka-focus-width` outline shows instead |
| `--moka-focus-glow` | The soft glow that joins a focused field to the list it has open, in the Attached list look |
| `--moka-selected-glow`, `--moka-selected-bar` | How a selected item or table row is marked, set by `WithSelection` |
| `--moka-current-bg`, `--moka-current-color`, `--moka-current-icon`, `--moka-current-shadow`, `--moka-current-edge`, `--moka-current-pill-ring` | How the place you are in the app is drawn, set by `WithCurrentPlace`. On the dark scheme a solid fill's text is the accent's dark ink, since white on the dark accent is about 3:1 |
| `--moka-about-display` | `block` or `none` for text saying what a thing is for, set by `WithDescriptions` |
| `--moka-label-{hue}`, `--moka-label-{hue}-bg`, `--moka-label-{hue}-ink` | The named label colors, one set per `MokaLabelColor` (17): the solid for dots and icons, the tint behind a tag, and the text on that tint. Set by `WithLabelTone` |
| `--moka-chart-1` to `--moka-chart-8`, `-up`, `-down`, `-muted`, `-grid`, `-axis`, `-band-1` to `-3`, `-seq-1` to `-5`, `-ord-1` to `-5`, `-zero` | The chart colors: eight series colors set by `WithChartPalette`, up and down, the greys behind the marks, three bands, a sequential and an ordinal ramp that follow the accent, and the zero line. On `MokaTheme.Dark` and `Light` each reads one of the tokens above. See [Chart Looks](/components/chart-looks) |
| `--moka-heading-tracking` | The `letter-spacing` of page titles and big numbers |

### Elevation / Shadow Tokens

| Property | Description |
|---|---|
| `--moka-shadow-0` | No shadow (elevation 0) |
| `--moka-shadow-1` | Subtle lift (elevation 1) |
| `--moka-shadow-2` | Medium lift (elevation 2) |
| `--moka-shadow-3` | High lift (elevation 3) |
| `--moka-shadow-4` | Highest lift (elevation 4) |
| `--moka-shadow-popup` | Dropdown/popup shadow |
| `--moka-shadow-popup-lg` | Large popup shadow (context menu, popover) |
| `--moka-shadow-modal` | Dialog/modal shadow |
| `--moka-shadow-subtle` | Toolbar/appbar shadow |

On `MokaTheme.Dark` the shadow tokens are glow rings in the accent. On the Gate look they are drop shadows, and on its dark scheme only for things that float. `WithElevation(MokaElevation.Glow)` turns the floating ones (`-3`, `-4`, `-popup`, `-popup-lg`, `-modal`) into a thin ring in `--moka-color-primary-ring` with a faint glow of the accent, and `Line` into `none`.

### Component Height Tokens

These follow the theme's density, and come from `MokaSpacing.StatusBarHeight`, `ToolbarHeight` and `ToolbarHeightDense`.

| Property | Comfortable | Compact | `MokaTheme.Dark`, `Light` | Description |
|---|---|---|---|---|
| `--moka-height-statusbar` | `28px` | `24px` | `22px` | Status bar height |
| `--moka-height-toolbar` | `52px` | `44px` | `40px` | Toolbar, command bar and app bar height |
| `--moka-height-toolbar-dense` | `44px` | `36px` | `32px` | The same when dense, and a tab strip |

### Using Tokens in Your Own CSS

```css
/* MyComponent.razor.css */
.my-panel {
    background: var(--moka-color-surface);
    border: 1px solid var(--moka-color-outline);
    border-radius: var(--moka-radius-md);
    padding: var(--moka-spacing-md);
    font-size: var(--moka-font-size-base);
    color: var(--moka-color-on-surface);
}

.my-panel__title {
    font-weight: var(--moka-font-weight-medium);
    color: var(--moka-color-primary);
}
```

## Theme Toggle Example

A complete light/dark toggle with theme persistence via `localStorage`:

```blazor-preview
@inject IJSRuntime JS

<MokaThemeProvider Theme="_isDark ? MokaTheme.Default : MokaTheme.DefaultLight">
    <MokaCard Style="max-width: 400px; margin: 2rem auto;">
        <div style="display: flex; align-items: center; justify-content: space-between;">
            <span>Dark Mode</span>
            <MokaButton OnClick="ToggleTheme">Toggle</MokaButton>
        </div>

        <MokaButton Color="MokaColor.Primary" Style="width: 100%;">Primary Action</MokaButton>
        <MokaButton Color="MokaColor.Secondary" Variant="MokaVariant.Outlined" Style="width: 100%;">Secondary Action</MokaButton>
    </MokaCard>
</MokaThemeProvider>

@code {
    private bool _isDark;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            var stored = await JS.InvokeAsync<string>("localStorage.getItem", "moka-theme");
            _isDark = stored == "dark";
            StateHasChanged();
        }
    }

    private async Task ToggleTheme()
    {
        _isDark = !_isDark;
        await JS.InvokeVoidAsync("localStorage.setItem", "moka-theme", _isDark ? "dark" : "light");
    }
}
```

## Summary

| Scenario | Approach |
|---|---|
| Default light theme | `<MokaThemeProvider>` with no parameters |
| Built-in dark theme | `Theme="MokaTheme.Dark"` |
| The Gate look | `Theme="MokaTheme.Gate"` or `MokaTheme.GateLight` |
| Runtime toggle | `Theme="_isDark ? MokaTheme.Default : MokaTheme.DefaultLight"` |
| Custom brand colours | `MokaPalette.Light with { Primary = "..." }` |
| A whole theme from a brand color | `MokaTheme.FromSeed(new MokaThemeSeed { Accent = "..." }, dark: true)` |
| Design a theme on a page and export it | [`MokaThemeStudio`](/components/theme-studio) |
| One token your own way | `theme.WithToken("--moka-radius-card", "6px")` |
| Check what a theme reads at | `theme.CheckContrast().Failures` |
| Your own fonts | `LoadFonts="false"` |
| Use tokens in CSS | `var(--moka-color-primary)` etc. inside `.moka-root` |
