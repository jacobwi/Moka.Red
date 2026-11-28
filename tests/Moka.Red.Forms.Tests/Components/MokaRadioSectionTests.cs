using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Moka.Red.Forms.RadioGroup;

namespace Moka.Red.Forms.Tests.Components;

// Cards in groups under headings used to need one radio group per heading, which made a browsed picker several lists with
// a tab stop each and arrows that couldn't cross them. Long hints wrapped and made a row of cards uneven.
public sealed class MokaRadioSectionTests : BunitContext
{
	public MokaRadioSectionTests() => JSInterop.Mode = JSRuntimeMode.Loose;

	private IRenderedComponent<MokaRadioGroup<string>> RenderSections(bool browse, bool wrapHints = true) =>
		Render<MokaRadioGroup<string>>(p => p
			.Add(x => x.Label, "Theme")
			.Add(x => x.Cards, true)
			.Add(x => x.Browse, browse)
			.Add(x => x.WrapHints, wrapHints)
			.Add(x => x.Value, "paper")
			.Add(x => x.ChildContent, (RenderFragment)(builder =>
			{
				Section(builder, 0, "Light pages", ("paper", "Paper", "Source Serif 4, Inter"), ("ivory", "Ivory", "Inter"));
				Section(builder, 10, "Dark pages", ("ink", "Ink", "JetBrains Mono"));
			})));

	private static void Section(Microsoft.AspNetCore.Components.Rendering.RenderTreeBuilder builder, int sequence, string label,
		params (string Value, string Label, string Hint)[] cards)
	{
		builder.OpenComponent<MokaRadioSection>(sequence);
		builder.AddComponentParameter(sequence + 1, nameof(MokaRadioSection.Label), label);
		builder.AddComponentParameter(sequence + 2, nameof(MokaRadioSection.ChildContent), (RenderFragment)(inner =>
		{
			foreach ((string value, string name, string hint) in cards)
			{
				inner.OpenComponent<MokaRadioItem<string>>(0);
				inner.AddComponentParameter(1, nameof(MokaRadioItem<string>.Value), value);
				inner.AddComponentParameter(2, nameof(MokaRadioItem<string>.Label), name);
				inner.AddComponentParameter(3, nameof(MokaRadioItem<string>.Hint), hint);
				inner.SetKey(value);
				inner.CloseComponent();
			}
		}));
		builder.CloseComponent();
	}

	[Fact]
	public void InABrowsedGroup_EachSectionIsALabelledGroupOfOptions_InOneListbox()
	{
		SetRendererInfo(new RendererInfo("Server", true));

		IRenderedComponent<MokaRadioGroup<string>> cut = RenderSections(browse: true);

		IElement list = Assert.Single(cut.FindAll("[role=listbox]"));
		List<IElement> sections = list.QuerySelectorAll("[role=group]").ToList();
		Assert.Equal(2, sections.Count);
		Assert.Equal("Light pages", list.QuerySelector($"#{sections[0].GetAttribute("aria-labelledby")}")!.TextContent.Trim());
		Assert.Equal(2, sections[0].QuerySelectorAll("[role=option]").Length);
		Assert.Single(sections[1].QuerySelectorAll("[role=option]"));
		Assert.Equal("0", list.GetAttribute("tabindex"));
	}

	[Fact]
	public void InARadioGroup_TheHeadingIsDrawn_WithoutAGroupRole()
	{
		IRenderedComponent<MokaRadioGroup<string>> cut = RenderSections(browse: false);

		Assert.Equal(3, cut.FindAll("input[type=radio]").Count);
		Assert.Empty(cut.FindAll("[role=group]"));
		Assert.Equal(["Light pages", "Dark pages"], cut.FindAll(".moka-radio-section__label").Select(l => l.TextContent.Trim()));
		Assert.All(cut.FindAll(".moka-radio-section"), s => Assert.False(s.HasAttribute("aria-labelledby")));
	}

	[Fact]
	public void TheSections_SitInTheGroupsColumns_AndStartARowEach()
	{
		string css = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Css", "MokaRadioSection.razor.css"));

		Assert.Contains("grid-column: 1 / -1;", css, StringComparison.Ordinal);
		Assert.Contains("grid-template-columns: subgrid;", css, StringComparison.Ordinal);
	}

	[Fact]
	public void ACount_FollowsTheHeading_AndIsPartOfTheSectionsName()
	{
		SetRendererInfo(new RendererInfo("Server", true));

		IRenderedComponent<MokaRadioGroup<string>> cut = Render<MokaRadioGroup<string>>(p => p
			.Add(x => x.Cards, true)
			.Add(x => x.Browse, true)
			.Add(x => x.ChildContent, (RenderFragment)(builder =>
			{
				builder.OpenComponent<MokaRadioSection>(0);
				builder.AddComponentParameter(1, nameof(MokaRadioSection.Label), "Dark pages");
				builder.AddComponentParameter(2, nameof(MokaRadioSection.Count), 6);
				builder.CloseComponent();
			})));

		IElement section = cut.Find("[role=group]");
		IElement label = cut.Find($"#{section.GetAttribute("aria-labelledby")}");
		Assert.Equal("6", label.QuerySelector(".moka-radio-section__count")!.TextContent);
		Assert.Equal("Dark pages 6", label.TextContent.Trim());
	}

	[Fact]
	public void WithoutACount_TheHeadingIsTheLabelAlone()
	{
		IRenderedComponent<MokaRadioGroup<string>> cut = RenderSections(browse: false);

		Assert.Empty(cut.FindAll(".moka-radio-section__count"));
	}

	[Fact]
	public void Hints_WrapByDefault()
	{
		IRenderedComponent<MokaRadioGroup<string>> cut = RenderSections(browse: false);

		IElement hint = cut.FindAll(".moka-radio-item__hint")[0];
		Assert.DoesNotContain("moka-radio-item__hint--one-line", hint.ClassList);
		Assert.False(hint.HasAttribute("title"));
	}

	[Fact]
	public void WrapHintsOff_KeepsEachHintOnOneLine_WithTheWholeHintAsItsTitle()
	{
		IRenderedComponent<MokaRadioGroup<string>> cut = RenderSections(browse: false, wrapHints: false);

		IElement hint = cut.FindAll(".moka-radio-item__hint")[0];
		Assert.Contains("moka-radio-item__hint--one-line", hint.ClassList);
		Assert.Equal("Source Serif 4, Inter", hint.GetAttribute("title"));
	}
}
