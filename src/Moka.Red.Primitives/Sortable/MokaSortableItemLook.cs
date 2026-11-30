namespace Moka.Red.Primitives.Sortable;

/// <summary>How a <see cref="MokaSortable{TItem}" /> draws the box around each item.</summary>
public enum MokaSortableItemLook
{
	/// <summary>A bordered, padded row on the surface color that lights on hover. The default.</summary>
	Framed,

	/// <summary>
	///     No border, padding or background: the template is the item, for templates that are cards in their own right.
	///     The template fills the item's width, and the focus ring and the picked-up shadow still go round the item.
	/// </summary>
	Plain
}
