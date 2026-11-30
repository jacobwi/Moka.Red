using Bunit;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using Moka.Red.Primitives.LogViewer;
using Moka.Red.Primitives.Tooltip;

namespace Moka.Red.Primitives.Tests.Components;

/// <summary>
///     Rows keyed by entry. Unkeyed, a line arriving at the top had Blazor write every row in view again, each one now
///     showing the entry of the row above it. Keyed, the new row is added and the others move with their elements. Every
///     entry here has detail, so each row holds a tooltip component whose instance shows whether the row was moved or
///     rewritten in place.
/// </summary>
public sealed class MokaLogViewerRowKeyTests : BunitContext
{
	private static readonly DateTime At = new(2026, 11, 19, 9, 30, 0, DateTimeKind.Utc);

	private int _remoteTotal = 5;

	public MokaLogViewerRowKeyTests() => JSInterop.Mode = JSRuntimeMode.Loose;

	private static MokaLogEntry Line(int i) => new(At.AddSeconds(i), MokaLogLevel.Info, $"Line {i}", "Worker")
	{
		Properties = [new("Request", $"{i}")]
	};

	private static List<MokaLogEntry> Lines(int count) => [.. Enumerable.Range(0, count).Select(Line)];

	private static MokaTooltip[] Toggles(IRenderedComponent<MokaLogViewer> cut) =>
		[.. cut.FindComponents<MokaTooltip>().Select(static tip => tip.Instance)];

	private static string[] Messages(IRenderedComponent<MokaLogViewer> cut) =>
		[.. cut.FindAll(".moka-log-viewer__message").Select(static m => m.TextContent)];

	// Each answer builds its entries again, as a provider reading a log store does, so only their values can match.
	private ValueTask<ItemsProviderResult<MokaLogEntry>> NewestFirst(ItemsProviderRequest request)
	{
		int count = Math.Max(0, Math.Min(request.Count, _remoteTotal - request.StartIndex));
		MokaLogEntry[] rows = [.. Enumerable.Range(request.StartIndex, count).Select(i => Line(_remoteTotal - 1 - i))];
		return ValueTask.FromResult(new ItemsProviderResult<MokaLogEntry>(rows, _remoteTotal));
	}

	[Fact]
	public void NewestFirst_ALineAtTheTop_AddsOneRowAndMovesTheOthers()
	{
		List<MokaLogEntry> entries = Lines(3);
		IRenderedComponent<MokaLogViewer> cut = Render<MokaLogViewer>(p => p
			.Add(x => x.Entries, entries)
			.Add(x => x.Order, MokaLogOrder.NewestFirst));
		MokaTooltip[] before = Toggles(cut);

		entries.Add(Line(3));
		cut.Render(p => p.Add(x => x.Entries, entries));

		MokaTooltip[] after = Toggles(cut);
		Assert.Equal(["Line 3", "Line 2", "Line 1", "Line 0"], Messages(cut));
		Assert.DoesNotContain(after[0], before);
		Assert.Equal(before, after[1..]);
	}

	// A capped log drops its oldest line as each new one arrives, which moved every row up by one.
	[Fact]
	public void OldestFirst_TheOldestLineTrimmed_RemovesOneRowAndKeepsTheOthers()
	{
		List<MokaLogEntry> entries = Lines(4);
		IRenderedComponent<MokaLogViewer> cut = Render<MokaLogViewer>(p => p
			.Add(x => x.Entries, entries)
			.Add(x => x.MaxEntries, 3));
		MokaTooltip[] before = Toggles(cut);

		entries.Add(Line(4));
		cut.Render(p => p.Add(x => x.Entries, entries));

		MokaTooltip[] after = Toggles(cut);
		Assert.Equal(["Line 2", "Line 3", "Line 4"], Messages(cut));
		Assert.Equal(before[1..], after[..2]);
		Assert.DoesNotContain(after[2], before);
	}

	[Fact]
	public void UnderVirtualize_ALineAtTheTop_AddsOneRowAndMovesTheOthers()
	{
		List<MokaLogEntry> entries = Lines(3);
		IRenderedComponent<MokaLogViewer> cut = Render<MokaLogViewer>(p => p
			.Add(x => x.Entries, entries)
			.Add(x => x.Order, MokaLogOrder.NewestFirst)
			.Add(x => x.Virtualize, true));
		MokaTooltip[] before = Toggles(cut);

		entries.Add(Line(3));
		cut.Render(p => p.Add(x => x.Entries, entries));

		MokaTooltip[] after = Toggles(cut);
		Assert.Equal(["Line 3", "Line 2", "Line 1", "Line 0"], Messages(cut));
		Assert.DoesNotContain(after[0], before);
		Assert.Equal(before, after[1..]);
	}

