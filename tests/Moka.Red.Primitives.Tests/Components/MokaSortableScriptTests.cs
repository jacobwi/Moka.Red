using System.Text.Json;
using Moka.Red.Tests.Shared;

namespace Moka.Red.Primitives.Tests.Components;

/// <summary>
///     How MokaSortable.razor.js moves an item from the keyboard, run in Node.js over a stand-in for a list of four items,
///     Alpha to Delta, 32 px tall with 8 px between them (<c>Script/sortable-keys.mjs</c>). Skipped where Node.js isn't
///     installed.
/// </summary>
public sealed class MokaSortableScriptTests
{
	private static readonly Lazy<JsonElement?> Result = new(() => ScriptRunner.Run(
		["tests", "Moka.Red.Primitives.Tests", "Components", "Script", "sortable-keys.mjs"],
		["src", "Moka.Red.Primitives", "Sortable", "MokaSortable.razor.js"]));

	private static JsonElement Json()
	{
		JsonElement? result = Result.Value;
		Assert.SkipUnless(result is not null, "Node.js isn't installed, so the sortable's script can't be run.");
		return result!.Value;
	}

	[Fact]
	public void Space_PicksTheItemUp()
	{
		JsonElement down = Json().GetProperty("down");

		Assert.True(down.GetProperty("picked").GetBoolean());
		Assert.Equal("Picked up Beta. Position 2 of 4.", down.GetProperty("heard")[0].GetString());
	}

	// Only the drop reaches .NET: the item at 1 goes to 3, from the keyboard, so focus follows it.
	[Fact]
	public void TheArrowsMoveIt_AndOnlyTheDropReachesDotNet()
	{
		JsonElement down = Json().GetProperty("down");

		Assert.Equal(0, down.GetProperty("callsWhileMoving").GetInt32());
		JsonElement call = Assert.Single(down.GetProperty("calls").EnumerateArray());
		Assert.Equal(["Move", "1", "3", "True"], call.EnumerateArray().Select(static part => part.ToString()));
		Assert.True(down.GetProperty("dropPrevented").GetBoolean());
		Assert.False(down.GetProperty("pickedAfterDrop").GetBoolean());
		Assert.Equal(JsonValueKind.Null, down.GetProperty("barAfterDrop").ValueKind);
	}

	[Fact]
	public void EachStep_IsAnnounced()
	{
		Assert.Equal(
			["Picked up Beta. Position 2 of 4.", "Position 3 of 4.", "Position 4 of 4.", "Dropped Beta at position 4 of 4."],
			Json().GetProperty("down").GetProperty("heard").EnumerateArray().Select(static said => said.GetString()));
	}

	// A bar across the gap before Delta (top 120), then after it (bottom 152), 3 px thick and as wide as the items.
	[Fact]
	public void TheBar_MarksWhereTheItemWouldLand()
	{
		JsonElement down = Json().GetProperty("down");

		Assert.Equal(114.5, down.GetProperty("barOnce").GetProperty("top").GetDouble());
		Assert.Equal(154.5, down.GetProperty("barAtEnd").GetProperty("top").GetDouble());
		Assert.Equal(100, down.GetProperty("barAtEnd").GetProperty("width").GetDouble());
		Assert.Equal(3, down.GetProperty("barAtEnd").GetProperty("height").GetDouble());
		Assert.Equal(2, down.GetProperty("scrolledToDelta").GetInt32());
	}

	[Fact]
	public void Escape_PutsItBack_AndKeepsTheKeyFromAnOuterDialog()
	{
		JsonElement escape = Json().GetProperty("escape");

		Assert.Empty(escape.GetProperty("calls").EnumerateArray());
		Assert.Equal("Gamma stays at position 3.", escape.GetProperty("heard").GetString());
		Assert.True(escape.GetProperty("stopped").GetBoolean());
		Assert.Equal(JsonValueKind.Null, escape.GetProperty("bar").ValueKind);
	}

	// Tab puts it back and still moves focus on.
	[Fact]
	public void Tab_PutsItBack()
	{
		JsonElement tab = Json().GetProperty("tab");

		Assert.Empty(tab.GetProperty("calls").EnumerateArray());
		Assert.Equal("Alpha stays at position 1.", tab.GetProperty("heard").GetString());
		Assert.False(tab.GetProperty("prevented").GetBoolean());
	}

