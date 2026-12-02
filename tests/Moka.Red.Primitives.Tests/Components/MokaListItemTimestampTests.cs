using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Moka.Red.Core.Enums;
using Moka.Red.Primitives.List;
using Moka.Red.Primitives.RelativeTime;
using Moka.Red.Tests.Shared;

namespace Moka.Red.Primitives.Tests.Components;

// A row's time ends its second line, after the description, and keeps itself current. bUnit lays nothing out, so the
// layout is read from the stylesheet.
public sealed class MokaListItemTimestampTests : BunitContext
{
	private const string Css = "MokaList.razor.css";

	private readonly FakeClock _clock = new();

	public MokaListItemTimestampTests()
	{
		JSInterop.Mode = JSRuntimeMode.Loose;
		Services.AddSingleton<TimeProvider>(_clock);
		SetRendererInfo(new RendererInfo("Static", false));
	}

	private DateTimeOffset MinutesAgo(int minutes) => _clock.GetUtcNow().AddMinutes(-minutes);

	private IRenderedComponent<MokaList> Row(Action<ComponentParameterCollectionBuilder<MokaListItem>> item) =>
		Render<MokaList>(p => p.AddChildContent<MokaListItem>(row =>
		{
			row.Add(x => x.Text, "photo.jpg");
			item(row);
		}));

	// The tooltip's popup sits in the markup, hidden until hovered, so the line's text is read without it.
	private static string Shown(IElement element)
	{
		IElement copy = (IElement)element.Clone();
		foreach (IElement popup in copy.QuerySelectorAll("[role=tooltip]").ToList())
		{
			popup.Remove();
		}

		return copy.TextContent;
	}

	[Fact]
	public void WithoutATimestamp_TheSecondLineIsAsItWas()
	{
		IRenderedComponent<MokaList> cut = Row(row => row.Add(x => x.SecondaryText, "From BC1"));

		IElement secondary = cut.Find(".moka-list-item__secondary");
		Assert.Equal("moka-list-item__content", secondary.ParentElement!.ClassName);
		Assert.Empty(cut.FindAll(".moka-list-item__secondary-line"));
		Assert.Empty(cut.FindComponents<MokaRelativeTime>());
	}

	[Fact]
	public void TheTime_FollowsTheDescription_OnTheSecondLine()
	{
		IRenderedComponent<MokaList> cut = Row(row => row
			.Add(x => x.SecondaryText, "From BC1 · 2.0 MiB")
			.Add(x => x.Timestamp, MinutesAgo(3)));

		IElement line = cut.Find(".moka-list-item__content > .moka-list-item__secondary-line");
		Assert.Equal(["moka-list-item__secondary", "moka-list-item__separator", "moka-relative-time moka-list-item__time"],
			line.Children.Select(child => child.ClassName == "moka-tooltip-trigger"
				? child.FirstElementChild!.ClassName
				: child.ClassName));
		Assert.Equal("From BC1 · 2.0 MiB · 3 minutes ago", Shown(line));
	}

	[Fact]
	public void WithoutADescription_TheTimeIsTheSecondLine()
	{
		IRenderedComponent<MokaList> cut = Row(row => row.Add(x => x.Timestamp, MinutesAgo(1)));

		IElement line = cut.Find(".moka-list-item__secondary-line");
		Assert.Empty(line.QuerySelectorAll(".moka-list-item__secondary, .moka-list-item__separator"));
		Assert.Equal("1 minute ago", Shown(line));
	}

	[Fact]
	public void TheTime_StaysWhole_WhileTheDescriptionGivesWayToItsEllipsis()
	{
		IReadOnlyDictionary<string, string> line = ScopedCss.Declarations(Css, ".moka-list ::deep .moka-list-item__secondary-line");
		IReadOnlyDictionary<string, string> time = ScopedCss.Declarations(Css, ".moka-list ::deep .moka-list-item__time");

		Assert.Equal("flex", line["display"]);
		Assert.Equal("baseline", line["align-items"]);
		Assert.Equal("none", time["flex"]);
		Assert.Equal("ellipsis", ScopedCss.Declarations(Css, ".moka-list ::deep .moka-list-item__secondary")["text-overflow"]);
	}

	[Fact]
	public void AWrappingDescription_LetsTheTimeFlowOnAfterIt_AndARowsOwnSettingWins()
	{
		Assert.Equal("block", ScopedCss.Declarations(Css, ".moka-list--wrap-secondary ::deep .moka-list-item__secondary-line")["display"]);
		Assert.Equal("block",
			ScopedCss.Declarations(Css, ".moka-list ::deep .moka-list-item--wrap-secondary .moka-list-item__secondary-line")["display"]);
		Assert.Equal("flex",
			ScopedCss.Declarations(Css, ".moka-list ::deep .moka-list-item--one-line-secondary .moka-list-item__secondary-line")["display"]);
	}

	[Theory]
	[InlineData(".moka-list ::deep .moka-list-item__")]
	[InlineData(".moka-gate .moka-list ::deep .moka-list-item__")]
	public void TheDotAndTheTime_ReadLikeTheDescription(string rule)
	{
		string[] look = ["font-size", "color", "opacity"];
		IReadOnlyDictionary<string, string> description = ScopedCss.Declarations(Css, rule + "secondary");

		foreach (string part in new[] { "separator", "time" })
		{
			IReadOnlyDictionary<string, string> declarations = ScopedCss.Declarations(Css, rule + part);
			Assert.All(look, property => Assert.Equal(description[property], declarations[property]));
		}
	}

	[Fact]
	public void AHelpDescription_TakesItsDotWithIt_WhenDescriptionsAreOff_ButTheTimeStays()
	{
		IRenderedComponent<MokaList> cut = Row(row => row
			.Add(x => x.SecondaryText, "Tap to open")
			.Add(x => x.SecondaryKind, MokaTextKind.Help)
			.Add(x => x.Timestamp, MinutesAgo(3)));

		Assert.Contains("moka-about", cut.Find(".moka-list-item__secondary").ClassList);
		Assert.Contains("moka-about", cut.Find(".moka-list-item__separator").ClassList);
		Assert.DoesNotContain("moka-about", cut.Find("time").ClassList);
	}

	[Fact]
	public void TheWords_CanBeReplaced()
	{
		IRenderedComponent<MokaList> cut = Row(row => row
			.Add(x => x.Timestamp, MinutesAgo(3))
			.Add(x => x.TimestampWords, age => $"il y a {age.TotalMinutes:0} min"));

		Assert.Equal("il y a 3 min", cut.Find("time").TextContent);
	}

	[Fact]
	public void TheDateAndTime_AreInATooltip()
	{
		IRenderedComponent<MokaList> cut = Row(row => row.Add(x => x.Timestamp, MinutesAgo(3)));

		IElement time = cut.Find("time");
		Assert.False(string.IsNullOrEmpty(time.GetAttribute("aria-description")));
		Assert.NotNull(time.Closest(".moka-tooltip-trigger"));
	}

	[Fact]
	public void TheTime_KeepsItselfCurrent()
	{
		SetRendererInfo(new RendererInfo("Server", true));
		IRenderedComponent<MokaList> cut = Row(row => row.Add(x => x.Timestamp, MinutesAgo(3)));

		_clock.Advance(TimeSpan.FromSeconds(61));

		cut.WaitForAssertion(() => Assert.Equal("4 minutes ago", cut.Find("time").TextContent), TimeSpan.FromSeconds(10));
	}
}
