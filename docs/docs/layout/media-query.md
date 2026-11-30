---
title: Media Query
description: Whether a CSS media query matches the browser, in markup or from a service, told only when the answer flips.
order: 24
---

# Media Query

Most of a responsive layout belongs in CSS. Some of it can't: a details view that sits beside a list on a wide window
and opens as a sheet on a phone is a different component, with a focus trap on one side and none on the other. For
that, .NET needs to know whether a media query matches. `MokaMediaQuery` tells markup, and `IMokaMediaQueryService`
tells code. The browser keeps one listener per query however many components watch it, and nothing reaches .NET until
an answer flips.

A [bottom sheet](/components/bottom-sheet#side-pane-on-a-wide-window) or a [drawer](/components/drawer#side-pane-on-a-wide-window)
that should be a side pane on a wide window needs neither: it takes `PaneFrom`.

## MokaMediaQuery

| Name | Type | Default | Description |
|------|------|---------|-------------|
| `Query` | `string?` | -- | The media query, such as `(min-width: 1000px)` or one from `MokaMediaQueries`. Null or blank watches nothing |
| `Matches` | `bool?` | -- | Whether it matches, for `@bind-Matches`. The component reports it; a value passed in is only your copy |
| `MatchesChanged` | `EventCallback<bool?>` | -- | Raised once the browser first answers, then on each flip |
| `ChildContent` | `RenderFragment<bool?>?` | -- | Drawn with the answer, `null` until the browser has said |

It renders no element of its own.

```blazor-preview
<MokaMediaQuery Query="@MokaMediaQueries.MinWidth("1000px")">
    @if (context is null)
    {
        <MokaText>Asking the browser...</MokaText>
    }
    else
    {
        <MokaText>This window is @(context.Value ? "at least" : "under") 1000 px wide. Resize it to see the answer flip.</MokaText>
    }
</MokaMediaQuery>
```

To follow it in a field, bind it:

```razor
<MokaMediaQuery Query="@MokaMediaQueries.MaxWidth("720px")" @bind-Matches="_phone" />

@if (_phone == true)
{
    <MokaBottomSheet @bind-Open="_open">...</MokaBottomSheet>
}

@code {
    bool? _phone;
    bool _open;
}
```

## Before the browser answers

The answer is `null` until the browser has said. While prerendering and on a static page there is no browser to ask, so
it stays `null`. The first interactive render asks, and the answer arrives just after it. Anything that must look right
on the first paint belongs in CSS, with a media query or a container query.

## The service

`IMokaMediaQueryService` is scoped: one per circuit on Blazor Server, one per page on WebAssembly. `AddMokaRed()`,
`AddMokaRedCore()` and `AddMokaFeedback()` register it (`AddMokaMediaQueries()` on its own), and an app's own
registration wins. `MokaMediaQuery` in an app without it uses a service of its own.

```razor
@inject IMokaMediaQueryService Media
@implements IAsyncDisposable

@code {
    MokaMediaWatch? _watch;
    bool _wide;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender)
        {
            return;
        }

        _watch = await Media.WatchAsync(MokaMediaQueries.MinWidth("1000px"), async wide =>
        {
            _wide = wide;
            await InvokeAsync(StateHasChanged);
        });
        _wide = _watch.Matches == true;
        StateHasChanged();
    }

    public async ValueTask DisposeAsync()
    {
        if (_watch is not null)
        {
            await _watch.DisposeAsync();
        }
    }
}
```

- `WatchAsync(query, changed)` starts watching and returns a `MokaMediaWatch`, whose `Matches` is the answer now.
  Call it from `OnAfterRenderAsync`: the browser can't be asked while prerendering.
- `changed` runs on the renderer's thread each time the answer flips, never twice with the same one. It should deal
  with its own failures; a component hands them to `DispatchExceptionAsync`, as `MokaMediaQuery` does.
- `Matches(query)` is the last answer for a query something watches, `null` otherwise.
- Disposing the watch stops it. The browser stops listening to a query when its last watch goes, and the service
  lets go of everything when its scope ends.

## Common queries

`MokaMediaQueries` writes the ones apps ask for most:

| Member | Query |
|--------|-------|
| `MinWidth("1000px")` | `(min-width: 1000px)`. Any CSS length; a bare number is pixels |
| `MaxWidth("720px")` | `(max-width: 720px)` |
| `ReducedMotion` | `(prefers-reduced-motion: reduce)` |
| `DarkScheme` | `(prefers-color-scheme: dark)` |
| `CoarsePointer` | `(pointer: coarse)` |
| `CanHover` | `(hover: hover)` |

`MinWidth` and `MaxWidth` refuse anything that isn't a length, a percentage included, since a media query has no box
to take one of. `TryReadWidth` checks a width without throwing.
