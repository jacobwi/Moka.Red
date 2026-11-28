using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Moka.Red.Feedback.CommandPalette;
using Moka.Red.Feedback.Extensions;

namespace Moka.Red.Feedback.Tests.Components.CommandPalette;

// A page builds commands from what it shows now, and the palette in the layout listed only what was registered before it
// opened. Recent kept every id it was given and listed commands that couldn't run. Mod+K opened the palette over another
// dialog.
public class MokaCommandPaletteSourceTests : CommandPaletteTestBase
{
	private static Func<CancellationToken, Task<IReadOnlyList<MokaCommand>>> Gives(params MokaCommand[] commands) =>
		_ => Task.FromResult<IReadOnlyList<MokaCommand>>(commands);

	[Fact]
	public async Task ASource_IsAskedEachTimeThePaletteOpens_AndItsCommandsFollowTheRegisteredOnes()
	{
		int asked = 0;
		using IDisposable source = Palette.AddSource(_ =>
		{
			asked++;
			return Task.FromResult<IReadOnlyList<MokaCommand>>([Command($"page-{asked}", $"Page {asked}")]);
		});

		IRenderedComponent<MokaCommandPalette> cut = await Open([Command("home", "Home")]);
		cut.WaitForAssertion(() => Assert.Equal(["Home", "Page 1"], Titles(cut)));

		await cut.InvokeAsync(Palette.Close);
		await cut.InvokeAsync(Palette.Open);

		cut.WaitForAssertion(() => Assert.Equal(["Home", "Page 2"], Titles(cut)));
		Assert.Equal(2, asked);
	}

	[Fact]
	public async Task WhileASourceWaits_TheRegisteredCommandsShow_WithALoadingRow()
	{
		TaskCompletionSource<IReadOnlyList<MokaCommand>> answer = new();
		using IDisposable source = Palette.AddSource(_ => answer.Task);

		IRenderedComponent<MokaCommandPalette> cut = await Open([Command("home", "Home"), Command("help", "Help")]);
		await Press(cut, "ArrowDown");

		Assert.Equal(["Home", "Help"], Titles(cut));
		Assert.Contains("Loading commands", cut.Find(".moka-command-palette__note").TextContent, StringComparison.Ordinal);

		await cut.InvokeAsync(() => answer.SetResult([Command("rename", "Rename")]));

		cut.WaitForAssertion(() => Assert.Equal(["Home", "Help", "Rename"], Titles(cut)));
		Assert.Empty(cut.FindAll(".moka-command-palette__note"));
		Assert.Equal("Help", Highlighted(cut));
	}

	[Fact]
	public async Task ClosingFirst_CancelsTheSource_AndALateAnswerIsDropped()
	{
		TaskCompletionSource<IReadOnlyList<MokaCommand>> answer = new();
		CancellationToken seen = default;
		using IDisposable source = Palette.AddSource(token =>
		{
			seen = token;
			return answer.Task;
		});

		IRenderedComponent<MokaCommandPalette> cut = await Open([Command("home", "Home")]);
		await cut.InvokeAsync(Palette.Close);

		Assert.True(seen.IsCancellationRequested);
		await cut.InvokeAsync(() => answer.SetResult([Command("late", "Late")]));
		Assert.DoesNotContain("Late", cut.Markup, StringComparison.Ordinal);
	}

	[Fact]
	public async Task AFailingSource_LeavesItsCommandsOut_AndThePaletteSaysSo()
	{
		using IDisposable broken = Palette.AddSource(_ => throw new InvalidOperationException("No document"));
		using IDisposable working = Palette.AddSource(Gives(Command("rename", "Rename")));

		IRenderedComponent<MokaCommandPalette> cut = await Open([Command("home", "Home")]);

		cut.WaitForAssertion(() => Assert.Equal(["Home", "Rename"], Titles(cut)));
		Assert.Equal("Some commands couldn't be loaded", cut.Find(".moka-command-palette__note--failed").TextContent.Trim());
	}

