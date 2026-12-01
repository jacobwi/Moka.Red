using Moka.Red.Tests.Shared;

namespace Moka.Red.Data.Tests.Components;

// The new design's base rules for these fields set a border color, at a weight above the original design's focus rule,
// so focus kept the resting border: the table's search and filter boxes never turned the accent color, and the pager's
// size select, whose outline is off, showed no focus at all.
public sealed class GateFocusRulesTests
{
	[Theory]
	[InlineData("MokaTable.razor.css", ".moka-gate .moka-table-search-input:focus")]
	[InlineData("MokaTable.razor.css", ".moka-gate .moka-table-filter-input:focus")]
	[InlineData("MokaTable.razor.css", ".moka-gate .moka-table-filter-select:focus")]
	[InlineData("MokaPagination.razor.css", ".moka-gate .moka-pagination-size-select:focus-visible")]
	public void AFocusedField_TakesTheAccentBorder(string css, string selector) =>
		Assert.Equal("var(--moka-color-primary)", ScopedCss.Declarations(css, selector).GetValueOrDefault("border-color"));

	[Fact]
	public void ThePagersSizeSelect_DrawsTheFocusRing()
	{
		IReadOnlyDictionary<string, string> focused = ScopedCss.Declarations("MokaPagination.razor.css", ".moka-gate .moka-pagination-size-select:focus-visible");

		Assert.Equal("var(--moka-focus-ring)", focused.GetValueOrDefault("box-shadow"));
		Assert.Equal("var(--moka-focus-width) solid transparent", focused.GetValueOrDefault("outline"));
	}
}
