using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Moka.Red.Core.Enums;
using Moka.Red.Core.Icons;
using Moka.Red.Core.Theming;
using Moka.Red.Core.Utilities;

namespace Moka.Red.Primitives.List;

/// <summary>
///     A single item in a <see cref="MokaList" />, supporting icon, text, secondary text,
///     end content, links, click handlers, and active/disabled states.
/// </summary>
public partial class MokaListItem
{
	/// <summary>Custom child content replacing or augmenting Text/SecondaryText.</summary>
	[Parameter]
	public RenderFragment? ChildContent { get; set; }

	/// <summary>Primary text for the list item.</summary>
	[Parameter]
	public string? Text { get; set; }

	/// <summary>Secondary/description text below the primary text.</summary>
	[Parameter]
	public string? SecondaryText { get; set; }

	/// <summary>
	///     Whether <see cref="SecondaryText" /> says what the row is for (<see cref="MokaTextKind.Help" />), so a theme with
	///     descriptions turned off hides it, or what is so (<see cref="MokaTextKind.Fact" />, the default).
	/// </summary>
	[Parameter]
	public MokaTextKind SecondaryKind { get; set; }

	private string SecondaryClass => new CssBuilder("moka-list-item__secondary")
		.AddClass("moka-about", SecondaryKind == MokaTextKind.Help)
		.Build();

	// The dot between the description and the time goes with the description when descriptions are turned off.
	private string SeparatorClass => new CssBuilder("moka-list-item__separator")
		.AddClass("moka-about", SecondaryKind == MokaTextKind.Help)
		.Build();

	/// <summary>
	///     A moment that tells this row apart from another, such as when a file arrived. It ends the second line, after
	///     <see cref="SecondaryText" />, as words that keep themselves current, "3 minutes ago", with the date and time in
	///     a tooltip. Null, the default, shows no time.
	/// </summary>
	[Parameter]
	public DateTimeOffset? Timestamp { get; set; }

	/// <summary>
	///     How <see cref="Timestamp" /> reads, from how long ago it was, negative for a moment still to come. Asked again
	///     whenever the words would change. Null keeps the English words, such as "3 minutes ago".
	/// </summary>
	[Parameter]
	public Func<TimeSpan, string>? TimestampWords { get; set; }

	/// <summary>
	///     Whether <see cref="SecondaryText" /> wraps onto more lines, a word longer than the row breaking inside it,
	///     rather than staying on one line cut with an ellipsis. Null, the default, follows the list's
	///     <see cref="MokaList.WrapSecondaryText" />.
	/// </summary>
	[Parameter]
	public bool? WrapSecondaryText { get; set; }

	/// <summary>Leading icon.</summary>
	[Parameter]
	public MokaIconDefinition? Icon { get; set; }

	/// <summary>
	///     Anything drawn in the leading icon's place, such as an emoji, a small picture or a <c>MokaIdenticon</c>, in the
	///     same box and spacing as <see cref="Icon" />, which it wins over, so a list of mixed items stays aligned.
	///     Pictures and SVG fill the box; text is set at the box's size; a box bigger than the icon, such as an avatar,
	///     widens it. Hidden from screen readers like the icon, since <see cref="Text" /> names the item.
	/// </summary>
	[Parameter]
	public RenderFragment? IconContent { get; set; }

	/// <summary>
	///     The leading icon's color: a hex value, a color keyword or a color function such as <c>var()</c>. A value that
	///     is not a CSS color is ignored.
	/// </summary>
	[Parameter]
	public string? IconColor { get; set; }

	/// <summary>
	///     A color someone gave this item, such as a library or a folder they colored. <see cref="LabelMark" /> says how it
	///     shows: by default the icon, or whatever <see cref="IconContent" /> draws, takes the label's color, and an item
	///     with no icon gets a dot before its name. <see cref="IconColor" /> wins over the label on the icon. The shades
	///     follow the theme, light or dark, and <c>MokaTheme.WithLabelTone</c>.
	/// </summary>
	[Parameter]
	public MokaLabelColor? Label { get; set; }

	/// <summary>How <see cref="Label" /> shows. Default <see cref="MokaLabelMark.Icon" />.</summary>
	[Parameter]
	public MokaLabelMark LabelMark { get; set; } = MokaLabelMark.Icon;

	private bool HasIcon => IconContent is not null || Icon is not null;

	private bool LabelColorsIcon => Label is not null && LabelMark != MokaLabelMark.Dot && HasIcon;

	private bool ShowsLabelDot => Label is not null && (LabelMark == MokaLabelMark.Dot || !HasIcon);

	private string? IconColorValue => CssValues.IsColor(IconColor)
		? IconColor.Trim()
		: LabelColorsIcon ? MokaLabelColors.Solid(Label!.Value) : null;

	private string? IconStyle => new StyleBuilder()
		.AddStyle("color", IconColorValue)
		.Build();

	private string IconSlotStyle => new StyleBuilder()
		.AddStyle("--moka-icon-slot", MokaEnumHelpers.ToPixels(IconSize))
		.AddStyle("color", IconColorValue)
		.Build()!;

	// Tree rows take the tree's smaller icon.
	private MokaSize IconSize => ParentList?.ItemIconSize ?? MokaSize.Sm;

