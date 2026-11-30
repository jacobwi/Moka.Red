namespace Moka.Red.Data.Table;

/// <summary>How <see cref="MokaTable{TItem}" /> draws the box of a row that <c>RowSelectable</c> says can't be picked.</summary>
public enum MokaUnselectableBox
{
	/// <summary>
	///     A dimmed box that can't be ticked or unticked, the default. It stays a tab stop, so the reason
	///     (<c>UnselectableReason</c>) shows in its tooltip on focus as well as on hover, and is read as its description.
	/// </summary>
	Disabled,

	/// <summary>No box at all: the cell stays empty, and the reason is read to screen readers from the cell.</summary>
	Hidden
}
