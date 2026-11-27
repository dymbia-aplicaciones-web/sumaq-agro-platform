using SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Subscriptions.Domain.Model.Commands;

/// <summary>
///     Command to record a demo payment without reaching the payment provider.
/// </summary>
/// <param name="UserId">The IAM account that pays.</param>
/// <param name="RoleName">The role of the account, which decides the plans it may select.</param>
/// <param name="SelectedPlan">The plan to pay.</param>
/// <param name="BillingCycle">The billing cycle to pay.</param>
/// <param name="SimulatedOutcome">The outcome the demo payment should report.</param>
public record PaymentCommand(
    long UserId,
    string RoleName,
    EPlanCode SelectedPlan,
    EBillingCycle BillingCycle,
    EPaymentStatus SimulatedOutcome);
