using System.Diagnostics.CodeAnalysis;
using Moka.Red.Core.Utilities;

namespace Moka.Red.Core.Media;

/// <summary>Media queries an app commonly watches, written for <see cref="IMokaMediaQueryService" /> and <see cref="MokaMediaQuery" />.</summary>
public static class MokaMediaQueries
{
	/// <summary>The user asked the system for less motion.</summary>
	public const string ReducedMotion = "(prefers-reduced-motion: reduce)";

	/// <summary>The system is set to a dark color scheme.</summary>
	public const string DarkScheme = "(prefers-color-scheme: dark)";

	/// <summary>The main pointer is a finger rather than a mouse or a pen.</summary>
	public const string CoarsePointer = "(pointer: coarse)";

	/// <summary>The main pointer can hover, as a mouse can.</summary>
	public const string CanHover = "(hover: hover)";

	/// <summary>The window is at least <paramref name="width" /> wide, such as <c>MinWidth("1000px")</c>.</summary>
	/// <param name="width">A CSS length such as <c>1000px</c> or <c>62.5rem</c>. A bare number is read as pixels.</param>
	/// <returns>The media query.</returns>
	/// <exception cref="ArgumentException">The width isn't a length a media query takes.</exception>
	public static string MinWidth(string width) => $"(min-width: {Width(width)})";

	/// <summary>The window is at most <paramref name="width" /> wide, such as <c>MaxWidth("720px")</c>.</summary>
	/// <param name="width">A CSS length such as <c>720px</c> or <c>45rem</c>. A bare number is read as pixels.</param>
	/// <returns>The media query.</returns>
	/// <exception cref="ArgumentException">The width isn't a length a media query takes.</exception>
	public static string MaxWidth(string width) => $"(max-width: {Width(width)})";

	/// <summary>
	///     Reads a window width a media query can compare against: a length as <see cref="CssValues.IsLength" /> reads
	///     it, with a bare number taken as pixels. A percentage isn't one, since a media query has nothing to take it of.
	/// </summary>
	/// <param name="width">The width.</param>
	/// <param name="length">The width with its unit, when it is one.</param>
	/// <returns>True when <paramref name="width" /> is a window width.</returns>
	public static bool TryReadWidth(string? width, [NotNullWhen(true)] out string? length)
	{
		if (width is not null && CssValues.IsLength(width) && !width.TrimEnd().EndsWith('%'))
		{
			length = CssValues.WithPixels(width.Trim());
			return true;
		}

		length = null;
		return false;
	}

	private static string Width(string width) => TryReadWidth(width, out string? length)
		? length
		: throw new ArgumentException($"'{width}' isn't a length a media query can compare the window's width with.", nameof(width));
}
