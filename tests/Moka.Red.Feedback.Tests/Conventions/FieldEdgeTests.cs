using System.Text.RegularExpressions;

namespace Moka.Red.Feedback.Tests.Conventions;

/// <summary>
///     On the new design a field fills with surface-2, which a card fills with too, so its border is all that shows where
///     the field is (WCAG 1.4.11, 3:1). Every field box rests on <c>--moka-color-outline-strong</c> and hovers on
///     <c>--moka-color-outline-hover</c>; focus and error keep their colors. A Gate rest rule is as specific as the states
///     the original design colors, so each of those is said again in the Gate block, or the rest color would win over it.
/// </summary>
public sealed partial class FieldEdgeTests
{
	private const string Strong = "var(--moka-color-outline-strong)";
	private const string Hover = "var(--moka-color-outline-hover)";

	// The stylesheet, then the selector of the element that draws the field's box, as the Gate rest rule names it
	// after ".moka-gate ".
	private static readonly (string Sheet, string Box)[] Boxes =
	[
		(@"Moka.Red.Forms\AutoComplete\MokaAutoComplete.razor.css", ".moka-autocomplete-input"),
		(@"Moka.Red.Forms\Cascader\MokaCascader.razor.css", ".moka-cascader-trigger"),
		(@"Moka.Red.Forms\CodeEditor\MokaCodeEditor.razor.css", ".moka-code-editor__frame"),
		(@"Moka.Red.Forms\ColorInput\MokaColorInput.razor.css", ".moka-color-input"),
		(@"Moka.Red.Forms\ColorInput\MokaColorInput.razor.css", ".moka-color-input__box"),
		(@"Moka.Red.Forms\ColorInput\MokaColorInput.razor.css", ".moka-color-input__chip"),
		(@"Moka.Red.Forms\ColorPicker\MokaColorPicker.razor.css", ".moka-colorpicker-input"),
		(@"Moka.Red.Forms\ColorPicker\MokaColorPicker.razor.css", ".moka-colorpicker-hex-input"),
		(@"Moka.Red.Forms\ColorPicker\MokaColorPicker.razor.css", ".moka-colorpicker-rgb-input"),
		(@"Moka.Red.Forms\ColorPicker\MokaColorPicker.razor.css", ".moka-colorpicker-field"),
		(@"Moka.Red.Forms\ColorWheel\MokaColorWheel.razor.css", ".moka-color-wheel-hex-input"),
		(@"Moka.Red.Forms\CountrySelect\MokaCountrySelect.razor.css", ".moka-country-grid__search"),
		(@"Moka.Red.Forms\CreditCard\MokaCreditCardInput.razor.css", ".moka-creditcard-input"),
		(@"Moka.Red.Forms\CurrencyInput\MokaCurrencyInput.razor.css", ".moka-currency-input"),
		(@"Moka.Red.Forms\DatePicker\MokaDatePicker.razor.css", ".moka-datepicker-input"),
		(@"Moka.Red.Forms\DateRangePicker\MokaDateRangePicker.razor.css", ".moka-daterange__input"),
		(@"Moka.Red.Forms\EmojiPicker\MokaEmojiPicker.razor.css", ".moka-emoji-picker__button"),
		(@"Moka.Red.Forms\FileUpload\MokaFileUpload.razor.css", ".moka-fileupload-field"),
		(@"Moka.Red.Forms\FormBuilder\MokaFormBuilder.razor.css", ".moka-form-builder__property-input"),
		(@"Moka.Red.Forms\FormBuilder\MokaFormBuilder.razor.css", ".moka-form-builder__property-textarea"),
		(@"Moka.Red.Forms\IpAddressInput\MokaIpAddressInput.razor.css", ".moka-ip-octet"),
		(@"Moka.Red.Forms\MacAddressInput\MokaMacAddressInput.razor.css", ".moka-mac-octet"),
		(@"Moka.Red.Forms\NativeSelect\MokaNativeSelect.razor.css", ".moka-native-select-input"),
		(@"Moka.Red.Forms\NumericField\MokaNumericField.razor.css", ".moka-numericfield-input"),
		(@"Moka.Red.Forms\OtpInput\MokaOtpInput.razor.css", ".moka-otp-digit"),
		(@"Moka.Red.Forms\PasswordField\MokaPasswordField.razor.css", ".moka-passwordfield-input"),
		(@"Moka.Red.Forms\PhoneInput\MokaPhoneInput.razor.css", ".moka-phone-input"),
		(@"Moka.Red.Forms\PhoneInput\MokaPhoneInput.razor.css", ".moka-phone-wrapper--picker"),
		(@"Moka.Red.Forms\PinInput\MokaPinInput.razor.css", ".moka-pin-digit"),
		(@"Moka.Red.Forms\SearchInput\MokaSearchInput.razor.css", ".moka-search-input"),
		(@"Moka.Red.Forms\SelectField\MokaSelect.razor.css", ".moka-select-trigger"),
		(@"Moka.Red.Forms\TagInput\MokaTagInput.razor.css", ".moka-taginput-container"),
		(@"Moka.Red.Forms\TextArea\MokaTextArea.razor.css", ".moka-textarea-input"),
		(@"Moka.Red.Forms\TextField\MokaTextField.razor.css", ".moka-textfield-input"),
		(@"Moka.Red.Forms\TimePicker\MokaTimePicker.razor.css", ".moka-timepicker-input"),
		(@"Moka.Red.Forms\TreeSelect\MokaTreeSelect.razor.css", ".moka-tree-select-trigger"),
		(@"Moka.Red.Forms\TreeSelect\MokaTreeSelect.razor.css", ".moka-tree-select-search-input"),
		(@"Moka.Red.Data\Table\MokaTable.razor.css", ".moka-table-search-input"),
		(@"Moka.Red.Data\Table\MokaTable.razor.css", ".moka-table-filter-input"),
		(@"Moka.Red.Data\Table\MokaTable.razor.css", ".moka-table-filter-select"),
		(@"Moka.Red.Data\Table\MokaTable.razor.css", ".moka-table-pager-select"),
		(@"Moka.Red.Data\Table\MokaTable.razor.css", ".moka-table-pager-jump-input"),
		(@"Moka.Red.Data\Table\MokaTable.razor.css", ".moka-table-view-name"),
		(@"Moka.Red.Data\Table\Parts\MokaTableFilterBuilder.razor.css", ".moka-table-builder .moka-table-builder-control"),
		(@"Moka.Red.Data\Table\Parts\MokaTableFilterPopup.razor.css", ".moka-table-filter-popup .moka-table-filter-control"),
		(@"Moka.Red.Data\Pagination\MokaPagination.razor.css", ".moka-pagination-size-select"),
		(@"Moka.Red.Data\FileBrowser\MokaFileBrowser.razor.css", ".moka-file-browser__path-input"),
		(@"Moka.Red.Feedback\Dialog\MokaDialogHost.razor.css", ".moka-dialog-prompt-input"),
		(@"Moka.Red.Navigation\CommandBar\MokaCommandBar.razor.css", ".moka-command-bar__search"),
		(@"Moka.Red.Primitives\Chat\MokaChat.razor.css", ".moka-chat__input-field"),
		(@"Moka.Red.Primitives\ColorSwatch\MokaColorSwatch.razor.css", ".moka-color-swatch-hex"),
		(@"Moka.Red.Primitives\Emoji\MokaEmojiPanel.razor.css", ".moka-emoji-panel__search"),
		(@"Moka.Red.Primitives\LogViewer\MokaLogViewer.razor.css", ".moka-log-viewer__search"),
		(@"Moka.Red.Primitives\LogViewer\MokaLogViewer.razor.css", ".moka-log-viewer__minimum"),
		(@"Moka.Red.Primitives\TransferList\MokaTransferList.razor.css", ".moka-transfer-list-search-input")
	];

