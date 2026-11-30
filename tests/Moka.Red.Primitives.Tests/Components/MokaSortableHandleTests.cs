using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Moka.Red.Icons;
using Moka.Red.Primitives.Icon;
using Moka.Red.Primitives.Sortable;
using Moka.Red.Tests.Shared;

namespace Moka.Red.Primitives.Tests.Components;

// Tall cards in a sortable had the list's grip halfway down their edge, far from their header, and a second frame round
// their own border. A template can now place the grip itself, and Plain items draw no frame.
public sealed class MokaSortableHandleTests : BunitContext
{
	private const string Css = "MokaSortable.razor.css";

	private static readonly string[] Cards = ["Experience", "Education", "Skills"];

	public MokaSortableHandleTests() => JSInterop.Mode = JSRuntimeMode.Loose;

	[Fact]
	public void TheHandle_IsAHiddenGripWithA24PixelHitArea()
	{
		IRenderedComponent<MokaSortableHandle> cut = Render<MokaSortableHandle>(p => p.Add(x => x.Class, "card-grip"));

		IElement grip = cut.Find("span");
		Assert.Equal(["moka-sortable-handle", "moka-hit-target", "card-grip"], grip.ClassList);
		Assert.Equal("true", grip.GetAttribute("aria-hidden"));
		Assert.Equal(MokaIcons.Action.GripVertical.Name, cut.FindComponent<MokaIcon>().Instance.Icon.Name);
	}

	[Fact]
	public void TheListsOwnGrip_IsTheHandle_MarkedAsDrawn()
	{
		IRenderedComponent<MokaSortable<string>> cut = Render<MokaSortable<string>>(p => p
			.Add(x => x.Items, Cards)
			.Add(x => x.DragHandle, true));

		Assert.Equal(3, cut.FindAll(".moka-sortable-item > .moka-sortable-handle.moka-sortable-handle--drawn").Count);
		Assert.Equal(3, cut.FindComponents<MokaSortableHandle>().Count);
	}

	[Fact]
	public void AHandleInTheTemplate_LandsInsideTheItem_WithTheSameClass()
	{
		IRenderedComponent<MokaSortable<string>> cut = Render<MokaSortable<string>>(p => p
			.Add(x => x.Items, Cards)
			.Add(x => x.DragHandle, true)
			.Add(x => x.ItemTemplate, card => builder =>
			{
				builder.OpenElement(0, "header");
				builder.OpenComponent<MokaSortableHandle>(1);
				builder.CloseComponent();
				builder.AddContent(2, card);
				builder.CloseElement();
			}));

		IElement first = cut.FindAll(".moka-sortable-item")[0];
		Assert.Single(first.QuerySelectorAll("header > .moka-sortable-handle:not(.moka-sortable-handle--drawn)"));
	}

	[Fact]
	public void AnItemWithItsOwnHandle_HidesTheListsGrip()
	{
		IReadOnlyDictionary<string, string> rule = ScopedCss.Declarations(Css,
			".moka-sortable-item:has(.moka-sortable-handle:not(.moka-sortable-handle--drawn)) ::deep > .moka-sortable-handle--drawn");

		Assert.Equal("none", rule["display"]);
	}

	[Fact]
	public void ItemsAreFramedByDefault()
	{
		IRenderedComponent<MokaSortable<string>> cut = Render<MokaSortable<string>>(p => p.Add(x => x.Items, Cards));

		Assert.DoesNotContain("moka-sortable--plain", cut.Find(".moka-sortable").ClassList);
	}

	[Fact]
	public void PlainItems_DrawNoFrame_AndTheTemplateFillsThem()
	{
		IRenderedComponent<MokaSortable<string>> cut = Render<MokaSortable<string>>(p => p
			.Add(x => x.Items, Cards)
			.Add(x => x.ItemLook, MokaSortableItemLook.Plain));

		Assert.Contains("moka-sortable--plain", cut.Find(".moka-sortable").ClassList);

		IReadOnlyDictionary<string, string> item = ScopedCss.Declarations(Css, ".moka-sortable.moka-sortable--plain > .moka-sortable-item");
		Assert.Equal("0", item["padding"]);
		Assert.Equal("none", item["border"]);
		Assert.Equal("none", item["background"]);
		Assert.Equal("none", ScopedCss.Declarations(Css, ".moka-sortable.moka-sortable--plain > .moka-sortable-item:hover")["background"]);
		Assert.Equal("1 1 auto",
			ScopedCss.Declarations(Css, ".moka-sortable--plain > .moka-sortable-item ::deep > :not(.moka-sortable-handle)")["flex"]);
	}
}
