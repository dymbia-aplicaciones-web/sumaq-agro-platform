using SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Subscriptions.Domain.Model.Commands;

/// <summary>
///     Command to start paying a plan in the payment provider checkout.
/// </summary>
/// <param name="UserId">The IAM account that pays.</param>
/// <param name="SelectedPlan">The plan to pay.</param>
/// <param name="BillingCycle">The billing cycle to pay.</param>
public record StartPaymentCheckoutCommand(long UserId, EPlanCode SelectedPlan, EBillingCycle BillingCycle);
