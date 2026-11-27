using System.ComponentModel.DataAnnotations;

namespace SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Resources;

/// <summary>
///     Demo checkout resource for the REST API.
/// </summary>
/// <param name="PlanCode">The plan to pay.</param>
/// <param name="BillingCycle">The billing cycle to pay.</param>
/// <param name="SimulatedOutcome">The outcome the demo payment should report.</param>
public record CheckoutResource(
    [property: Required, RegularExpression("^(SEED|COOPERATIVE_PRO|TECHNICAL_ADVISOR)$")]
    string PlanCode,
    [property: Required, RegularExpression("^(MONTHLY|ANNUAL)$")]
    string BillingCycle,
    [property: RegularExpression("^(COMPLETED|FAILED)$")]
    string? SimulatedOutcome);