	// Pictures of a field, such as the form builder's preview, that rest like one but take no pointer.
	private static readonly (string Sheet, string Box)[] Pictures =
	[
		(@"Moka.Red.Forms\FormBuilder\MokaFormBuilder.razor.css", ".moka-form-builder__preview-input")
	];

	// Text inputs with a border of their own that are no field at rest: the inline editor's field exists only while it is
	// being edited, and draws the focus ring all that time.
	private static readonly string[] NeverAtRest = ["moka-inline-edit__input"];

	private static readonly string[] NotText = ["checkbox", "radio", "range", "color", "file", "hidden", "button", "submit"];

	[Fact]
	public void EveryFieldBox_RestsOnTheStrongOutline()
	{
		List<string> found = [];
		foreach ((string sheet, string box) in Boxes.Concat(Pictures))
		{
			IReadOnlyList<CssRule> rules = CssRules.Read(Path(sheet));
			string? rest = LastBorderColor(rules, rule => rule.InGateBlock, $".moka-gate {box}")
			               ?? LastBorderColor(rules, rule => !rule.InGateBlock, box);
			if (rest is null || !rest.Contains(Strong, StringComparison.Ordinal))
			{
				found.Add($"{sheet}: {box} rests on {rest ?? "nothing"}");
			}
		}

		Assert.True(found.Count == 0, string.Join(Environment.NewLine, found));
	}

