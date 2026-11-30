using AngleSharp.Dom;
using Bunit;
using Moka.Red.Tests.Shared;
using static Moka.Red.ContextMenu.Tests.MenuDom;

namespace Moka.Red.ContextMenu.Tests.Components;

// A disabled item couldn't say why it was disabled. Hint is a second line under the text that stays readable.
public class MokaContextMenuHintTests : BunitContext
{
	private const string Css = "MokaContextMenu.razor.css";

	public MokaContextMenuHintTests() => JSInterop.Mode = JSRuntimeMode.Loose;

	private IElement Menu(params MokaContextMenuItem[] items) =>
		Render<MokaContextMenu>(p => p
			.Add(x => x.Items, items)
			.Add(x => x.Visible, true)).Find("[role=menu]");

	[Fact]
	public void AHint_IsASecondLine_ThatDescribesTheItem()
	{
		IElement row = Row(Menu(new MokaContextMenuItem { Text = "Wipe", Hint = "A burn-in test is running on it.", Disabled = true }), "Wipe");

		IElement hint = row.QuerySelector(".moka-ctx-hint")!;
		Assert.Equal("A burn-in test is running on it.", hint.TextContent);
		Assert.Equal(hint.Id, row.GetAttribute("aria-describedby"));
		Assert.Equal("true", row.GetAttribute("aria-disabled"));
		Assert.Contains("moka-ctx-item--hinted", row.ClassList);
	}

	[Fact]
	public void WithoutAHint_TheRowIsAsItWas()
	{
		IElement row = Row(Menu(new MokaContextMenuItem { Text = "Copy" }), "Copy");

		Assert.Empty(row.QuerySelectorAll(".moka-ctx-hint, .moka-ctx-label"));
		Assert.False(row.HasAttribute("aria-describedby"));
		Assert.DoesNotContain("moka-ctx-item--hinted", row.ClassList);
	}

	[Fact]
	public void OnADisabledItem_TheHintStaysReadable_AndTheRestDims()
	{
		Assert.Equal("1", ScopedCss.Declarations(Css, ".moka-ctx-item--disabled.moka-ctx-item--hinted")["opacity"]);
		Assert.Equal("var(--moka-opacity-disabled)", ScopedCss.Declarations(Css, ".moka-ctx-item--disabled.moka-ctx-item--hinted .moka-ctx-label")["opacity"]);
		Assert.Equal("var(--moka-opacity-disabled)",
			ScopedCss.Declarations(Css, ".moka-gate .moka-ctx-menu .moka-ctx-item--disabled.moka-ctx-item--hinted ::deep .moka-ctx-icon")["opacity"]);
	}
}
