namespace Moka.Red.Core.Enums;

/// <summary>
///     How a side pane sits in the row around it: a <c>MokaBottomSheet</c> or <c>MokaDrawer</c> drawn as a pane from its
///     <c>PaneFrom</c> width up.
/// </summary>
public enum MokaPanePlacement
{
	/// <summary>As tall as the row it sits in, so beside a long list its content can scroll out of view with the page.</summary>
	Stretch,

	/// <summary>As tall as its content, at the top of the row, scrolling with the page.</summary>
	Start,

	/// <summary>
	///     At the top of the row and kept in view while the page scrolls, below a fixed app bar and above an action bar,
	///     never taller than the window; its content scrolls inside it.
	/// </summary>
	Sticky
}
