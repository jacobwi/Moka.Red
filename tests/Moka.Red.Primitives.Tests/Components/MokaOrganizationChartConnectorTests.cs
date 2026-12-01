using System.Text.RegularExpressions;
using Bunit;
using Microsoft.AspNetCore.Components;
using Moka.Red.Primitives.OrgChart;
using Moka.Red.Tests.Shared;

namespace Moka.Red.Primitives.Tests.Components;

// The bar joining a parent's children divided by --moka-org-child-count and --moka-org-sibling-count, which nothing set,
// so it fell back to 1 and came out 0 px wide: the children hung from nothing. Each child now draws its own piece of the
// bar, which needs no count.
public sealed partial class MokaOrganizationChartConnectorTests : BunitContext
{
	private const string Css = "MokaOrganizationChart.razor.css";

	[Fact]
	public void EveryVariableTheStylesheetReads_IsSetByTheChart()
	{
		MokaOrgNode<string> root = new("CEO", [new MokaOrgNode<string>("CTO"), new MokaOrgNode<string>("CFO")]);
		RenderFragment<string> card = name => builder => builder.AddContent(0, name);
		IRenderedComponent<MokaOrganizationChart<string>> cut = Render<MokaOrganizationChart<string>>(p => p
			.Add(x => x.Root, root)
			.Add(x => x.ItemTemplate, card));

		string style = cut.Find(".moka-org-chart").GetAttribute("style") ?? "";
		string css = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Css", Css));
		string[] unset =
		[
			.. ChartVariable().Matches(css).Select(m => m.Groups[1].Value).Distinct()
				.Where(name => !style.Contains(name + ":", StringComparison.Ordinal))
		];

		Assert.Empty(unset);
	}

	[Theory]
	[InlineData("", "left", "right")]
	[InlineData(".moka-org-chart--left-right ", "top", "bottom")]
	public void EachChild_DrawsItsPieceOfTheBar_FromTheFirstCentreToTheLast(string orientation, string start, string end)
	{
		string child = $"{orientation}.moka-org-node__children > .moka-org-node";
		IReadOnlyDictionary<string, string> piece = ScopedCss.Declarations(Css, $"{child}::after");

		Assert.Equal("calc(var(--moka-org-level-spacing) / -2)", piece.GetValueOrDefault(start));
		Assert.Equal("calc(var(--moka-org-level-spacing) / -2)", piece.GetValueOrDefault(end));
		Assert.Equal("calc(50% - var(--moka-org-connector-width) / 2)",
			ScopedCss.Declarations(Css, $"{child}:first-child::after").GetValueOrDefault(start));
		Assert.Equal("calc(50% - var(--moka-org-connector-width) / 2)",
			ScopedCss.Declarations(Css, $"{child}:last-child::after").GetValueOrDefault(end));
	}

	[GeneratedRegex(@"var\((--moka-org-[\w-]+)")]
	private static partial Regex ChartVariable();
}