	[Fact]
	public void EveryFieldBox_HoversOnTheHoverOutline()
	{
		List<string> found = [];
		foreach ((string sheet, string box) in Boxes)
		{
			if (!HoverRules(CssRules.Read(Path(sheet)), SubjectClass(box)).Any())
			{
				found.Add($"{sheet}: {box}");
			}
		}

		Assert.True(found.Count == 0, string.Join(Environment.NewLine, found));
	}

	// A Gate rest rule is exactly as specific as the original design's states that put one class or pseudo-class on the
	// field, and comes later, so it would take their colors away on the new design.
	[Fact]
	public void EveryStateTheOriginalDesignColors_IsSaidAgainInTheGateBlock()
	{
		List<string> found = [];
		foreach ((string sheet, string box) in Boxes)
		{
			IReadOnlyList<CssRule> rules = CssRules.Read(Path(sheet));
			string boxClass = SubjectClass(box);
			List<string> gateSelectors =
			[
				.. rules.Where(r => r.InGateBlock && r.BorderColor is not null).SelectMany(r => r.Selectors)
					.Select(s => WithoutBaseBesideModifier(s, boxClass))
			];
			foreach (CssRule rule in rules.Where(r => !r.InGateBlock && r.BorderColor is { } color && !IsRestColor(color)))
			{
				foreach (string selector in rule.Selectors.Select(s => s.StartsWith("::deep ", StringComparison.Ordinal) ? s[7..] : s))
				{
					if (selector == box || !NamesSubject(selector, boxClass))
					{
						continue;
					}

					// The same state, or the same state left out where it doesn't apply (:not(:disabled)), but never a
					// narrower one such as the state under the pointer.
					string restated = $".moka-gate {WithoutBaseBesideModifier(selector, boxClass)}";
					if (!gateSelectors.Any(g => g.StartsWith(restated, StringComparison.Ordinal) &&
					                            OnlyExclusions().IsMatch(g[restated.Length..])))
					{
						found.Add($"{sheet}:{rule.Line}: {selector}");
					}
				}
			}
		}

		Assert.True(found.Count == 0, string.Join(Environment.NewLine, found));
	}

	[Fact]
	public void AFieldInError_KeepsTheErrorColorUnderThePointer()
	{
		List<string> found = [];
		foreach ((string sheet, string box) in Boxes)
		{
			IReadOnlyList<CssRule> rules = CssRules.Read(Path(sheet));
			string boxClass = SubjectClass(box);
			(string Selector, CssRule Rule)[] hover = [.. HoverRules(rules, boxClass)];
			(string Selector, CssRule Rule)[] error =
			[
				.. rules.Where(r => r.InGateBlock && r.BorderColor?.Contains("--moka-color-error", StringComparison.Ordinal) == true)
					.SelectMany(r => r.Selectors.Select(s => (s, r)))
					.Where(e => NamesSubject(e.s, boxClass) && IsErrorAtRest(e.s))
			];
			if (hover.Length == 0 || error.Length == 0)
			{
				continue;
			}

			((int, int, int) Weight, int Index) strongestHover = hover.Select(h => (Weight(h.Selector), h.Rule.Index)).Max();
			((int, int, int) Weight, int Index) strongestError = error.Select(e => (Weight(e.Selector), e.Rule.Index)).Max();
			if (strongestError.CompareTo(strongestHover) < 0)
			{
				found.Add($"{sheet}: {box} hovered while in error draws the hover outline");
			}
		}

		Assert.True(found.Count == 0, string.Join(Environment.NewLine, found));
	}

