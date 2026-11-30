using Microsoft.AspNetCore.Components;
using Moka.Red.Core.Base;
using Moka.Red.Core.Icons;
using Moka.Red.Core.Utilities;
using Moka.Red.Icons;

namespace Moka.Red.Primitives.Sortable;

/// <summary>
///     The grip a <see cref="MokaSortable{TItem}" /> item is dragged by, placed where an <c>ItemTemplate</c> wants it, such
///     as in a card's header. With <see cref="MokaSortable{TItem}.DragHandle" /> on, only a grip starts a drag, and an item
///     whose template places one gets no grip of its own from the list. It's 14 px with a 24 px hit area, and hidden from
///     screen readers, since items move from the keyboard on the item itself.
/// </summary>
public partial class MokaSortableHandle : MokaComponentBase
{
	/// <summary>The grip's icon. Defaults to <c>MokaIcons.Action.GripVertical</c>.</summary>
	[Parameter]
	public MokaIconDefinition Icon { get; set; } = MokaIcons.Action.GripVertical;

	/// <inheritdoc />
	protected override string RootClass => "moka-sortable-handle";

	/// <inheritdoc />
	protected override string CssClass => new CssBuilder(RootClass)
		.AddClass("moka-hit-target")
		.AddClass(Class)
		.Build();
}