	[Fact]
	public async Task AProvider_NewestFirst_ARefresh_AddsOneRowAndMovesTheOthers()
	{
		IRenderedComponent<MokaLogViewer> cut = Render<MokaLogViewer>(p => p
			.Add(x => x.ItemsProvider, NewestFirst)
			.Add(x => x.Order, MokaLogOrder.NewestFirst));
		MokaTooltip[] before = Toggles(cut);

		_remoteTotal++;
		await cut.InvokeAsync(cut.Instance.RefreshDataAsync);

		MokaTooltip[] after = Toggles(cut);
		Assert.Equal(["Line 5", "Line 4", "Line 3", "Line 2", "Line 1", "Line 0"], Messages(cut));
		Assert.DoesNotContain(after[0], before);
		Assert.Equal(before, after[1..]);
	}

	// Lines that match in every value can't be told apart, so they go unkeyed: Blazor throws on two siblings with one key.
	[Fact]
	public void LinesThatMatch_DoNotThrow_AndTheOthersStillMove()
	{
		MokaLogEntry repeated = new(At, MokaLogLevel.Warning, "Retrying", "Worker") { Properties = [new("Attempt", "1")] };
		List<MokaLogEntry> entries = [Line(0), repeated, repeated with { }, Line(1)];
		IRenderedComponent<MokaLogViewer> cut = Render<MokaLogViewer>(p => p
			.Add(x => x.Entries, entries)
			.Add(x => x.Order, MokaLogOrder.NewestFirst));
		MokaTooltip[] before = Toggles(cut);

		entries.Add(Line(2));
		cut.Render(p => p.Add(x => x.Entries, entries));

		Assert.Equal(["Line 2", "Line 1", "Retrying", "Retrying", "Line 0"], Messages(cut));
		Assert.Same(before[0], Toggles(cut)[1]);
		Assert.Same(before[^1], Toggles(cut)[^1]);
	}

	[Fact]
	public void UnderVirtualize_LinesThatMatch_GoUnkeyed()
	{
		MokaLogEntry repeated = new(At, MokaLogLevel.Warning, "Retrying", "Worker");
		IRenderedComponent<MokaLogViewer> cut = Render<MokaLogViewer>(p => p
			.Add(x => x.Entries, [Line(0), repeated, repeated with { }, Line(1)])
			.Add(x => x.Virtualize, true));

		object?[] keys = [.. LogViewerVirtualRows.All(cut).Items.Select(static row => row.Key)];

		Assert.NotNull(keys[0]);
		Assert.Null(keys[1]);
		Assert.Null(keys[2]);
		Assert.NotNull(keys[3]);
	}

	// A key the app gives tells lines that match apart, so each keeps its row.
	[Fact]
	public void AKey_TellsLinesThatMatchApart()
	{
		MokaLogEntry first = new(At, MokaLogLevel.Warning, "Retrying", "Worker") { Key = 41L };
		IRenderedComponent<MokaLogViewer> cut = Render<MokaLogViewer>(p => p
			.Add(x => x.Entries, [first, first with { Key = 42L }])
			.Add(x => x.Virtualize, true));

		Assert.Equal([41L, 42L], LogViewerVirtualRows.All(cut).Items.Select(static row => row.Key));
		Assert.NotEqual(first, first with { Key = 42L });
	}

	// The line's own values, not the record: a provider builds its properties again for every answer, and they compare by
	// reference.
	[Fact]
	public void WithoutAKey_ARowIsKeyedByItsLine_NotItsProperties()
	{
		IRenderedComponent<MokaLogViewer> cut = Render<MokaLogViewer>(p => p
			.Add(x => x.Entries, [Line(0)])
			.Add(x => x.Virtualize, true));

		object? before = LogViewerVirtualRows.All(cut).Items.Single().Key;
		cut.Render(p => p.Add(x => x.Entries, [Line(0)]));
		object? after = LogViewerVirtualRows.All(cut).Items.Single().Key;

		Assert.NotNull(before);
		Assert.Equal(before, after);
	}
}
