namespace Moka.Red.Primitives.Sortable;

/// <summary>
///     Every word a <see cref="MokaSortable{TItem}" /> says to a screen reader while an item moves from the keyboard. The
///     announcements are templates the browser fills in as the item moves, so a move costs no call to .NET:
///     <c>{item}</c> is the item's <c>aria-label</c>, else its text, <c>{position}</c> the place in the list counted from 1,
///     and <c>{count}</c> how many items the list holds.
/// </summary>
public sealed record MokaSortableText
{
	/// <summary>The words this list uses unless it is given others.</summary>
	public static MokaSortableText Default { get; } = new();

	/// <summary>How to move an item from the keyboard, read when an item takes focus.</summary>
	public string Instructions { get; init; } =
		"Press Space to pick the item up, the arrow keys to move it, Space to drop it and Escape to put it back.";

	/// <summary>Said when an item is picked up.</summary>
	public string PickedUp { get; init; } = "Picked up {item}. Position {position} of {count}.";

	/// <summary>Said each time a picked-up item moves.</summary>
	public string Moving { get; init; } = "Position {position} of {count}.";

	/// <summary>Said when an item is dropped.</summary>
	public string Dropped { get; init; } = "Dropped {item} at position {position} of {count}.";

	/// <summary>Said when a move is cancelled and the item stays where it was.</summary>
	public string Cancelled { get; init; } = "{item} stays at position {position}.";
}
