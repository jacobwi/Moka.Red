namespace Moka.Red.Core.Enums;

/// <summary>
///     What a line of text under a name says, which decides whether <c>MokaTheme.WithDescriptions(false)</c> hides it. A
///     field's helper text, a list row's second line, a card's subtitle and the like take it.
/// </summary>
public enum MokaTextKind
{
	/// <summary>What is so: a state, a rule, a warning or an example. It always shows. The default.</summary>
	Fact,

	/// <summary>
	///     What the thing is for. It carries the <c>moka-about</c> class, so a theme with descriptions turned off hides
	///     it, as it hides <c>MokaPageHeader.Lead</c>.
	/// </summary>
	Help
}
