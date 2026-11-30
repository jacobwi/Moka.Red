using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Rendering;
using Moka.Red.Feedback.Dialog;
using Moka.Red.Forms.Common;
using Moka.Red.Tests.Shared;

namespace Moka.Red.Feedback.Tests.Components;

// A dialog of fields had its submit button in the footer and its fields in the body, two places no form of the app's
// could span, so the button couldn't submit and Enter in a field did nothing.
public partial class MokaDialogFormTests : BunitContext
{
	private const string DialogModule = "./_content/Moka.Red.Feedback/moka-dialog.js";
	private const string Css = "MokaDialog.razor.css";

	public MokaDialogFormTests()
	{
		JSInterop.Mode = JSRuntimeMode.Loose;
		JSInterop.SetupModule(DialogModule);
	}

	[Fact]
	public void ByDefault_TheDialogHasNoForm()
	{
		IRenderedComponent<MokaDialog> cut = Open(_ => { });

		Assert.Empty(cut.FindAll("form"));
		Assert.Equal("dialog", cut.Find(".moka-dialog-body").ParentElement!.GetAttribute("role"));
		Assert.Equal("dialog", cut.Find(".moka-dialog-actions").ParentElement!.GetAttribute("role"));
	}

	[Fact]
	public void OnSubmit_WrapsTheBodyAndTheActionsInOneForm()
	{
		IRenderedComponent<MokaDialog> cut = Open(p => p.Add(x => x.OnSubmit, () => { }));

		IElement form = cut.Find("form.moka-dialog-form");
		Assert.Equal("dialog", form.ParentElement!.GetAttribute("role"));
		Assert.Equal(["moka-dialog-body", "moka-dialog-actions"], form.Children.Select(child => child.ClassName ?? ""));
		Assert.Null(cut.Find(".moka-dialog-header").Closest("form"));
	}

	[Fact]
	public void SubmittingTheForm_RaisesOnSubmit()
	{
		int submits = 0;
		IRenderedComponent<MokaDialog> cut = Open(p => p.Add(x => x.OnSubmit, () => submits++));

		cut.Find("form.moka-dialog-form").Submit();

		Assert.Equal(1, submits);
		Assert.NotEmpty(cut.FindAll("[role=dialog]"));
	}

	[Fact]
	public void ASubmitWhileBusy_IsIgnored()
	{
		int submits = 0;
		IRenderedComponent<MokaDialog> cut = Open(p => p
			.Add(x => x.OnSubmit, () => submits++)
			.Add(x => x.Busy, true));

		cut.Find("form.moka-dialog-form").Submit();

		Assert.Equal(0, submits);
	}

	[Fact]
	public void AModel_MakesTheFormAnEditFormThatValidates()
	{
		Person person = new();
		List<string> raised = [];
		IRenderedComponent<MokaDialog> cut = Open(p => p
			.Add(x => x.Model, person)
			.Add(x => x.OnValidSubmit, _ => raised.Add("valid"))
			.Add(x => x.OnInvalidSubmit, _ => raised.Add("invalid")), ValidatedBody);

		cut.Find("form.moka-dialog-form").Submit();
		Assert.Equal(["invalid"], raised);
		Assert.Contains("Name is required.", cut.Find(".moka-validation-summary").TextContent, StringComparison.Ordinal);

		person.Name = "Ada";
		cut.Find("form.moka-dialog-form").Submit();
		Assert.Equal(["invalid", "valid"], raised);
	}

	// EditForm's EditContext parameter replaces its context as it is set. Passed as null beside a Model, it made the
	// form build a new context on every render of the dialog, which tore the body down and took the messages with it.
	[Fact]
	public void ARenderOfTheDialog_KeepsTheFormsContextAndItsMessages()
	{
		IRenderedComponent<MokaDialog> cut = Open(p => p
			.Add(x => x.Model, new Person())
			.Add(x => x.OnInvalidSubmit, _ => { }), ValidatedBody);
		EditContext context = cut.FindComponent<EditForm>().Instance.EditContext!;
		DataAnnotationsValidator validator = cut.FindComponent<DataAnnotationsValidator>().Instance;

		cut.Find("form.moka-dialog-form").Submit();
		cut.Render(p => p.Add(x => x.Title, "Rename the file"));

		Assert.Same(context, cut.FindComponent<EditForm>().Instance.EditContext);
		Assert.Same(validator, cut.FindComponent<DataAnnotationsValidator>().Instance);
		Assert.NotEmpty(cut.FindAll(".moka-validation-summary__item"));
	}

	[Fact]
	public void AModelAndAnEditContext_AreRefusedAsTheEditFormRefusesThem()
	{
		Assert.Throws<InvalidOperationException>(() => Open(p => p
			.Add(x => x.Model, new Person())
			.Add(x => x.EditContext, new EditContext(new Person()))
			.Add(x => x.OnValidSubmit, _ => { })));
	}

