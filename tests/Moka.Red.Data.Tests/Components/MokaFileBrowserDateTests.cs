using AngleSharp.Dom;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Moka.Red.Data.FileBrowser;

namespace Moka.Red.Data.Tests.Components;

// The browser wrote dates in the process's zone and fixed formats, so a server whose zone wasn't the one the app shows
// times in wrote the wrong day and hour. TimeZone, DateFormat and DateTimeFormat cover the list, the cards, the
// preview, the terminal look and the date groups.
public sealed class MokaFileBrowserDateTests : MokaFileBrowserKit
{
	private static readonly TimeZoneInfo PlusTwo = TimeZoneInfo.CreateCustomTimeZone("Test+02", TimeSpan.FromHours(2), "Test+02", "Test+02");

	private static readonly DateTimeOffset Now = new(2026, 11, 29, 22, 30, 0, TimeSpan.Zero);

	public MokaFileBrowserDateTests() => Services.AddSingleton<TimeProvider>(new FixedClock(Now));

	[Fact]
	public void ThePreview_WritesTheDateInTheZone_AndFormatGiven()
	{
		Tree["/"] = [new FileEntry("/a", "a.txt", Size: 1, Modified: Now)];
		IRenderedComponent<MokaFileBrowser<FileEntry>> cut = RenderBrowser(p => p
			.Add(x => x.PreviewPane, true)
			.Add(x => x.TimeZone, PlusTwo)
			.Add(x => x.DateTimeFormat, "yyyy-MM-dd HH:mm"));

		Click(cut, "a.txt");

		IElement pane = cut.Find(".moka-file-browser__preview");
		Assert.Equal(["Size", "1 B", "Modified", "2026-11-30 00:30"], pane.QuerySelectorAll("dt, dd").Select(fact => fact.TextContent.Trim()));
	}

	[Fact]
	public void TheList_WritesAnOldDateInTheZone_AndFormatGiven()
	{
		Tree["/"] = [new FileEntry("/a", "a.txt", Size: 1, Modified: new DateTimeOffset(2026, 1, 1, 23, 30, 0, TimeSpan.Zero))];
		IRenderedComponent<MokaFileBrowser<FileEntry>> cut = RenderBrowser(p => p
			.Add(x => x.TimeZone, PlusTwo)
			.Add(x => x.DateFormat, "yyyy-MM-dd"));

		Assert.Equal("2026-01-02", Row(cut, "a.txt").QuerySelector("time")!.TextContent.Trim());
	}

	[Fact]
	public void DateGroups_FollowTheZonesDays()
	{
		// 01:30 on the 29th: today in UTC, where it's 22:30, and yesterday at +02:00, where it's past midnight.
		Tree["/"] = [new FileEntry("/a", "a.txt", Size: 1, Modified: Now.AddHours(-21))];
		IRenderedComponent<MokaFileBrowser<FileEntry>> cut = RenderBrowser(p => p.Add(x => x.GroupBy, MokaFileGroupBy.Date));
		Assert.Equal(["Today"], GroupNames(cut));

		cut.Render(p => p.Add(x => x.TimeZone, PlusTwo));

		Assert.Equal(["Yesterday"], GroupNames(cut));
	}

	[Fact]
	public void TheTerminalLook_WritesItsTimeInTheZone()
	{
		Tree["/"] = [new FileEntry("/a", "a.txt", Size: 1, Modified: Now)];
		IRenderedComponent<MokaFileBrowser<FileEntry>> cut = RenderBrowser(p => p
			.Add(x => x.RowStyle, MokaFileRowStyle.Terminal)
			.Add(x => x.TimeZone, PlusTwo));

		Assert.Equal("Nov 30 00:30", cut.Find(".moka-file-browser__term-date").TextContent);
	}

	[Fact]
	public void WithoutAZone_DatesFollowTheRegisteredClock()
	{
		Tree["/"] = [new FileEntry("/a", "a.txt", Size: 1, Modified: Now)];
		IRenderedComponent<MokaFileBrowser<FileEntry>> cut = RenderBrowser(p => p.Add(x => x.RowStyle, MokaFileRowStyle.Terminal));

		Assert.Equal("Nov 29 22:30", cut.Find(".moka-file-browser__term-date").TextContent);
	}

	private static string[] GroupNames(IRenderedComponent<MokaFileBrowser<FileEntry>> cut) =>
		[.. cut.FindAll(".moka-file-browser__group-name").Select(name => name.TextContent)];

	private sealed class FixedClock(DateTimeOffset now) : TimeProvider
	{
		public override DateTimeOffset GetUtcNow() => now;

		public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
	}
}
