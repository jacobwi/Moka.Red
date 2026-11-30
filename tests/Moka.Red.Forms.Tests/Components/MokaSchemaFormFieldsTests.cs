using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components.Routing;
using Moka.Red.Forms.Common;
using Moka.Red.Forms.SchemaForm;
using Moka.Red.Forms.SettingsForm;
using Moka.Red.Tests.Shared;

namespace Moka.Red.Forms.Tests.Components;

// A schema form was always a settings section: its own header with the title, a Save footer once something changed and a
// prompt before leaving. In a dialog that sends an action's input once, the dialog's title showed twice and its submit
// button had nothing to call. The fields layout draws the fields alone, and a host form submits them.
public class MokaSchemaFormFieldsTests : BunitContext
{
	public MokaSchemaFormFieldsTests()
	{
		JSInterop.Mode = JSRuntimeMode.Loose;
		JSInterop.SetupModule(MokaSchemaFormTests.Module).Mode = JSRuntimeMode.Loose;
	}

	[Fact]
	public void TheFieldsLayout_DrawsTheFieldsAlone()
	{
		IRenderedComponent<MokaSchemaForm> cut = Fields();

		IElement root = cut.Find(".moka-schema-form");
		Assert.Equal("cfg", root.Id);
		Assert.Contains("moka-schema-form--fields", root.ClassList);
		Assert.Empty(cut.FindAll(".moka-settings-form"));
		Assert.DoesNotContain(cut.FindAll("h2, h3"), heading => heading.TextContent.Contains("General", StringComparison.Ordinal));
		Assert.NotNull(cut.Find("#cfg-0"));
		Assert.Contains(cut.FindAll("h3"), heading => heading.TextContent.StartsWith("More", StringComparison.Ordinal));
	}

	[Fact]
	public void AnEditInTheFieldsLayout_AddsNoFooterAndNoLeavePrompt()
	{
		IRenderedComponent<MokaSchemaForm> cut = Fields();

		cut.Find("#cfg-0").Input("smtp.example");

		Assert.Empty(cut.FindAll(".moka-settings-form__foot"));
		Assert.Empty(cut.FindComponents<NavigationLock>());
	}

	[Fact]
	public async Task Submit_WithAProblem_SendsNothing_AndSaysWhy()
	{
		IRenderedComponent<MokaSchemaFormTests.SaveHost> host = Host(value: "{}");
		MokaSchemaForm form = host.FindComponent<MokaSchemaForm>().Instance;

		bool sent = await host.InvokeAsync(form.SubmitAsync);

		Assert.False(sent);
		Assert.Empty(host.Instance.Saves);
		Assert.Equal("Host is needed.", host.Find($"[id='{MokaFieldWrapper.HelperIdFor("cfg-0")}']").TextContent.Trim());
		Assert.Equal("alert", host.Find(".moka-schema-form__message").GetAttribute("role"));
		Assert.Equal("Check the field marked above.", host.Find(".moka-schema-form__message").TextContent.Trim());
	}

	[Fact]
	public async Task Submit_WithGoodValues_SendsThemOnce_AndSaysSo()
	{
		IRenderedComponent<MokaSchemaFormTests.SaveHost> host = Host(value: """{ "host": "mail.example.com" }""");
		MokaSchemaForm form = host.FindComponent<MokaSchemaForm>().Instance;

		bool sent = await host.InvokeAsync(form.SubmitAsync);

		Assert.True(sent);
		MokaSchemaFormSave save = Assert.Single(host.Instance.Saves);
		Assert.Equal("mail.example.com", save.Values["host"]!.GetValue<string>());
		Assert.Empty(host.FindAll(".moka-schema-form__message"));
	}

	[Fact]
	public async Task Submit_ThatTheAppRefuses_ReturnsFalse_AndShowsTheRefusalAboveTheFields()
	{
		IRenderedComponent<MokaSchemaFormTests.SaveHost> host = Host(value: """{ "host": "mail.example.com" }""",
			answer: _ => ("The router didn't answer.", null));
		MokaSchemaForm form = host.FindComponent<MokaSchemaForm>().Instance;

		bool sent = await host.InvokeAsync(form.SubmitAsync);

		Assert.False(sent);
		Assert.Contains("The router didn't answer.", host.Find(".moka-schema-form__message").TextContent, StringComparison.Ordinal);
	}

	[Fact]
	public void TheMessage_ReadsTokens() =>
		Assert.Equal("var(--moka-border-width) solid var(--moka-color-error-line)",
			ScopedCss.Declarations("MokaSchemaForm.razor.css", ".moka-schema-form__message")["border"]);

	[Fact]
	public void AGroupWithoutATitle_DrawsNoHeading()
	{
		IRenderedComponent<MokaSettingsGroup> cut = Render<MokaSettingsGroup>(p => p.AddChildContent("<input id=\"a\" />"));

		Assert.Empty(cut.FindAll("h3"));
		Assert.NotNull(cut.Find(".moka-settings-group__fields #a"));
	}

	private IRenderedComponent<MokaSchemaForm> Fields() =>
		Render<MokaSchemaForm>(p => p
			.Add(x => x.Schema, MokaSchemaFormTests.Schema(MokaSchemaFormTests.MailSchema))
			.Add(x => x.Id, "cfg")
			.Add(x => x.Layout, MokaSchemaFormLayout.Fields));

	private IRenderedComponent<MokaSchemaFormTests.SaveHost> Host(string value,
		Func<MokaSchemaFormSave, (string?, IReadOnlyDictionary<string, string>?)>? answer = null) =>
		Render<MokaSchemaFormTests.SaveHost>(p => p
			.Add(x => x.Schema, MokaSchemaFormTests.Schema(MokaSchemaFormTests.MailSchema))
			.Add(x => x.Value, MokaSchemaFormTests.Json(value))
			.Add(x => x.Answer, answer)
			.Add(x => x.Layout, MokaSchemaFormLayout.Fields));
}
