using Bunit;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using Moka.Red.Primitives.LogViewer;

namespace Moka.Red.Primitives.Tests.Components;

/// <summary>
///     What a virtualized log viewer hands Virtualize: its provider asked for every row, the way Virtualize asks for the
///     rows in view.
/// </summary>
internal static class LogViewerVirtualRows
{
	public static Virtualize<MokaLogViewer.LogRow> Virtualize(IRenderedComponent<MokaLogViewer> cut) =>
		cut.FindComponent<Virtualize<MokaLogViewer.LogRow>>().Instance;

	public static ItemsProviderResult<MokaLogViewer.LogRow> All(IRenderedComponent<MokaLogViewer> cut)
	{
		ValueTask<ItemsProviderResult<MokaLogViewer.LogRow>> answer =
			Virtualize(cut).ItemsProvider!(new ItemsProviderRequest(0, int.MaxValue, CancellationToken.None));
		if (!answer.IsCompletedSuccessfully)
		{
			throw new InvalidOperationException("A viewer's own entries are handed to Virtualize at once.");
		}

		return answer.Result;
	}

	public static IReadOnlyList<MokaLogEntry> Entries(IRenderedComponent<MokaLogViewer> cut) =>
		[.. All(cut).Items.Select(static row => row.Entry)];
}