	[Fact]
	public void HomeAndEnter_MoveItToTheTop()
	{
		JsonElement call = Assert.Single(Json().GetProperty("home").GetProperty("calls").EnumerateArray());

		Assert.Equal(["Move", "3", "0", "True"], call.EnumerateArray().Select(static part => part.ToString()));
	}

	[Fact]
	public void ADropWhereItStarted_SendsNothing()
	{
		JsonElement same = Json().GetProperty("same");

		Assert.Empty(same.GetProperty("calls").EnumerateArray());
		Assert.Equal(JsonValueKind.Null, same.GetProperty("barBack").ValueKind);
		Assert.Equal("Dropped Gamma at position 3 of 4.", same.GetProperty("heard").GetString());
	}

	[Fact]
	public void ADisabledItem_CantBePickedUp()
	{
		JsonElement disabled = Json().GetProperty("disabled");

		Assert.False(disabled.GetProperty("prevented").GetBoolean());
		Assert.False(disabled.GetProperty("picked").GetBoolean());
		Assert.Empty(disabled.GetProperty("heard").EnumerateArray());
	}

	// Space on a button inside an item is the button's.
	[Fact]
	public void KeysOnAControlInsideAnItem_AreTheControls()
	{
		JsonElement inner = Json().GetProperty("inner");

		Assert.False(inner.GetProperty("prevented").GetBoolean());
		Assert.False(inner.GetProperty("picked").GetBoolean());
	}

	[Fact]
	public void KeysWithCtrl_AreLeftAlone()
	{
		JsonElement modified = Json().GetProperty("modified");

		Assert.False(modified.GetProperty("prevented").GetBoolean());
		Assert.Equal(1, modified.GetProperty("heard").GetInt32());
	}

	// In a row Right moves on and Down is left to the page; the bar stands in the gap before Gamma (left 216).
	[Fact]
	public void InARow_LeftAndRightMoveIt()
	{
		JsonElement row = Json().GetProperty("row");

		Assert.False(row.GetProperty("downPrevented").GetBoolean());
		Assert.Equal(210.5, row.GetProperty("bar").GetProperty("left").GetDouble());
		Assert.Equal(3, row.GetProperty("bar").GetProperty("width").GetDouble());
		Assert.Equal(32, row.GetProperty("bar").GetProperty("height").GetDouble());
		JsonElement call = Assert.Single(row.GetProperty("calls").EnumerateArray());
		Assert.Equal(["Move", "0", "2", "True"], call.EnumerateArray().Select(static part => part.ToString()));
	}

	// Right to left, Left moves an item on, and the bar stands in the gap to its left (Beta 292 to 392, Gamma 184 to 284).
	[Fact]
	public void InARightToLeftRow_LeftMovesItOn()
	{
		JsonElement rtl = Json().GetProperty("rtl");

		Assert.Equal(286.5, rtl.GetProperty("bar").GetProperty("left").GetDouble());
		JsonElement call = Assert.Single(rtl.GetProperty("calls").EnumerateArray());
		Assert.Equal(["Move", "0", "1", "True"], call.EnumerateArray().Select(static part => part.ToString()));
	}

	[Fact]
	public void LosingFocus_PutsItBack()
	{
		JsonElement blurred = Json().GetProperty("blurred");

		Assert.False(blurred.GetProperty("picked").GetBoolean());
		Assert.Equal("Beta stays at position 2.", blurred.GetProperty("heard").GetString());
	}

	[Fact]
	public void FocusItem_FocusesTheItemAtItsNewPlace() =>
		Assert.Equal([false, false, true, false], Json().GetProperty("focused").EnumerateArray().Select(static f => f.GetBoolean()));

	// The pointer drag is moka-drag.js's, bound with the same options and removed with the keys.
	[Fact]
	public void TheDrag_IsBoundAndRemovedWithTheKeys()
	{
		JsonElement drags = Json().GetProperty("drags");

		Assert.True(drags[0].GetProperty("bound").GetProperty("horizontal").GetBoolean());
		Assert.False(drags[0].GetProperty("bound").GetProperty("dragHandle").GetBoolean());
		Assert.True(drags[1].GetProperty("removed").GetBoolean());
	}

	// The status region and the bar live beside the theme's root and leave with the list.
	[Fact]
	public void Unbinding_RemovesTheStatusTheBarAndTheKeys()
	{
		JsonElement unbind = Json().GetProperty("unbind");

		Assert.Equal(3, unbind.GetProperty("before").GetInt32());
		Assert.Equal(1, unbind.GetProperty("after").GetInt32());
		Assert.False(unbind.GetProperty("keyPrevented").GetBoolean());
	}
}
