using Bunit;
using Microsoft.AspNetCore.Components;
using Moka.Red.Primitives.List;
using Moka.Red.Tests.Shared;

namespace Moka.Red.Primitives.Tests.Components;

// In a narrow row the end content kept its width and cut the text down to its first letter. EndFit lets the text come
// first: the end content wraps or is cut before the text is. bUnit lays nothing out, so the layout is read from the
// stylesheet.
public sealed class MokaListEndFitTests : BunitContext
{
	private const string Css = "MokaList.razor.css";

	public MokaListEndFitTests() => JSInterop.Mode = JSRuntimeMode.Loose;

	[Theory]
	[InlineData(MokaListEndFit.Keep, null)]
	[InlineData(MokaListEndFit.Wrap, "moka-list--end-wrap")]
	[InlineData(MokaListEndFit.Share, "moka-list--end-share")]
	public void EndFit_AddsItsClass_AndKeepAddsNone(MokaListEndFit fit, string? expected)
	{
		IRenderedComponent<MokaList> cut = Render<MokaList>(p => p
			.Add(x => x.EndFit, fit)
			.AddChildContent<MokaListItem>(item => item
				.Add(x => x.Text, "home-assistant")
				.Add(x => x.EndContent, (RenderFragment)(b => b.AddContent(0, "Running")))));

		string[] classes = [.. cut.Find(".moka-list").ClassList.Where(static c => c.StartsWith("moka-list--end-", StringComparison.Ordinal))];
		Assert.Equal(expected is null ? [] : [expected], classes);
	}

	[Fact]
	public void ByDefault_TheEndKeepsItsWidth_AndTheTextIsCut()
	{
		Assert.Equal("0", ScopedCss.Declarations(Css, ".moka-list ::deep .moka-list-item__end")["flex-shrink"]);
		Assert.Equal("1", ScopedCss.Declarations(Css, ".moka-list ::deep .moka-list-item__content")["flex"]);
	}

	[Fact]
	public void Wrap_ShrinksTheEndAHundredTimesFaster_AndShareShrinksBothAlike()
	{
		Assert.Equal("auto", ScopedCss.Declarations(Css, ".moka-list--end-wrap ::deep .moka-list-item__content")["flex-basis"]);
		Assert.Equal("auto", ScopedCss.Declarations(Css, ".moka-list--end-share ::deep .moka-list-item__content")["flex-basis"]);
		Assert.Equal("100", ScopedCss.Declarations(Css, ".moka-list--end-wrap ::deep .moka-list-item__end")["flex-shrink"]);
		Assert.Equal("1", ScopedCss.Declarations(Css, ".moka-list--end-share ::deep .moka-list-item__end")["flex-shrink"]);
	}

	[Fact]
	public void Wrap_WrapsTheEndDownToItsLongestWord()
	{
		IReadOnlyDictionary<string, string> end = ScopedCss.Declarations(Css, ".moka-list--end-wrap ::deep .moka-list-item__end");

		Assert.Equal("min-content", end["min-width"]);
		Assert.Equal("wrap", end["flex-wrap"]);
	}

	[Fact]
	public void Share_CutsEachPartOfTheEnd_WithAnEllipsis()
	{
		Assert.Equal("0", ScopedCss.Declarations(Css, ".moka-list--end-share ::deep .moka-list-item__end")["min-width"]);
		IReadOnlyDictionary<string, string> part = ScopedCss.Declarations(Css, ".moka-list--end-share ::deep .moka-list-item__end > *");
		Assert.Equal("ellipsis", part["text-overflow"]);
		Assert.Equal("nowrap", part["white-space"]);
	}
}
