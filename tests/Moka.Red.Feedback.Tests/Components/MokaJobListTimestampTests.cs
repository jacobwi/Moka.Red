using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Moka.Red.Feedback.JobList;
using Moka.Red.Primitives.RelativeTime;
using Moka.Red.Tests.Shared;

namespace Moka.Red.Feedback.Tests.Components;

// Two jobs for the same file read the same until each says when it started. The time ends the second line and keeps
// itself current, so a row that didn't change still skips its render.
public sealed class MokaJobListTimestampTests : BunitContext
{
	private const string Module = "./_content/Moka.Red.Feedback/JobList/MokaJobList.razor.js";

	private readonly FakeClock _clock = new();

	public MokaJobListTimestampTests()
	{
		JSInterop.Mode = JSRuntimeMode.Loose;
		JSInterop.SetupModule(Module);
		Services.AddSingleton<TimeProvider>(_clock);
		SetRendererInfo(new RendererInfo("Static", false));
	}

	private DateTimeOffset MinutesAgo(int minutes) => _clock.GetUtcNow().AddMinutes(-minutes);

	private MokaJob Backup(int? minutesAgo) => new("b", "backup.zip", MokaJobState.Done)
	{
		Detail = "To Archive",
		TotalBytes = 48_000_000,
		Timestamp = minutesAgo is { } minutes ? MinutesAgo(minutes) : null
	};

	private IRenderedComponent<MokaJobList> List(params MokaJob[] jobs) =>
		Render<MokaJobList>(p => p.Add(x => x.Jobs, jobs));

	private static string Meta(IRenderedComponent<MokaJobList> cut) => Shown(cut.Find(".moka-job-list__meta"));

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
	public void TheTime_EndsTheSecondLine_AfterTheFacts()
	{
		string facts = Meta(List(Backup(null)));

		IRenderedComponent<MokaJobList> cut = List(Backup(3));

		Assert.Equal($"{facts}, 3 minutes ago", Meta(cut));
		IElement time = cut.Find(".moka-job-list__meta time.moka-job-list__time");
		Assert.Equal("3 minutes ago", time.TextContent);
		Assert.NotNull(time.GetAttribute("datetime"));
	}

	[Fact]
	public void WithoutATimestamp_TheRowDrawsNoTime()
	{
		IRenderedComponent<MokaJobList> cut = List(Backup(null));

		Assert.Empty(cut.FindComponents<MokaRelativeTime>());
		Assert.Empty(cut.FindAll(".moka-job-list__when"));
	}

	[Fact]
	public void TheTime_TellsTwoJobsForTheSameFileApart()
	{
		IRenderedComponent<MokaJobList> cut = List(Backup(42), Backup(3) with { Id = "b2" });

		Assert.Equal(["42 minutes ago", "3 minutes ago"], cut.FindAll("time").Select(time => time.TextContent));
	}

	[Fact]
	public void AJobWithNothingElseToSay_ShowsItsTimeAlone()
	{
		IRenderedComponent<MokaJobList> cut = List(new MokaJob("q", "notes.txt", MokaJobState.Running) { Timestamp = MinutesAgo(1) });

		Assert.Equal("1 minute ago", Meta(cut));
	}

	[Fact]
	public void AFailedJob_FollowsItsReasonWithItsTime_InTheQuieterColor()
	{
		IRenderedComponent<MokaJobList> cut = List(new MokaJob("r", "report.pdf", MokaJobState.Failed)
		{
			Error = "Disk full.",
			Timestamp = MinutesAgo(5)
		});

		IElement error = cut.Find(".moka-job-list__error");
		Assert.Equal("Disk full. 5 minutes ago", Shown(error));
		Assert.Equal("5 minutes ago", error.QuerySelector(".moka-job-list__when time")!.TextContent);
		Assert.Equal("var(--moka-color-on-surface-variant)",
			ScopedCss.Declarations("MokaJobList.razor.css", ".moka-job-list__when")["color"]);
	}

	[Fact]
	public void TheWords_CanBeReplaced()
	{
		IRenderedComponent<MokaJobList> cut = Render<MokaJobList>(p => p
			.Add(x => x.Jobs, [Backup(3)])
			.Add(x => x.Text, new MokaJobListText { TimestampWords = age => $"vor {age.TotalMinutes:0} Minuten" }));

		Assert.Equal("vor 3 Minuten", cut.Find("time").TextContent);
	}

	[Fact]
	public void TheDateAndTime_AreInATooltip_AndReadAfterTheWords()
	{
		IRenderedComponent<MokaJobList> cut = List(Backup(3));

		IElement time = cut.Find("time");
		Assert.False(string.IsNullOrEmpty(time.GetAttribute("aria-description")));
		Assert.NotNull(time.Closest(".moka-tooltip-trigger"));
	}

	[Fact]
	public void TheTime_KeepsItselfCurrent_WithoutRedrawingItsRow()
	{
		SetRendererInfo(new RendererInfo("Server", true));
		int formats = 0;
		Func<double, string> counting = bytes =>
		{
			formats++;
			return "48 MB";
		};
		IRenderedComponent<MokaJobList> cut = Render<MokaJobList>(p => p
			.Add(x => x.Jobs, [Backup(3)])
			.Add(x => x.ByteFormatter, counting));
		formats = 0;

		_clock.Advance(TimeSpan.FromSeconds(61));

		cut.WaitForAssertion(() => Assert.Equal("4 minutes ago", cut.Find("time").TextContent), TimeSpan.FromSeconds(10));
		Assert.Equal(0, formats);
	}

	[Fact]
	public void ATimestampedRowThatDidNotChange_SkipsTheListsRender()
	{
		int formats = 0;
		Func<double, string> counting = bytes =>
		{
			formats++;
			return "48 MB";
		};
		MokaJob job = Backup(3);
		IRenderedComponent<MokaJobList> cut = Render<MokaJobList>(p => p
			.Add(x => x.Jobs, [job])
			.Add(x => x.ByteFormatter, counting));
		formats = 0;

		cut.Render(p => p.Add(x => x.Jobs, [job with { }]));

		Assert.Equal(0, formats);
	}

	[Fact]
	public void ANewTimestamp_RedrawsTheRow()
	{
		IRenderedComponent<MokaJobList> cut = List(Backup(3));

		cut.Render(p => p.Add(x => x.Jobs, [Backup(10)]));

		Assert.Equal("10 minutes ago", cut.Find("time").TextContent);
	}
}
