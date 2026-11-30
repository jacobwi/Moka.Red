using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Moka.Red.Core.Enums;
using Moka.Red.Feedback.Wizard;
using Moka.Red.Icons;

namespace Moka.Red.Feedback.Tests.Components;

// The Finish button was always the primary color, so a flow that ends in erasing something couldn't say so on the
// button that does it.
public sealed class MokaWizardFinishTests : BunitContext
{
	public MokaWizardFinishTests() => JSInterop.Mode = JSRuntimeMode.Loose;

	private IRenderedComponent<MokaWizard> OnLastStep(bool rail, bool lastValid, Action<ComponentParameterCollectionBuilder<MokaWizard>> parameters) =>
		Render<MokaWizard>(p =>
		{
			p.Add(x => x.Rail, rail);
			p.Add(x => x.ActiveStep, 1);
			parameters(p);
			p.Add(x => x.ChildContent, (RenderFragment)(builder =>
			{
				Step(builder, 0, "Pick disks", true);
				Step(builder, 10, "Confirm", lastValid);
			}));
		});

	private static void Step(RenderTreeBuilder builder, int sequence, string title, bool valid)
	{
		builder.OpenComponent<MokaWizardStep>(sequence);
		builder.AddComponentParameter(sequence + 1, nameof(MokaWizardStep.Title), title);
		builder.AddComponentParameter(sequence + 2, nameof(MokaWizardStep.IsValid), valid);
		builder.CloseComponent();
	}

	private static IElement Finish(IRenderedComponent<MokaWizard> cut, string text) =>
		cut.FindAll("button").Single(button => button.TextContent.Trim() == text);

	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public void FinishColor_ColorsTheFinishButton(bool rail)
	{
		IRenderedComponent<MokaWizard> cut = OnLastStep(rail, true, p => p
			.Add(x => x.FinishText, "Erase and create")
			.Add(x => x.FinishColor, MokaColor.Error));

		Assert.Contains("moka-btn--error", Finish(cut, "Erase and create").ClassList);
	}

	[Fact]
	public void ByDefault_TheFinishButtonIsPrimary_WithNoIcon()
	{
		IElement finish = Finish(OnLastStep(false, true, _ => { }), "Finish");

		Assert.Contains("moka-btn--primary", finish.ClassList);
		Assert.Empty(finish.QuerySelectorAll("svg"));
	}

	[Fact]
	public void FinishIcon_GoesBeforeTheText()
	{
		IElement finish = Finish(OnLastStep(false, true, p => p.Add(x => x.FinishIcon, MokaIcons.Action.Delete)), "Finish");

		Assert.Single(finish.QuerySelectorAll("svg"));
	}

	[Theory]
	[InlineData(false, MokaSize.Sm)]
	[InlineData(true, MokaSize.Md)]
	public void FinishContent_DrawsTheAppsControl_WithTheButtonsSize(bool rail, MokaSize size)
	{
		MokaWizardFinishContext? seen = null;
		IRenderedComponent<MokaWizard> cut = OnLastStep(rail, false, p => p
			.Add(x => x.FinishText, "Erase and create")
			.Add(x => x.FinishContent, context =>
			{
				seen = context;
				return builder => builder.AddMarkupContent(0, "<span class=\"own-finish\">own</span>");
			}));

		Assert.Single(cut.FindAll(".own-finish"));
		Assert.DoesNotContain(cut.FindAll("button"), button => button.TextContent.Trim() == "Erase and create");
		Assert.NotNull(seen);
		Assert.False(seen.CanFinish);
		Assert.Equal("Erase and create", seen.Text);
		Assert.Equal(size, seen.Size);
	}

	[Fact]
	public async Task FinishContent_FinishesTheWizard_OnlyWhenTheStepIsValid()
	{
		int finished = 0;
		MokaWizardFinishContext? seen = null;
		Action<ComponentParameterCollectionBuilder<MokaWizard>> parameters = p => p
			.Add(x => x.OnFinish, () => finished++)
			.Add(x => x.FinishContent, context =>
			{
				seen = context;
				return _ => { };
			});

		OnLastStep(false, false, parameters);
		await seen!.Finish();
		Assert.Equal(0, finished);

		OnLastStep(false, true, parameters);
		await seen!.Finish();
		Assert.Equal(1, finished);
	}
}
