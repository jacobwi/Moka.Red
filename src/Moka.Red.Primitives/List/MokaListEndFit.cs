namespace Moka.Red.Primitives.List;

/// <summary>How a <see cref="MokaList" /> row shares a narrow width between its text and its end content.</summary>
public enum MokaListEndFit
{
	/// <summary>The end content keeps its width and the text is cut with an ellipsis. The default.</summary>
	Keep,

	/// <summary>
	///     The text comes first: the end content gives up its room before the text does, wrapping onto more lines down to
	///     its longest word, and only then is the text cut.
	/// </summary>
	Wrap,

	/// <summary>
	///     The text and the end content give way together, each in proportion to its width, both cut with an ellipsis, so
	///     neither is squeezed to nothing.
	/// </summary>
	Share
}
