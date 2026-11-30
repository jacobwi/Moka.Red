---
title: Sparkline
description: A small inline line chart, the kind that sits beside a number in a dashboard card.
order: 55
---

# Sparkline

`MokaSparkline` draws a polyline over its values with an optional area fill and a dot on the last
point. Pure SVG, so it themes and scales with the page around it.

## Parameters

| Name | Type | Default | Description |
|------|------|---------|-------------|
| `Values` | `IReadOnlyList<double>?` | -- | The values to draw. Null or fewer than two renders an empty box. `double.NaN` is a gap |
| `ShowArea` | `bool` | `true` | Whether the area under the line is filled |
| `ShowLastPoint` | `bool` | `true` | Whether a dot marks the last value that isn't a gap |
| `StrokeWidth` | `double` | `2` | Stroke width of the line, in pixels whatever the box's size. The dot is twice as wide, and at least 6 |
| `Label` | `string?` | -- | What the chart shows, for assistive technology |
| `Color` | `MokaColor?` | -- | Line color. Null = the theme's primary |
| `ColorValue` | `string?` | -- | Line color as a CSS color or a token such as `var(--moka-color-success)`. Wins over `Color`. Anything that isn't a color is ignored |
| `Height` | `string?` | -- | Height of the box as a CSS length such as `24px`, or a `calc()`, `var()`, `min()`, `max()` or `clamp()` of lengths. Anything else leaves it to `Size` |
| `Width` | `string?` | -- | Width of the box as a CSS length such as `200px` or `100%`, or a `calc()`, `var()`, `min()`, `max()` or `clamp()` of lengths. Wins over `FullWidth`. Anything else leaves it to `Size` |
| `FullWidth` | `bool` | `false` | The box fills the width of its container, such as a grid cell or a card, with any margin kept inside it. The height still comes from `Size` or `Height` |
| `Min` | `double?` | -- | The value at the bottom of the box. Null = the lowest value |
| `Max` | `double?` | -- | The value at the top of the box. Null = the highest value |
| `Muted` | `bool` | `false` | Draws the line and the area in the chart's muted gray, and only the last stretch and the last point in the color |
| `Positions` | `IReadOnlyList<double>?` | -- | Where each value sits across the box, one per value, in order, such as its time in Unix milliseconds. Null, or a list of another length, spaces the values evenly |
| `PositionMin` | `double?` | -- | With `Positions`, the position at the box's left edge. Null = the first position |
| `PositionMax` | `double?` | -- | With `Positions`, the position at the box's right edge. Null = the last position |
| `Size` | `MokaSize` | `Md` | The box the sparkline scales into |
| `Class` | `string?` | -- | Additional CSS classes |
| `Style` | `string?` | -- | Additional inline styles |

## Basic

```blazor-preview
<MokaSparkline Values="@(new[] { 3d, 7, 4, 8, 5, 9, 6 })" />
```

## Without the area fill

```blazor-preview
<MokaSparkline Values="@(new[] { 9d, 6, 8, 4, 7, 3, 5 })" ShowArea="false" />
```

## Colors and sizes

```blazor-preview
<MokaFlexbox Gap="MokaSpacingScale.Lg" Align="MokaAlign.Center">
    <MokaSparkline Values="@(new[] { 1d, 3, 2, 5 })" Color="MokaColor.Success" Size="MokaSize.Sm" />
    <MokaSparkline Values="@(new[] { 1d, 3, 2, 5, 4, 6 })" Color="MokaColor.Warning" Size="MokaSize.Md" />
    <MokaSparkline Values="@(new[] { 1d, 3, 2, 5, 4, 6, 5, 7 })" Color="MokaColor.Error" Size="MokaSize.Lg" />
</MokaFlexbox>
```

## Height, a token and a fixed scale

`Height` sets the box, `ColorValue` takes any color or token, and `Min` and `Max` fix the scale, so a line of percentages doesn't look full at 3%. A value outside the scale sits on the edge of the box.

```razor
<MokaSparkline Values="@(new[] { 3d, 7, 4, 8 })" Height="24px" ColorValue="var(--moka-color-success)" Min="0" Max="100" />
```

## Width and filling a cell

`Size` sets a box of its own, 7.5rem wide at `Md`, so a sparkline in a wider grid cell or card sits at the start
of it. `FullWidth` fills the container's width instead, with any margin kept inside, as `MokaButton.FullWidth` does,
and `Width` sets a width of your own, as `Height` does the height. The line stretches to the box and its strokes keep
their width (see [Stretched boxes](#stretched-boxes)).

```razor
<MokaGrid MinColumn="18rem">
    <MokaCard Title="Disk reads">
        <MokaSparkline Values="_reads" FullWidth Height="48px" />
    </MokaCard>
    <MokaCard Title="Disk writes">
        <MokaSparkline Values="_writes" Width="200px" />
    </MokaCard>
</MokaGrid>
```

## Gaps

`double.NaN` marks a value that's missing. The line and the area break there and start again at the next value, and the dot moves to the last value there is.

```razor
<MokaSparkline Values="@(new[] { 3d, 7, double.NaN, double.NaN, 8, 5 })" />
```

The last point carries a native tooltip with its value; a flat series draws a line through the
middle instead of collapsing onto an edge.

## Stretched boxes

The line stretches to fill whatever box it gets, so a sparkline set wider or taller than its `Size` still fills
it. The strokes don't stretch with it: the line keeps its `StrokeWidth` in pixels, and the dot on the last value is
drawn as a round cap on a zero-length line, the way `MokaLineChart` draws its points, so it stays round where a
circle would turn into an ellipse.

```razor
<MokaSparkline Values="@(new[] { 3d, 7, 4, 8, 5, 9, 6 })" Height="48px" Width="300px" />
```

## Muted, with the latest value in the color

`Muted` draws the line in the chart's muted gray and only the last stretch and the last point in the color, so a row
of tiles reads as background with the latest value standing out. `MokaStat.Spark` draws one this way.

```blazor-preview
<MokaSparkline Values="@(new double[] { 180, 196, 240, 228, 205, 214, 212 })" Muted="true" ShowArea="false" Size="MokaSize.Lg" />
```

## Values at uneven times

Values that came at uneven times keep their places with `Positions`: one number per value, such as its time in Unix
milliseconds, and the line spans the first to the last, or `PositionMin` to `PositionMax`. A chart's range strip draws
its overview this way on a time axis.

```razor
<MokaSparkline Values="_values" Positions="@(_times.Select(t => (double)t.ToUnixTimeMilliseconds()).ToArray())" />
```

## Long series

Up to 480 values are drawn point for point. A longer series is drawn from the lowest and the highest value of each of
240 equal runs (`MokaDownsampler.MinMax` in `Moka.Red.Core.Charts`), so every peak and dip survives at a fraction of
the markup, and a gap still breaks the line. With `Positions` the runs are equal spans of position rather than equal
counts of values. A week of minute samples costs about the same as a day of hours.

## Where it lives

`MokaSparkline` sits in the `Moka.Red.Primitives` package, in the namespace `Moka.Red.Primitives.Sparkline`, so
`MokaStat` can draw one.