	// A text input with a border of its own is the field's box, so a new one has to be on the list.
	[Fact]
	public void EveryBorderedTextInput_IsAListedFieldBox()
	{
		HashSet<string> listed = [.. Boxes.Select(b => SubjectClass(b.Box)), .. NeverAtRest];
		List<CssRule> everyRule = [.. CssRules.ComponentStylesheets().SelectMany(CssRules.Read)];
		List<string> found = [];
		foreach ((string inputClass, string where) in TextInputClasses())
		{
			if (listed.Contains(inputClass))
			{
				continue;
			}

			string? border = everyRule
				.Where(r => r.Selectors.Any(s => s == $".{inputClass}" || s == $".moka-gate .{inputClass}"))
				.Select(r => r.BorderColor)
				.LastOrDefault(color => color is not null);
			if (border is not null && DrawsALine(border))
			{
				found.Add($"{where}: .{inputClass} has the border {border}");
			}
		}

		Assert.True(found.Count == 0, string.Join(Environment.NewLine, found));
	}

	[Fact]
	public void NoGateRule_RestsAFieldOnThePlainOutline()
	{
		HashSet<string> fields =
			[.. Boxes.Concat(Pictures).Select(b => SubjectClass(b.Box)), .. TextInputClasses().Select(t => t.Class)];
		List<string> found = [];
		foreach (string sheet in CssRules.ComponentStylesheets())
		{
			foreach (CssRule rule in CssRules.Read(sheet).Where(r => r.InGateBlock && r.BorderColor is { } color && PlainOutline().IsMatch(color)))
			{
				found.AddRange(rule.Selectors
					.Where(s => CssRules.Classes(CssRules.Subject(s)).Any(c => fields.Contains(c) || FieldLikeName().IsMatch(c)))
					.Select(s => $"{sheet}:{rule.Line}: {s}"));
			}
		}

		Assert.True(found.Count == 0, string.Join(Environment.NewLine, found));
	}

	[Fact]
	public void TheListNamesRealRules()
	{
		List<string> missing = [];
		foreach ((string sheet, string box) in Boxes.Concat(Pictures))
		{
			if (!CssRules.Read(Path(sheet)).Any(r => r.Selectors.Any(s => s == box || s == $".moka-gate {box}")))
			{
				missing.Add($"{sheet}: {box}");
			}
		}

		Assert.True(missing.Count == 0, string.Join(Environment.NewLine, missing));
	}

	private static IEnumerable<(string Selector, CssRule Rule)> HoverRules(IReadOnlyList<CssRule> rules, string boxClass) =>
		rules.Where(r => r.InGateBlock && r.BorderColor?.Contains(Hover, StringComparison.Ordinal) == true)
			.SelectMany(r => r.Selectors.Select(s => (s, r)))
			.Where(h => h.s.Contains(":hover", StringComparison.Ordinal) && NamesSubject(h.s, boxClass));

	private static string? LastBorderColor(IReadOnlyList<CssRule> rules, Func<CssRule, bool> where, string selector) =>
		rules.Where(where).Where(r => r.Selectors.Contains(selector, StringComparer.Ordinal)).Select(r => r.BorderColor)
			.LastOrDefault(color => color is not null);

	// The resting colors the Gate rules replace, so the original design's rules that use them need no Gate twin.
	private static bool IsRestColor(string color) =>
		color.Contains("var(--moka-color-outline)", StringComparison.Ordinal) ||
		color.Contains("var(--moka-color-outline-variant)", StringComparison.Ordinal);

	private static bool DrawsALine(string border) =>
		!Regex.IsMatch(border, @"^(none|0|0px|transparent)$") && !border.Contains("transparent", StringComparison.Ordinal);

	// An error state the field is in whatever the pointer does: not one that needs focus or an open list.
	private static bool IsErrorAtRest(string selector)
	{
		string outside = CssRules.WithoutArguments(selector);
		return Regex.IsMatch(selector, "error|invalid") &&
		       !Regex.IsMatch(outside, @":focus|--open|aria-expanded|--list-|data-moka-caret");
	}

