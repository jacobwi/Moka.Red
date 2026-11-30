using AngleSharp.Dom;
using Bunit;
using Moka.Red.Primitives.List;
using Moka.Red.Tests.Shared;

namespace Moka.Red.Primitives.Tests.Components;

// A row's second line was always one line ending in an ellipsis. WrapSecondaryText lets it wrap, on the list for every
// row or on a row, which wins either way. bUnit lays nothing out, so the layout is read from the stylesheet.
public sealed class MokaListSecondaryWrapTests : BunitContext
{
	private const string Css = "MokaList.razor.css";
	private const string Description = "Copied 1,204 files to the backup server in 3 minutes, 2 skipped";

	public MokaListSecondaryWrapTests() => JSInterop.Mode = JSRuntimeMode.Loose;

	private IRenderedComponent<MokaList> Render(bool listWraps, bool? rowWraps) => Render<MokaList>(p => p
		.Add(x => x.WrapSecondaryText, listWraps)
		.AddChildContent<MokaListItem>(item => item
			.Add(x => x.Text, "Nightly backup")
			.Add(x => x.SecondaryText, Description)
			.Add(x => x.WrapSecondaryText, rowWraps)));

	[Fact]
	public void ByDefault_NothingWraps_AndTheMarkupIsAsItWas()
	{
		IRenderedComponent<MokaList> cut = Render<MokaList>(p => p
			.AddChildContent<MokaListItem>(item => item
				.Add(x => x.Text, "Nightly backup")
				.Add(x => x.SecondaryText, Description)));

		Assert.Equal("moka-list moka-list--dense moka-list--hoverable", cut.Find(".moka-list").ClassName);
		Assert.Equal("moka-list-item", cut.Find(".moka-list-item").ClassName);
	}

	[Theory]
	[InlineData(true, null, "moka-list moka-list--dense moka-list--hoverable moka-list--wrap-secondary", "moka-list-item")]
	[InlineData(false, true, "moka-list moka-list--dense moka-list--hoverable", "moka-list-item moka-list-item--wrap-secondary")]
	[InlineData(true, false, "moka-list moka-list--dense moka-list--hoverable moka-list--wrap-secondary",
		"moka-list-item moka-list-item--one-line-secondary")]
	public void TheListSetsEveryRow_AndARowsOwnSettingWins(bool listWraps, bool? rowWraps, string listClass, string rowClass)
	{
		IRenderedComponent<MokaList> cut = Render(listWraps, rowWraps);

		Assert.Equal(listClass, cut.Find(".moka-list").ClassName);
		IElement row = cut.Find(".moka-list-item");
		Assert.Equal(rowClass, row.ClassName);
		Assert.Equal(Description, row.QuerySelector(".moka-list-item__secondary")!.TextContent);
	}

	[Fact]
	public void AWrappingDescription_TakesTheLinesItNeeds_AndBreaksAWordLongerThanTheRow()
	{
		IReadOnlyDictionary<string, string> fromList = ScopedCss.Declarations(Css, ".moka-list--wrap-secondary ::deep .moka-list-item__secondary");
		IReadOnlyDictionary<string, string> fromRow =
			ScopedCss.Declarations(Css, ".moka-list ::deep .moka-list-item--wrap-secondary .moka-list-item__secondary");

		Assert.Equal(fromList, fromRow);
		Assert.Equal("normal", fromList["white-space"]);
		Assert.Equal("visible", fromList["overflow"]);
		Assert.Equal("break-word", fromList["overflow-wrap"]);
	}

	// A row that keeps one line puts back what the description always had, after the list's rule in the file.
	[Fact]
	public void ARowKeptToOneLine_PutsTheEllipsisBack()
	{
		IReadOnlyDictionary<string, string> oneLine =
			ScopedCss.Declarations(Css, ".moka-list ::deep .moka-list-item--one-line-secondary .moka-list-item__secondary");
		IReadOnlyDictionary<string, string> always = ScopedCss.Declarations(Css, ".moka-list ::deep .moka-list-item__secondary");

		Assert.Equal(always["white-space"], oneLine["white-space"]);
		Assert.Equal(always["overflow"], oneLine["overflow"]);
		Assert.Equal("ellipsis", always["text-overflow"]);
	}
}