	private string? LabelDotStyle => new StyleBuilder()
		.AddStyle("background-color", Label is { } label ? MokaLabelColors.Solid(label) : null)
		.Build();

	/// <summary>Trailing icon (shown when <see cref="EndContent" /> is null).</summary>
	[Parameter]
	public MokaIconDefinition? EndIcon { get; set; }

	/// <summary>Custom content rendered on the right side (badges, switches, etc.).</summary>
	[Parameter]
	public RenderFragment? EndContent { get; set; }

	/// <summary>Navigation URL. When set, renders as an anchor element.</summary>
	[Parameter]
	public string? Href { get; set; }

	/// <summary>
	///     Where <see cref="Href" /> opens: <c>_blank</c> for a new tab, or a window's name. Such a link gets
	///     <c>rel="noopener noreferrer"</c>, an external-link mark after its content, before <see cref="EndContent" />, and
	///     <see cref="NewTabText" /> for screen readers. <c>_self</c>, <c>_parent</c> and <c>_top</c> render as given and
	///     change nothing else.
	/// </summary>
	[Parameter]
	public string? Target { get; set; }

	/// <summary>
	///     What screen readers hear after the row's text when its <see cref="Target" /> opens another tab, after a comma.
	///     Defaults to "opens in a new tab".
	/// </summary>
	[Parameter]
	public string NewTabText { get; set; } = "opens in a new tab";

	/// <summary>Click event callback.</summary>
	[Parameter]
	public EventCallback<MouseEventArgs> OnClick { get; set; }

	/// <summary>
	///     Right-click (context menu) callback. When attached, the browser's default context
	///     menu is suppressed. Pair with a context-menu service:
	///     <c>OnContextMenu="e =&gt; Menu.Show(e, ItemsForThisItem)"</c>.
	/// </summary>
	[Parameter]
	public EventCallback<MouseEventArgs> OnContextMenu { get; set; }

	/// <summary>Whether this item is in the active/selected state.</summary>
	[Parameter]
	public bool Active { get; set; }

	/// <summary>Shows a divider line after this item.</summary>
	[Parameter]
	public bool Divider { get; set; }

	/// <summary>Parent list reference for cascaded configuration.</summary>
	[CascadingParameter]
	public MokaList? ParentList { get; set; }

	/// <inheritdoc />
	protected override string RootClass => "moka-list-item";

	private string? LinkHref => UrlValues.SafeHref(Href);

	private bool IsLink => !string.IsNullOrEmpty(LinkHref);

	private string? LinkRel => UrlValues.RelFor(Target);

	private bool OpensNewTab => IsLink && UrlValues.OpensNewTab(Target);

	// A clickable row is a div, so it needs its own tab stop, and MokaList supplies Enter and
	// Space. Links are already focusable. A row with only a context menu still takes focus so
	// the keyboard menu key can open it. Outside a MokaList nothing would handle the keys, so
	// the row stays out of the tab order rather than taking focus and ignoring Enter.
	private bool IsInteractive => !IsLink && ParentList is not null
		&& (OnClick.HasDelegate || OnContextMenu.HasDelegate);

	private int? TabIndex => IsInteractive && !Disabled ? 0 : null;

	/// <inheritdoc />
	protected override string CssClass => new CssBuilder(RootClass)
		.AddClass("moka-list-item--interactive", IsInteractive)
		.AddClass("moka-list-item--active", Active)
		.AddClass("moka-list-item--disabled", Disabled)
		.AddClass("moka-list-item--divider", Divider)
		.AddClass("moka-list-item--label-icon", LabelColorsIcon)
		.AddClass("moka-list-item--label-tinted", LabelColorsIcon && LabelMark == MokaLabelMark.TintedIcon)
		.AddClass("moka-list-item--wrap-secondary", WrapSecondaryText == true)
		.AddClass("moka-list-item--one-line-secondary", WrapSecondaryText == false)
		.AddClass(Class)
		.Build();

	// A link row sits inside a listitem wrapper, which is then the outermost element and takes the
	// margin. The row itself keeps the padding and the radius.

	/// <inheritdoc />
	protected override string? CssStyle => new StyleBuilder()
		.AddStyle("margin", ResolvedMargin, !IsLink)
		.AddStyle("padding", ResolvedPadding)
		.AddStyle("border-radius", ResolvedRounding)
		.AddStyle(Style)
		.Build();

	private string? LinkWrapperStyle => new StyleBuilder()
		.AddStyle("margin", ResolvedMargin)
		.Build();

	/// <inheritdoc />
	protected override async Task OnAfterRenderAsync(bool firstRender)
	{
		if (IsInteractive && ParentList is not null)
		{
			await ParentList.EnableKeyboardActivationAsync();
		}
	}

	private async Task HandleClick(MouseEventArgs args)
	{
		if (!Disabled && OnClick.HasDelegate)
		{
			await OnClick.InvokeAsync(args);
		}
	}

	private async Task HandleContextMenu(MouseEventArgs args)
	{
		if (!Disabled && OnContextMenu.HasDelegate)
		{
			await OnContextMenu.InvokeAsync(args);
		}
	}
}