	// A Gate rule may name the box's class beside its modifier (.x.x--error) to outrank the rest rule; it is the same
	// state the original design names with the modifier alone.
	private static string WithoutBaseBesideModifier(string selector, string boxClass)
	{
		string box = Regex.Escape(boxClass);
		return Regex.Replace(selector, $@"\.{box}(?=\.{box}--)|(?<=\.{box}--[\w-]+)\.{box}(?![\w-])", "");
	}

	// The box's own class or one of its modifiers, which the element carries beside it.
	private static bool NamesSubject(string selector, string boxClass) =>
		CssRules.Classes(CssRules.Subject(selector))
			.Any(c => c == boxClass || c.StartsWith($"{boxClass}--", StringComparison.Ordinal));

	private static string SubjectClass(string box) => CssRules.Classes(CssRules.Subject(box))[0];

	private static (int, int, int) Weight(string selector) => CssRules.Specificity(selector);

	private static string Path(string sheet) => sheet.Replace('\\', System.IO.Path.DirectorySeparatorChar);

	// The first moka- class of every text input, textarea and select the library renders, read from the markup or from
	// the CssBuilder that builds it.
	private static IEnumerable<(string Class, string Where)> TextInputClasses()
	{
		foreach (string file in Directory.EnumerateFiles(CssRules.Src, "*.razor", SearchOption.AllDirectories))
		{
			string relative = System.IO.Path.GetRelativePath(CssRules.Src, file);
			if (CssRules.IsBuildOutput(relative) || relative.StartsWith("Moka.Red.Diagnostics", StringComparison.Ordinal) ||
			    relative.StartsWith("Moka.Red.ThemeGen", StringComparison.Ordinal))
			{
				continue;
			}

			string text = File.ReadAllText(file);
			foreach (Match element in TextElement().Matches(text))
			{
				string attributes = element.Groups[2].Value;
				Match type = TypeAttribute().Match(attributes);
				if (type.Success && NotText.Contains(type.Groups[1].Value, StringComparer.Ordinal))
				{
					continue;
				}

				Match cls = ClassAttribute().Match(attributes);
				if (!cls.Success)
				{
					continue;
				}

				string value = cls.Groups[1].Value.Trim();
				string? first = value.StartsWith('@') ? BuiltClass(file, value[1..]) : value.Split(' ').FirstOrDefault(c => c.StartsWith("moka-", StringComparison.Ordinal));
				if (first is not null)
				{
					yield return (first, $"{relative}:{text[..element.Index].Count(c => c == '\n') + 1}");
				}
			}
		}
	}

	private static string? BuiltClass(string razorFile, string expression)
	{
		string name = Identifier().Match(expression).Value;
		string folder = System.IO.Path.GetDirectoryName(razorFile)!;
		foreach (string code in Directory.EnumerateFiles(folder, "*.cs").Append(razorFile))
		{
			Match built = Regex.Match(File.ReadAllText(code), $@"\b{Regex.Escape(name)}\s*=>?\s*new CssBuilder\(""([^""]+)""");
			if (built.Success)
			{
				return built.Groups[1].Value;
			}
		}

		return null;
	}

	[GeneratedRegex(@"<(input|textarea|select)\b((?:[^>""']|""[^""]*""|'[^']*')*)>", RegexOptions.Singleline)]
	private static partial Regex TextElement();

	[GeneratedRegex(@"\btype=""([^""]*)""")]
	private static partial Regex TypeAttribute();

	[GeneratedRegex(@"\bclass=""([^""]*)""")]
	private static partial Regex ClassAttribute();

	[GeneratedRegex(@"^[A-Za-z_]\w*")]
	private static partial Regex Identifier();

	[GeneratedRegex(@"^(:not\([^()]*(\([^()]*\))?[^()]*\))*$")]
	private static partial Regex OnlyExclusions();

	[GeneratedRegex(@"var\(--moka-color-outline\)")]
	private static partial Regex PlainOutline();

	[GeneratedRegex(@"(input|textarea|select|search|trigger|query|octet|digit|hex|field|control)$")]
	private static partial Regex FieldLikeName();
}