	[Fact]
	public async Task DisposingTheRegistration_RemovesTheSource()
	{
		IDisposable source = Palette.AddSource(Gives(Command("rename", "Rename")));
		source.Dispose();

		IRenderedComponent<MokaCommandPalette> cut = await Open([Command("home", "Home")]);

		Assert.Equal(["Home"], Titles(cut));
		Assert.Empty(Palette.Sources);
	}

	[Fact]
	public async Task ASourcesCommand_IsRememberedInRecent()
	{
		using IDisposable source = Palette.AddSource(Gives(Command("rename", "Rename")));
		IRenderedComponent<MokaCommandPalette> cut = await Open([Command("home", "Home")], p => p.Add(x => x.ShowRecent, true));
		cut.WaitForAssertion(() => Assert.Contains("Rename", Titles(cut)));

		await Type(cut, "Rename");
		await Press(cut, "Enter");
		await cut.InvokeAsync(Palette.Open);

		cut.WaitForAssertion(() => Assert.Equal("Recent", Headings(cut)[0]));
		Assert.Equal("Rename", Titles(cut)[0]);
	}

	[Fact]
	public async Task Recent_LeavesOutADisabledCommand_WhichStaysInItsGroup()
	{
		Palette.SetRecent(["off", "on"]);
		MokaCommand off = new() { Id = "off", Title = "Off", Group = "Edit", Disabled = true };

		IRenderedComponent<MokaCommandPalette> cut = await Open([off, Command("on", "On", "Edit")], p => p.Add(x => x.ShowRecent, true));

		Assert.Equal(["Recent", "Edit"], Headings(cut));
		Assert.Equal(["On", "Off"], Titles(cut));
	}

	[Fact]
	public void Recent_KeepsTwentyIds_ByDefault()
	{
		Palette.SetRecent(Enumerable.Range(0, 30).Select(i => $"c{i}"));

		Assert.Equal(20, Palette.Recent.Count);
		Assert.Equal("c0", Palette.Recent[0]);
		Assert.Equal("c19", Palette.Recent[^1]);
	}

	[Fact]
	public void RecentCommandLimit_SetsHowManyIdsAreKept_AndNullKeepsThemAll()
	{
		MokaCommandPaletteService three = new(Options.Create(new MokaFeedbackOptions { RecentCommandLimit = 3 }));
		MokaCommandPaletteService all = new(Options.Create(new MokaFeedbackOptions { RecentCommandLimit = null }));

		three.SetRecent(["a", "b", "c", "d"]);
		all.SetRecent(Enumerable.Range(0, 50).Select(i => $"c{i}"));

		Assert.Equal(["a", "b", "c"], three.Recent);
		Assert.Equal(50, all.Recent.Count);
		Assert.Throws<ArgumentOutOfRangeException>(() => new MokaFeedbackOptions { RecentCommandLimit = 0 });
	}

	// Code built against 0.12.2 or earlier calls the parameterless constructor, and a default value on another one only
	// fills in at compile time, so that code failed with a MissingMethodException.
	[Fact]
	public void TheParameterlessConstructor_IsKept_WithTheDefaultLimit()
	{
		Assert.NotNull(typeof(MokaCommandPaletteService).GetConstructor(System.Type.EmptyTypes));

		MokaCommandPaletteService service = new();
		service.SetRecent(Enumerable.Range(0, 30).Select(i => $"c{i}"));

		Assert.Equal(20, service.Recent.Count);
	}

	[Fact]
	public void RecentCommandLimit_IsReadFromTheAppsOptions()
	{
		using BunitContext context = new();
		context.Services.AddMokaFeedback(options => options.RecentCommandLimit = 2);
		IMokaCommandPaletteService palette = context.Services.GetRequiredService<IMokaCommandPaletteService>();

		palette.SetRecent(["a", "b", "c"]);

		Assert.Equal(["a", "b"], palette.Recent);
	}

	[Fact]
	public async Task OnOpen_ThePaletteListensForItsShortcutToClose()
	{
		IRenderedComponent<MokaCommandPalette> cut = await Open([Command("home", "Home")], p => p.Add(x => x.Shortcut, "Ctrl+P"));

		cut.WaitForAssertion(() => Assert.Equal("Ctrl+P", PaletteModule.Invocations["bindCloseKey"].Single().Arguments[2]));
	}
}
