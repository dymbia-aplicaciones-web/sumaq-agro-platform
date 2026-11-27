using System.ComponentModel.DataAnnotations;

namespace SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Resources;

/// <summary>
///     Start payment checkout resource for the REST API.
/// </summary>
/// <param name="PlanCode">The plan to pay.</param>
/// <param name="BillingCycle">The billing cycle to pay.</param>
public record StartPaymentCheckoutResource(
    [property: Required, RegularExpression("^(SEED|COOPERATIVE_PRO|TECHNICAL_ADVISOR)$")]
    string PlanCode,
    [property: Required, RegularExpression("^(MONTHLY|ANNUAL)$")]
    string BillingCycle);
