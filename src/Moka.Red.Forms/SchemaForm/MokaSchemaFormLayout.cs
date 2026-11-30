namespace Moka.Red.Forms.SchemaForm;

/// <summary>What a <see cref="MokaSchemaForm" /> draws around its fields.</summary>
public enum MokaSchemaFormLayout
{
	/// <summary>
	///     A settings section: a header with the title and lead, the fields in groups, and a Save footer once something
	///     changes, with Put back and a prompt before leaving. The default.
	/// </summary>
	Settings,

	/// <summary>
	///     The fields alone, for a form something else owns, such as a dialog that sends an action's input once. No header,
	///     group title, footer or leave prompt; a refusal shows above the fields. The host's submit calls
	///     <see cref="MokaSchemaForm.SubmitAsync" />.
	/// </summary>
	Fields
}