	[Fact]
	public void AnEditContext_CascadesToTheBody()
	{
		EditContext context = new(new Person());
		EditContext? seen = null;
		IRenderedComponent<MokaDialog> cut = Open(p => p
			.Add(x => x.EditContext, context)
			.Add(x => x.OnValidSubmit, _ => { }), builder =>
		{
			builder.OpenComponent<EditContextProbe>(0);
			builder.AddComponentParameter(1, nameof(EditContextProbe.Seen), (Action<EditContext?>)(c => seen = c));
			builder.CloseComponent();
		});

		Assert.Same(context, seen);
		Assert.Equal("dialog", cut.Find("form.moka-dialog-form").ParentElement!.GetAttribute("role"));
	}

	// With a model, OnSubmit is the EditForm's: it runs whether or not the fields are valid.
	[Fact]
	public void OnSubmitBesideAModel_RunsWhateverTheFieldsSay()
	{
		int submits = 0;
		IRenderedComponent<MokaDialog> cut = Open(p => p
			.Add(x => x.Model, new Person())
			.Add(x => x.OnSubmit, () => submits++), ValidatedBody);

		cut.Find("form.moka-dialog-form").Submit();

		Assert.Equal(1, submits);
	}

	[Fact]
	public void AValidSubmitWhileBusy_IsIgnored()
	{
		int submits = 0;
		IRenderedComponent<MokaDialog> cut = Open(p => p
			.Add(x => x.Model, new Person { Name = "Ada" })
			.Add(x => x.Busy, true)
			.Add(x => x.OnValidSubmit, _ => submits++));

		cut.Find("form.moka-dialog-form").Submit();

		Assert.Equal(0, submits);
	}

	// The EditForm's own rules hold: OnSubmit doesn't go beside OnValidSubmit.
	[Fact]
	public void OnSubmitBesideOnValidSubmit_IsRefusedAsTheEditFormRefusesIt()
	{
		Assert.Throws<InvalidOperationException>(() => Open(p => p
			.Add(x => x.Model, new Person())
			.Add(x => x.OnSubmit, () => { })
			.Add(x => x.OnValidSubmit, _ => { })));
	}

	[Fact]
	public void TheFocusTrap_StillStartsOnAFormDialog()
	{
		BunitJSModuleInterop module = JSInterop.SetupModule(DialogModule);
		module.Setup<int>("trapFocus", _ => true).SetResult(1);

		Open(p => p.Add(x => x.OnSubmit, () => { }));

		Assert.NotEmpty(module.Invocations["trapFocus"]);
	}

	[Fact]
	public void TheForm_DrawsNoBoxOfItsOwn()
	{
		Assert.Equal("contents", ScopedCss.Declarations(Css, ".moka-dialog ::deep > .moka-dialog-form")["display"]);
	}

	// A look rule that names the body or the actions as the box's children has to name them in the form too, or a form
	// dialog loses the look's padding and button styles.
	[Fact]
	public void EveryLookRuleOnTheBodyOrTheActions_ReachesThemInTheFormToo()
	{
		string css = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Css", Css));
		List<string> missing = ChildOfTheBox().Matches(css)
			.Where(match => !css[..match.Index].EndsWith(":where(.moka-dialog-form)) ", StringComparison.Ordinal))
			.Select(match => match.Value)
			.ToList();

		Assert.Empty(missing);
		Assert.Contains(":where(.moka-dialog-form)) > .moka-dialog-actions", css, StringComparison.Ordinal);
	}

	[GeneratedRegex(@"> \.moka-dialog-(body|actions)\b")]
	private static partial Regex ChildOfTheBox();

	// bUnit adds up every ChildContent it is given, so the body is set once, here.
	private IRenderedComponent<MokaDialog> Open(Action<ComponentParameterCollectionBuilder<MokaDialog>> configure,
		RenderFragment? body = null) =>
		Render<MokaDialog>(p =>
		{
			p.Add(x => x.Open, true)
				.Add(x => x.Title, "Rename")
				.Add(x => x.ChildContent, body ?? (builder => builder.AddMarkupContent(0, "<input type=\"text\">")))
				.Add(x => x.Actions, builder => builder.AddMarkupContent(0, "<button type=\"submit\">Save</button>"));
			configure(p);
		});

	private static void ValidatedBody(RenderTreeBuilder builder)
	{
		builder.OpenComponent<DataAnnotationsValidator>(0);
		builder.CloseComponent();
		builder.OpenComponent<MokaValidationSummary>(1);
		builder.CloseComponent();
	}

	private sealed class Person
	{
		[Required(ErrorMessage = "Name is required.")]
		public string? Name { get; set; }
	}

	private sealed class EditContextProbe : ComponentBase
	{
		[CascadingParameter] public EditContext? Context { get; set; }

		[Parameter] public Action<EditContext?>? Seen { get; set; }

		protected override void OnParametersSet() => Seen?.Invoke(Context);
	}
}
