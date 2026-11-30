using AngleSharp.Dom;
using Bunit;
using Moka.Red.Data.Pagination;
using Moka.Red.Data.Table;
using static Moka.Red.Data.Tests.Components.TableKit;

namespace Moka.Red.Data.Tests.Components;

// The numbered pager kept every button on one row whatever its width, about 424 px on the new design, so in a narrow
// card or on a phone Next and Last sat past the edge. A full-width pager drops controls in steps by its own width; bUnit
// lays nothing out, so these check the markup the steps read and the steps themselves. Fitting needs a size container,
// which takes no width from its content, so only a pager that fills its box fits: every pager filling its box took a
// whole toolbar row.
public class MokaPaginationFitTests : BunitContext
{
	public MokaPaginationFitTests() => JSInterop.Mode = JSRuntimeMode.Loose;

	private IRenderedComponent<MokaPagination> RenderPager(int currentPage, bool fullWidth = true, bool compact = false) =>
		Render<MokaPagination>(p => p
			.Add(x => x.TotalItems, 250)
			.Add(x => x.PageSize, 10)
			.Add(x => x.CurrentPage, currentPage)
			.Add(x => x.FullWidth, fullWidth)
			.Add(x => x.Compact, compact));

	private static IElement Page(IRenderedComponent<MokaPagination> cut, string number) =>
		cut.FindAll(".moka-pagination-page").First(b => b.TextContent.Trim() == number && !b.ClassList.Contains("moka-pagination--hidden"));

	private static string Css() => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Css", "MokaPagination.razor.css"));

	private static string Rule(string selector)
	{
		string css = Css().ReplaceLineEndings("\n");
		int start = css.IndexOf("\n" + selector + " {", StringComparison.Ordinal);
		Assert.True(start >= 0, $"No rule for {selector}.");
		return css[start..css.IndexOf('}', start)];
	}

	[Fact]
	public void AFullWidthPager_IsAContainerThatFillsItsBox()
	{
		IElement pager = RenderPager(1).Find(".moka-pagination");

		Assert.Contains("moka-fill-width", pager.ClassList);
		Assert.Contains("moka-pagination--full-width", pager.ClassList);
		Assert.Contains("container: moka-pagination / inline-size;", Rule(".moka-pagination--full-width"), StringComparison.Ordinal);
	}

	[Fact]
	public void ByDefault_ThePagerIsAsWideAsItsControls()
	{
		IElement pager = Render<MokaPagination>(p => p.Add(x => x.TotalItems, 250)).Find(".moka-pagination");

		Assert.DoesNotContain("moka-fill-width", pager.ClassList);
		Assert.DoesNotContain("moka-pagination--full-width", pager.ClassList);
		Assert.DoesNotContain("container", Rule(".moka-pagination"), StringComparison.Ordinal);
	}

	[Fact]
	public void ACompactPagerInARow_KeepsItsOwnWidth()
	{
		IElement pager = RenderPager(1, fullWidth: false, compact: true).Find(".moka-pagination");

		Assert.DoesNotContain("moka-fill-width", pager.ClassList);
		Assert.DoesNotContain("moka-pagination--full-width", pager.ClassList);
	}

	[Fact]
	public void ATablesNumberedPager_FitsTheTable_AndItsCompactPagerKeepsItsWidth()
	{
		IRenderedComponent<MokaTable<Person>> cut = Render<MokaTable<Person>>(p => p
			.Add(t => t.Items, People)
			.Add(t => t.PageSize, 2)
			.Add(t => t.ChildContent, DefaultColumnsWithPager(new Pager { Position = MokaTablePaginationPosition.Both })));

		cut.WaitForAssertion(() => Assert.Equal(2, cut.FindAll(".moka-pagination").Count));
		IElement[] pagers = [.. cut.FindAll(".moka-pagination")];
		IElement compact = Assert.Single(pagers, x => x.ClassList.Contains("moka-pagination--compact"));
		IElement numbered = Assert.Single(pagers, x => !x.ClassList.Contains("moka-pagination--compact"));
		Assert.Contains("moka-pagination--full-width", numbered.ClassList);
		Assert.DoesNotContain("moka-pagination--full-width", compact.ClassList);
	}

	[Fact]
	public void EachPage_SaysHowFarItIsFromTheCurrentOne()
	{
		IRenderedComponent<MokaPagination> cut = RenderPager(10);

		Assert.DoesNotContain(Page(cut, "10").ClassList, c => c.StartsWith("moka-pagination-page--near", StringComparison.Ordinal));
		Assert.Contains("moka-pagination-page--near", Page(cut, "9").ClassList);
		Assert.Contains("moka-pagination-page--near", Page(cut, "11").ClassList);
		Assert.Contains("moka-pagination-page--far", Page(cut, "8").ClassList);
		Assert.Contains("moka-pagination-page--far", Page(cut, "12").ClassList);
		Assert.Contains("moka-pagination-page--end", Page(cut, "1").ClassList);
		Assert.Contains("moka-pagination-page--end", Page(cut, "25").ClassList);
	}

	[Fact]
	public void TheFirstAndLastPages_AreEnds_NotFarPages_InsideTheWindow()
	{
		IRenderedComponent<MokaPagination> cut = RenderPager(3);

		Assert.Contains("moka-pagination-page--end", Page(cut, "1").ClassList);
		Assert.Contains("moka-pagination-page--far", Page(cut, "5").ClassList);
	}

	[Fact]
	public void FirstAndLast_CarryTheClassTheFirstStepHides()
	{
		IRenderedComponent<MokaPagination> cut = RenderPager(10);

		Assert.Equal(2, cut.FindAll(".moka-pagination-jump").Count);
		Assert.Equal(["First page", "Last page"],
			cut.FindAll(".moka-pagination-jump button").Select(b => b.GetAttribute("aria-label")));
	}

	[Theory]
	[InlineData("27rem", ".moka-pagination-jump")]
	[InlineData("22.5rem", ".moka-pagination-page--far")]
	[InlineData("22.5rem", ".moka-pagination--hidden")]
	[InlineData("18.5rem", ".moka-pagination-page--end")]
	[InlineData("18.5rem", ".moka-pagination-ellipsis")]
	[InlineData("10.5rem", ".moka-pagination-page--near")]
	public void ANarrowPager_HidesControlsInSteps(string width, string hidden)
	{
		string css = Css().ReplaceLineEndings("\n");
		int start = css.IndexOf($"@container moka-pagination (width < {width}) {{", StringComparison.Ordinal);
		Assert.True(start >= 0, $"No step below {width}.");
		int end = css.IndexOf("\n}\n", start, StringComparison.Ordinal);
		string block = css[start..end];

		Assert.Contains(hidden, block, StringComparison.Ordinal);
		Assert.Contains("display: none;", block, StringComparison.Ordinal);
	}

	[Fact]
	public void TheButtons_WrapRatherThanRunPastTheEdge_WhenEvenTheLastStepIsTooWide()
	{
		string css = Css().ReplaceLineEndings("\n");
		int start = css.IndexOf(".moka-pagination-nav {", StringComparison.Ordinal);
		string rule = css[start..css.IndexOf('}', start)];

		Assert.Contains("flex-wrap: wrap;", rule, StringComparison.Ordinal);
		Assert.Contains("min-width: 0;", rule, StringComparison.Ordinal);
	}
}
