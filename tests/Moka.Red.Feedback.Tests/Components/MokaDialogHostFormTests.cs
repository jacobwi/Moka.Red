using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.Extensions.DependencyInjection;
using Moka.Red.Feedback.Dialog;
using Moka.Red.Feedback.Extensions;
using Moka.Red.Primitives.Button;

namespace Moka.Red.Feedback.Tests.Components;

// MokaDialogOptions.Form: a service dialog with fields submits by Enter, with the confirm button as the form's submit
// button, and a component's footer buttons share the component's form.
public class MokaDialogHostFormTests : BunitContext
{
	public MokaDialogHostFormTests()
	{
		JSInterop.Mode = JSRuntimeMode.Loose;
		Services.AddMokaFeedback();
	}

	private IMokaDialogService Dialogs => Services.GetRequiredService<IMokaDialogService>();

	[Fact]
	public void ByDefault_AServiceDialogHasNoFormAndItsConfirmButtonIsAButton()
	{
		IRenderedComponent<MokaDialogHost> cut = Render<MokaDialogHost>();
		_ = Dialogs.ConfirmAsync(Field, "Rename");
		cut.WaitForAssertion(() => Assert.NotEmpty(cut.FindAll("[role=dialog]")));

		Assert.Empty(cut.FindAll("form"));
		Assert.All(cut.FindAll(".moka-dialog-actions button"), button => Assert.Equal("button", button.GetAttribute("type")));
	}

	[Fact]
	public async Task AConfirmWithAForm_ConfirmsOnSubmit()
	{
		IRenderedComponent<MokaDialogHost> cut = Render<MokaDialogHost>();
		Task<bool> confirmed = Dialogs.ConfirmAsync(Field, "Rename", options => options.Form = true);
		cut.WaitForAssertion(() => Assert.NotEmpty(cut.FindAll("form.moka-dialog-form")));

		IElement confirm = ConfirmButton(cut);
		Assert.Equal("submit", confirm.GetAttribute("type"));
		Assert.Equal("button", cut.FindAll(".moka-dialog-actions button")[0].GetAttribute("type"));
		Assert.NotNull(confirm.Closest("form.moka-dialog-form"));

		await cut.Find("form.moka-dialog-form").SubmitAsync();

		Assert.True(await confirmed);
	}

	// The submit runs the confirm's work as a click would: busy while it runs, closed once it finishes.
	[Fact]
	public async Task AConfirmWithAForm_RunsItsWorkOnSubmit()
	{
		TaskCompletionSource work = new(TaskCreationOptions.RunContinuationsAsynchronously);
		IRenderedComponent<MokaDialogHost> cut = Render<MokaDialogHost>();
		Task<bool> confirmed = Dialogs.ConfirmAsync(Field, "Rename", options =>
		{
			options.Form = true;
			options.OnConfirmAsync = _ => work.Task;
		});
		cut.WaitForAssertion(() => Assert.NotEmpty(cut.FindAll("form.moka-dialog-form")));

		Task submitted = cut.Find("form.moka-dialog-form").SubmitAsync();
		cut.WaitForAssertion(() => Assert.Equal("true", cut.Find("[role=dialog]").GetAttribute("aria-busy")));
		Assert.False(confirmed.IsCompleted);

		work.SetResult();
		await submitted;
		Assert.True(await confirmed);
	}

	[Fact]
	public async Task ShowWithAForm_ClosesOnSubmit()
	{
		IRenderedComponent<MokaDialogHost> cut = Render<MokaDialogHost>();
		Task shown = Dialogs.ShowAsync("Rename", Field, options => options.Form = true);
		cut.WaitForAssertion(() => Assert.NotEmpty(cut.FindAll("form.moka-dialog-form")));

		Assert.Equal("submit", ConfirmButton(cut).GetAttribute("type"));
		await cut.Find("form.moka-dialog-form").SubmitAsync();

		await shown;
	}

	// Forms can't nest, and a prompt already submits its input by Enter.
	[Fact]
	public void APrompt_KeepsItsOwnFormOnly()
	{
		IRenderedComponent<MokaDialogHost> cut = Render<MokaDialogHost>();
		_ = Dialogs.PromptAsync("Name?", "Rename", null, options => options.Form = true);
		cut.WaitForAssertion(() => Assert.NotEmpty(cut.FindAll("[role=dialog]")));

		Assert.Single(cut.FindAll("form"));
		Assert.Empty(cut.FindAll("form.moka-dialog-form"));
		Assert.Equal("button", ConfirmButton(cut).GetAttribute("type"));
	}

	// A component's submit button does its work in its own click, which Enter raises too, so the dialog's submit
	// only cancels the browser's and leaves the dialog open.
	[Fact]
	public void AComponentDialogWithAForm_PutsItsFooterInTheForm()
	{
		IRenderedComponent<MokaDialogHost> cut = Render<MokaDialogHost>();
		Task<object?> result = Dialogs.ShowComponentAsync<FormComponent>("Rename", configure: options => options.Form = true);
		cut.WaitForAssertion(() => Assert.NotEmpty(cut.FindAll("form.moka-dialog-form button")));

		IElement save = cut.Find("form.moka-dialog-form .moka-dialog-actions button");
		Assert.Equal("submit", save.GetAttribute("type"));
		Assert.NotNull(cut.Find("form.moka-dialog-form .moka-dialog-body input"));

		cut.Find("form.moka-dialog-form").Submit();

		Assert.False(result.IsCompleted);
		Assert.NotEmpty(cut.FindAll("[role=dialog]"));
	}

	private static void Field(RenderTreeBuilder builder) => builder.AddMarkupContent(0, "<input type=\"text\">");

	private static IElement ConfirmButton(IRenderedComponent<MokaDialogHost> cut) =>
		cut.FindAll(".moka-dialog-actions button")[^1];

	private sealed class FormComponent : ComponentBase
	{
		[CascadingParameter] public MokaDialogContext? Dialog { get; set; }

		protected override void BuildRenderTree(RenderTreeBuilder builder)
		{
			builder.AddMarkupContent(0, "<input type=\"text\">");
			builder.OpenComponent<MokaDialogActions>(1);
			builder.AddComponentParameter(2, nameof(MokaDialogActions.ChildContent), (RenderFragment)(actions =>
			{
				actions.OpenComponent<MokaButton>(0);
				actions.AddComponentParameter(1, nameof(MokaButton.Type), "submit");
				actions.AddComponentParameter(2, nameof(MokaButton.OnClick),
					EventCallback.Factory.Create<Microsoft.AspNetCore.Components.Web.MouseEventArgs>(this, () => Dialog?.Close("saved")));
				actions.AddComponentParameter(3, nameof(MokaButton.ChildContent), (RenderFragment)(text => text.AddContent(0, "Save")));
				actions.CloseComponent();
			}));
			builder.CloseComponent();
		}
	}
}
