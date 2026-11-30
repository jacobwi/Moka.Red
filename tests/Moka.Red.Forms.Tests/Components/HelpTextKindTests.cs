using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Moka.Red.Core.Enums;
using Moka.Red.Forms.IpAddressInput;
using Moka.Red.Forms.MacAddressInput;
using Moka.Red.Forms.OtpInput;
using Moka.Red.Forms.PinInput;
using Moka.Red.Forms.RadioGroup;
using Moka.Red.Forms.SchemaForm;
using Moka.Red.Forms.SignaturePad;

namespace Moka.Red.Forms.Tests.Components;

// A theme with descriptions turned off hid a page's lead and a settings group's help, but every field's helper text,
// a radio's hint and a schema setting's description stayed, though most of them say what the thing is for.
public class HelpTextKindTests : BunitContext
{
	private const string Help = "Sent to your phone.";

	private static readonly RenderFragment Items = builder =>
	{
		builder.OpenComponent<MokaRadioItem<string>>(0);
		builder.AddAttribute(1, "Value", "a");
		builder.AddAttribute(2, "Label", "Automatic");
		builder.AddAttribute(3, "Hint", "Picks one for you");
		builder.AddAttribute(4, "HintKind", MokaTextKind.Help);
		builder.CloseComponent();
		builder.OpenComponent<MokaRadioItem<string>>(5);
		builder.AddAttribute(6, "Value", "b");
		builder.AddAttribute(7, "Label", "Manual");
		builder.AddAttribute(8, "Hint", "13:05");
		builder.CloseComponent();
	};

	public HelpTextKindTests()
	{
		JSInterop.Mode = JSRuntimeMode.Loose;
		JSInterop.SetupModule(MokaSchemaFormTests.Module).Mode = JSRuntimeMode.Loose;
	}

	public static TheoryData<string> BoxedInputs => ["otp", "pin", "ip", "mac"];

	[Theory]
	[MemberData(nameof(BoxedInputs))]
	public void TheBoxedInputs_HelperTextThatIsHelp_CarriesTheClass(string name)
	{
		IElement line = Line(name, MokaTextKind.Help, error: null);

		Assert.Contains("moka-about", line.ClassList);
	}

	[Theory]
	[MemberData(nameof(BoxedInputs))]
	public void TheBoxedInputs_ShowHelperTextByDefault_AndAnErrorAlways(string name)
	{
		Assert.DoesNotContain("moka-about", Line(name, MokaTextKind.Fact, error: null).ClassList);

		IElement error = Line(name, MokaTextKind.Help, error: "Too short.");
		Assert.Equal("Too short.", error.TextContent.Trim());
		Assert.DoesNotContain("moka-about", error.ClassList);
	}

	[Fact]
	public void TheSignaturePad_HelperTextThatIsHelp_CarriesTheClass()
	{
		IRenderedComponent<MokaSignaturePad> help = Render<MokaSignaturePad>(p => p
			.Add(x => x.HelperText, Help)
			.Add(x => x.HelperKind, MokaTextKind.Help));
		IRenderedComponent<MokaSignaturePad> fact = Render<MokaSignaturePad>(p => p.Add(x => x.HelperText, Help));

		Assert.Equal(["moka-signature-pad__helper", "moka-about"], help.Find(".moka-signature-pad__helper").ClassList);
		Assert.Equal(["moka-signature-pad__helper"], fact.Find(".moka-signature-pad__helper").ClassList);
	}

	[Fact]
	public void ARadioHintThatIsHelp_CarriesTheClass_OnAPlainRadioAndACard()
	{
		foreach (bool cards in new[] { false, true })
		{
			IRenderedComponent<MokaRadioGroup<string>> cut = Render<MokaRadioGroup<string>>(p => p
				.Add(x => x.Cards, cards)
				.Add(x => x.ChildContent, Items));

			IElement[] hints = [.. cut.FindAll(".moka-radio-item__hint")];
			Assert.Equal(2, hints.Length);
			Assert.Contains("moka-about", hints[0].ClassList);
			Assert.DoesNotContain("moka-about", hints[1].ClassList);
		}
	}

	// JSON Schema's description says what a setting is for, as the schema's own description does, which the form's lead
	// already hid.
	[Fact]
	public void ASchemaSettingsDescription_IsHelp_UnlessThePropertyOrTheFormSaysOtherwise()
	{
		const string json = """
			{
				"type": "object",
				"properties": {
					"host": { "type": "string", "title": "Host", "description": "Where reports are sent from." },
					"wipe": { "type": "boolean", "title": "Wipe", "description": "This can't be undone.", "x-always-show-description": true },
					"port": { "type": "integer", "title": "Port" }
				}
			}
			""";
		MokaFormSchema schema = MokaSchemaFormTests.Schema(json);
		Assert.True(schema.Field("wipe")!.AlwaysShowDescription);
		Assert.False(schema.Field("host")!.AlwaysShowDescription);

		IRenderedComponent<MokaSchemaForm> help = Render<MokaSchemaForm>(p => p.Add(x => x.Schema, schema).Add(x => x.Id, "cfg"));
		Assert.Contains("moka-about", help.Find("#cfg-0-help").ClassList);
		Assert.DoesNotContain("moka-about", help.Find("#cfg-1-help").ClassList);

		IRenderedComponent<MokaSchemaForm> fact = Render<MokaSchemaForm>(p => p
			.Add(x => x.Schema, schema)
			.Add(x => x.Id, "cfg")
			.Add(x => x.DescriptionKind, MokaTextKind.Fact));
		Assert.DoesNotContain("moka-about", fact.Find("#cfg-0-help").ClassList);
	}

	[Fact]
	public void ASecretWithNoDescription_KeepsItsHintShowing()
	{
		MokaFormSchema schema = MokaSchemaFormTests.Schema("""
			{ "type": "object", "properties": { "key": { "type": "string", "title": "Key", "writeOnly": true } } }
			""");

		IRenderedComponent<MokaSchemaForm> cut = Render<MokaSchemaForm>(p => p.Add(x => x.Schema, schema).Add(x => x.Id, "cfg"));

		Assert.DoesNotContain("moka-about", cut.Find(".moka-field-helper").ClassList);
	}

	[Fact]
	public void ABadAlwaysShowDescription_IsAProblem()
	{
		MokaSchemaParseResult result = MokaFormSchema.Parse("""
			{ "type": "object", "properties": { "a": { "type": "string", "x-always-show-description": "yes" } } }
			""");

		Assert.Null(result.Schema);
		Assert.Contains(result.Problems, problem => problem.Contains(MokaFormSchema.AlwaysShowDescriptionKeyword, StringComparison.Ordinal));
	}

	private IElement Line(string name, MokaTextKind kind, string? error) => name switch
	{
		"otp" => Render<MokaOtpInput>(p => p.Add(x => x.HelperText, Help).Add(x => x.HelperKind, kind).Add(x => x.ErrorText, error))
			.Find(".moka-otp-helper"),
		"pin" => Render<MokaPinInput>(p => p.Add(x => x.HelperText, Help).Add(x => x.HelperKind, kind).Add(x => x.ErrorText, error))
			.Find(".moka-pin-helper"),
		"ip" => Render<MokaIpAddressInput>(p => p.Add(x => x.HelperText, Help).Add(x => x.HelperKind, kind).Add(x => x.ErrorText, error))
			.Find(".moka-ip-helper"),
		_ => Render<MokaMacAddressInput>(p => p.Add(x => x.HelperText, Help).Add(x => x.HelperKind, kind).Add(x => x.ErrorText, error))
			.Find(".moka-mac-helper")
	};
}
