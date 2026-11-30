using Moka.Red.Core.Enums;

namespace Moka.Red.Feedback.Wizard;

/// <summary>What <see cref="MokaWizard.FinishContent" /> draws its own finish control from.</summary>
/// <param name="Finish">Finishes the wizard as its own button does: nothing while the step isn't valid, else <see cref="MokaWizard.OnFinish" />.</param>
/// <param name="CanFinish">Whether the last step is valid, so the control can be disabled while it isn't.</param>
/// <param name="Text">The wizard's <see cref="MokaWizard.FinishText" />.</param>
/// <param name="Size">The size the wizard's own buttons are drawn at here: small in the plain button row, medium in the rail's bar.</param>
public sealed record MokaWizardFinishContext(Func<Task> Finish, bool CanFinish, string Text, MokaSize Size);
