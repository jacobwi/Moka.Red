namespace Moka.Red.Data.Heatmap;

/// <summary>A grid cell as <see cref="MokaHeatmap.CellTemplate" /> is given it.</summary>
/// <param name="Row">The cell's row, from 0.</param>
/// <param name="Column">The cell's column, from 0.</param>
/// <param name="Value">The cell's value; <c>double.NaN</c> for a cell nobody knows about.</param>
/// <param name="ValueText">
///     The value as the heatmap writes it, through <c>Formatter</c> when there is one, or <see cref="MokaHeatmap.UnknownText" />
///     for an unknown cell.
/// </param>
/// <param name="Label">What <see cref="MokaHeatmap.CellLabel" /> wrote for the cell, or null.</param>
public sealed record MokaHeatmapCellContext(int Row, int Column, double Value, string ValueText, string? Label)
{
	/// <summary>Whether anybody knows the cell's value.</summary>
	public bool IsKnown => double.IsFinite(Value);
}
