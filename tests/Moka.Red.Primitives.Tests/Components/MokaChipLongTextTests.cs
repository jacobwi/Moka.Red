using AngleSharp.Dom;
using Bunit;
using Moka.Red.Primitives.Chip;

namespace Moka.Red.Primitives.Tests.Components;

// A chip with long text grew past its box, since nothing let it shrink, so its text never reached the ellipsis it had.
public class MokaChipLongTextTests : BunitContext
{
	private const string LongText = "A very long chip label that keeps going well past the box it sits in";

	public MokaChipLongTextTests() => JSInterop.Mode = JSRuntimeMode.Loose;

	[Fact]
	public void TheChip_ShrinksToItsBox()
	{
		string css = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Css", "MokaChip.razor.css")).ReplaceLineEndings("\n");
		int start = css.IndexOf(".moka-chip {", StringComparison.Ordinal);
		string rule = css[start..css.IndexOf('}', start)];

		Assert.Contains("min-width: 0;", rule, StringComparison.Ordinal);
		Assert.Contains("max-width: 100%;", rule, StringComparison.Ordinal);
	}

	[Fact]
	public void TextThatMayBeCut_KeepsTheWholeTextAsItsTitle()
	{
		IElement text = Render<MokaChip>(p => p.Add(x => x.Text, LongText)).Find(".moka-chip__text");

		Assert.Equal(LongText, text.GetAttribute("title"));
		Assert.Equal(LongText, text.TextContent);
	}
}
