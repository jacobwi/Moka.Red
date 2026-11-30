using Moka.Red.Core.Enums;
using Moka.Red.Core.Icons;

namespace Moka.Red.ContextMenu;

/// <summary>
///     Defines a single item in a context menu.
/// </summary>
public sealed class MokaContextMenuItem
{
	/// <summary>Display text.</summary>
	public required string Text { get; init; }

	/// <summary>Icon shown before text.</summary>
	public MokaIconDefinition? Icon { get; init; }

	/// <summary>
	///     A label color for the item, such as each choice under "Color". An item without an <see cref="Icon" /> shows it
	///     as a swatch in the icon's place, and one with an icon draws the icon in it. It keeps its color on a hovered or
	///     lit row, and a checked item shows its check beside it. The shades follow the theme, light or dark, and
	///     <c>MokaTheme.WithLabelTone</c>. The swatch is hidden from screen readers, so <see cref="Text" /> should name the
	///     color.
	/// </summary>
	public MokaLabelColor? Label { get; init; }

	/// <summary>
	///     Any CSS color for the swatch or icon, in place of <see cref="Label" />: a hex value, a color keyword or a color
	///     function such as <c>var()</c>. It wins over <see cref="Label" />, and a value that isn't a CSS color is ignored.
	/// </summary>
	public string? ColorValue { get; init; }

	/// <summary>Whether this item is disabled.</summary>
	public bool Disabled { get; init; }

	/// <summary>
	///     A second line under the text, muted, such as why a disabled item can't be picked now. It stays readable while the
	///     item is disabled, and screen readers hear it as the item's description. None by default.
	/// </summary>
	public string? Hint { get; init; }

	/// <summary>
	///     Draws the item in the error color, its icon too, on a red tint when it is hovered or lit by the keyboard, for an
	///     action such as Delete. A colored icon (<see cref="Label" />, <see cref="ColorValue" />) keeps its color. The look
	///     only: ask before anything that can't be undone.
	/// </summary>
	public bool Danger { get; init; }

	/// <summary>Whether to show a divider line before this item.</summary>
	public bool DividerBefore { get; init; }

	/// <summary>
	///     Whether this item is checked: it shows a check, and screen readers hear it as a checked menu item
	///     (<c>menuitemcheckbox</c> with <c>aria-checked</c>). An item with children or an address stays a plain menu item.
	/// </summary>
	public bool Checked { get; init; }

	/// <summary>Keyboard shortcut hint displayed on the right (e.g., "Ctrl+C").</summary>
	public string? Shortcut { get; init; }

	/// <summary>Nested sub-menu items. When set, this item shows a sub-menu on hover.</summary>
	public IReadOnlyList<MokaContextMenuItem>? Children { get; init; }

	/// <summary>Custom CSS class for this item.</summary>
	public string? CssClass { get; init; }

	/// <summary>
	///     Click handler. Not called if Disabled or has Children (sub-menu parent). It runs from the menu, so only the menu
	///     redraws afterwards, unless the menu was opened with an owner (for example
	///     <see cref="IMokaContextMenuService.Show(Microsoft.AspNetCore.Components.Web.MouseEventArgs, IReadOnlyList{MokaContextMenuItem}, Microsoft.AspNetCore.Components.IHandleEvent?)" />
	///     or <see cref="MokaContextMenuTrigger.Owner" />), which then redraws as an EventCallback's receiver does.
	/// </summary>
	public Func<Task>? OnClick { get; init; }

	/// <summary>Synchronous click handler alternative. Runs through the menu's owner the same way.</summary>
	public Action? OnClickSync { get; init; }

	/// <summary>
	///     The address the item opens. The row is then a link, so a middle click and the browser's "copy link" work. A click
	///     follows it, and Enter or Space follows it after <see cref="OnClick" /> runs; either way the menu closes. A
	///     <c>javascript:</c>, <c>vbscript:</c> or <c>data:</c> address is never used, and an item with
	///     <see cref="Children" /> ignores it.
	/// </summary>
	public string? Href { get; init; }

	/// <summary>
	///     Where <see cref="Href" /> opens: <c>_blank</c> for a new tab, or a window's name. Such a row gets
	///     <c>rel="noopener noreferrer"</c>, an external-link mark and <see cref="MokaContextMenu.NewTabText" /> for screen
	///     readers. Enter or Space opens the tab before <see cref="OnClick" /> runs, while the browser still counts the key
	///     press (five seconds in Chromium, Firefox and WebKit). Null, <c>_self</c>, <c>_parent</c> and <c>_top</c> open it in
	///     the page.
	/// </summary>
	public string? Target { get; init; }

	/// <summary>Whether this item has a sub-menu.</summary>
	public bool HasChildren => Children is not null && Children.Count > 0;
}
