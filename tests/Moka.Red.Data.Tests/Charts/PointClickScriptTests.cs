using System.Text.Json;
using Moka.Red.Tests.Shared;

namespace Moka.Red.Data.Tests.Charts;

/// <summary>
///     What moka-chart.js tells .NET when a chart is clicked or tapped with nothing pointed at before, and when its
///     keyboard grid takes the focus, run in Node.js over a small stand-in for the DOM (<c>Script/point-click.mjs</c>).
///     Skipped where Node.js isn't installed.
/// </summary>
public sealed class PointClickScriptTests
{
	private static readonly Lazy<JsonElement?> Result = new(() => ScriptRunner.Run("point-click.mjs"));

	[Fact]
	public void AFirstTapOnAPart_ReportsItsPoint_AndPicksIt()
	{
		JsonElement tap = Results().GetProperty("firstTap");

		Assert.Equal("[[\"OnActive\",0,-1,4,false]]", tap.GetProperty("active").GetRawText());
		Assert.Equal("[[\"OnSelect\",0,-1,4]]", tap.GetProperty("select").GetRawText());
	}

	[Fact]
	public void AClickWithNoPosition_OnAPart_StillPicksThePart() =>
		Assert.Equal("[[\"OnSelect\",0,-1,2]]", Results().GetProperty("positionless").GetRawText());

	[Fact]
	public void AClickOnBars_PicksTheColumnItLandedIn_AndOneWithNoPositionPicksNothing()
	{
		JsonElement bars = Results().GetProperty("bars");

		Assert.Equal("[[\"OnSelect\",0,-1,3]]", bars.GetProperty("column").GetRawText());
		Assert.Empty(bars.GetProperty("positionless").EnumerateArray());
	}

	[Fact]
	public void AFirstClickOnALine_PullsTheGeometry_ThenPicksTheNearestPoint()
	{
		JsonElement line = Results().GetProperty("line");

		Assert.Equal(1, line.GetProperty("pulled").GetInt32());
		Assert.Equal("[[\"OnSelect\",0,-1,2]]", line.GetProperty("select").GetRawText());
	}

	[Fact]
	public void TheFocus_LightsTheFirstPart_SoEnterPicksIt_AndComesBackToThePartTheKeysLeftLit()
	{
		JsonElement keys = Results().GetProperty("keys");

		Assert.Equal("[[\"OnActive\",0,-1,0,true]]", keys.GetProperty("focused").GetRawText());
		Assert.Equal("[[\"OnActive\",0,-1,1,true]]", keys.GetProperty("returned").GetRawText());
		Assert.Equal("[[\"OnSelect\",0,-1,1]]", keys.GetProperty("picked").GetRawText());
	}

	[Fact]
	public void OnALine_TheFocusLightsTheNewestPoint_ThenThePointAClickPicked()
	{
		JsonElement line = Results().GetProperty("lineFocus");

		Assert.Equal("[[\"OnActive\",0,0,3,true]]", line.GetProperty("first").GetRawText());
		Assert.Equal("[[\"OnActive\",0,0,0,true]]", line.GetProperty("again").GetRawText());
	}

	[Fact]
	public void WithNothingLit_TheFirstEnterLightsThePointAClickPicked_AndTheSecondPicksIt()
	{
		JsonElement enter = Results().GetProperty("enterLights");

		Assert.Equal(0, enter.GetProperty("afterClickFocus").GetInt32());
		Assert.Equal("[[\"OnSelect\",0,-1,3]]", enter.GetProperty("clicked").GetRawText());
		Assert.Equal("[[\"OnActive\",0,-1,3,true]]", enter.GetProperty("afterFirst").GetProperty("active").GetRawText());
		Assert.Empty(enter.GetProperty("afterFirst").GetProperty("select").EnumerateArray());
		Assert.Equal("[[\"OnSelect\",0,-1,3]]", enter.GetProperty("select").GetRawText());
	}

	private static JsonElement Results()
	{
		Assert.SkipUnless(Result.Value is not null, "Node.js isn't installed, so the chart script can't be run.");
		return Result.Value!.Value;
	}
}
