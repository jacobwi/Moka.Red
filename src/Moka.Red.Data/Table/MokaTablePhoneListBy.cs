namespace Moka.Red.Data.Table;

/// <summary>
///     Whose width turns a <see cref="MokaTable{TItem}" /> into its phone list (the two-line rows its columns'
///     <see cref="MokaColumn{TItem}.Phone" /> slots lay out) below 720 px, and the <see cref="Moka.Red.Core.Theming.MokaTableLook.List" />
///     look between its narrow and wide spacing.
/// </summary>
public enum MokaTablePhoneListBy
{
	/// <summary>The window's, through a media query. A table in a narrow panel of a wide window stays a table.</summary>
	Window,

	/// <summary>
	///     The table's own, through a container query on its root, so a table in a narrow panel, a side sheet or a column
	///     of a dashboard is a list wherever the window is. The root then fills the width it is given, as any query
	///     container must, since it takes no width from what it holds.
	/// </summary>
	Container
}
