using System.Text;

namespace Moka.Red.Core.Utilities;

/// <summary>
///     Reads a keyboard shortcut hint such as <c>"Ctrl+Shift+P"</c> as the keys it names, so a component can
///     draw one key cap per key instead of a run of text.
/// </summary>
public static class ShortcutKeys
{
	/// <summary>
	///     Names the keys in a shortcut hint. Keys are separated by <c>+</c> and surrounding spaces are dropped,
	///     so <c>"Ctrl + Shift + P"</c> and <c>"Ctrl+Shift+P"</c> read the same. An empty piece between two keys
	///     is the plus key itself: <c>"Ctrl++"</c> is Ctrl and plus, not Ctrl and two separators.
	/// </summary>
	/// <param name="shortcut">The hint to read. <c>null</c> and empty name no keys.</param>
	/// <returns>The keys in the order they are written, empty when the hint names none.</returns>
	public static IReadOnlyList<string> Split(string? shortcut)
	{
		if (string.IsNullOrEmpty(shortcut))
		{
			return [];
		}

		string[] pieces = shortcut.Split('+');
		List<string> keys = new(pieces.Length);
		for (int index = 0; index < pieces.Length; index++)
		{
			string key = pieces[index].Trim();
			if (key.Length > 0)
			{
				keys.Add(key);
			}
			else if (index > 0 && pieces[index - 1].Trim().Length > 0)
			{
				keys.Add("+");
			}
		}

		return keys;
	}

	private static readonly Dictionary<string, string> AriaKeys = new(StringComparer.OrdinalIgnoreCase)
	{
		["Space"] = "Space",
		["+"] = "Plus",
		["Esc"] = "Escape",
		["Del"] = "Delete",
		["Ins"] = "Insert",
		["Return"] = "Enter",
		["Up"] = "ArrowUp",
		["Down"] = "ArrowDown",
		["Left"] = "ArrowLeft",
		["Right"] = "ArrowRight",
		["PgUp"] = "PageUp",
		["PgDn"] = "PageDown"
	};

	/// <summary>
	///     Writes a shortcut hint as an <c>aria-keyshortcuts</c> value, so the attribute comes from the same string the app
	///     binds and can't drift from it. <c>"Mod+B"</c> is <c>"Control+B Meta+B"</c>, since Mod is Ctrl, or Cmd on an
	///     Apple platform, and the server can't tell which; <c>"Ctrl+Shift+P"</c> is <c>"Control+Shift+P"</c>. Modifiers
	///     take their WAI-ARIA names (Control, Meta, Alt, Shift) and come first, a letter is upper case, the space bar is
	///     <c>Space</c>, the plus key <c>Plus</c>, Esc <c>Escape</c> and the arrows <c>ArrowUp</c> and the rest; other keys
	///     are written as given. A punctuation mark stays the character the hint names: WAI-ARIA asks for the physical
	///     key (<c>"Shift+/"</c> for a question mark on a US keyboard), which depends on the layout.
	/// </summary>
	/// <param name="shortcut">The hint, such as <c>"Mod+B"</c>.</param>
	/// <returns>
	///     The value, or null when the hint names no key, ends in a modifier, or names a modifier the hotkey registry
	///     doesn't know, which it wouldn't bind either.
	/// </returns>
	public static string? ToAriaKeyShortcuts(string? shortcut)
	{
		IReadOnlyList<string> keys = Split(shortcut);
		if (keys.Count == 0 || ModifierOf(keys[^1]) is not null)
		{
			return null;
		}

		bool control = false, alt = false, shift = false, meta = false, mod = false;
		for (int index = 0; index < keys.Count - 1; index++)
		{
			switch (ModifierOf(keys[index]))
			{
				case "Mod": mod = true; break;
				case "Control": control = true; break;
				case "Alt": alt = true; break;
				case "Shift": shift = true; break;
				case "Meta": meta = true; break;
				default: return null;
			}
		}

		string key = AriaKeys.TryGetValue(keys[^1], out string? named) ? named
			: keys[^1].Length == 1 ? keys[^1].ToUpperInvariant()
			: keys[^1];

		return mod
			? $"{Combination(true, alt, shift, meta, key)} {Combination(control, alt, shift, true, key)}"
			: Combination(control, alt, shift, meta, key);
	}

	private static string? ModifierOf(string key) => key.ToUpperInvariant() switch
	{
		"MOD" => "Mod",
		"CTRL" or "CONTROL" => "Control",
		"ALT" or "OPTION" => "Alt",
		"SHIFT" => "Shift",
		"META" or "CMD" or "COMMAND" => "Meta",
		_ => null
	};

	private static string Combination(bool control, bool alt, bool shift, bool meta, string key)
	{
		StringBuilder text = new();
		if (control)
		{
			text.Append("Control+");
		}

		if (meta)
		{
			text.Append("Meta+");
		}

		if (alt)
		{
			text.Append("Alt+");
		}

		if (shift)
		{
			text.Append("Shift+");
		}

		return text.Append(key).ToString();
	}
}
