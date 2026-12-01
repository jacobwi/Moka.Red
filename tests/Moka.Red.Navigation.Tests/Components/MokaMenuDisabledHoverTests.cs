using System.Text.RegularExpressions;

namespace Moka.Red.Navigation.Tests.Components;

// The original design takes the hover background away from a disabled item. The new design's hover rule outweighed
// that, so a disabled item lit up under the mouse as if it could be picked.
public sealed partial class MokaMenuDisabledHoverTests
{
	[Fact]
	public void TheNewDesignsHover_LeavesDisabledItemsAlone()
	{
		string css = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Css", "MokaMenu.razor.css"));
		string gate = Comment().Replace(css[css.IndexOf("/* Gate look.", StringComparison.Ordinal)..], " ");

		string[] hovers =
		[
			.. Rule().Matches(gate)
				.Where(rule => rule.Groups[2].Value.Contains("background", StringComparison.Ordinal))
				.SelectMany(rule => rule.Groups[1].Value.Split(','))
				.Select(selector => selector.Trim())
				.Where(selector => ItemHover().IsMatch(selector))
		];

		Assert.NotEmpty(hovers);
		Assert.All(hovers, selector => Assert.Contains("moka-menu-item--disabled", selector, StringComparison.Ordinal));
	}

	[GeneratedRegex(@"/\*.*?\*/", RegexOptions.Singleline)]
	private static partial Regex Comment();

	[GeneratedRegex(@"([^{}]+)\{([^{}]*)\}")]
	private static partial Regex Rule();

	// The item itself hovered, not its row, its toggle or the active item, which the rules name apart.
	[GeneratedRegex(@"\.moka-menu-item:hover")]
	private static partial Regex ItemHover();
}
