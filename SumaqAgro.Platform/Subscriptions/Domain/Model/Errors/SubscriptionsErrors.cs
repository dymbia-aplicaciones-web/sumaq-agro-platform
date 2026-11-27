using SumaqAgro.Platform.Shared.Domain.Model.Errors;

namespace SumaqAgro.Platform.Subscriptions.Domain.Model.Errors;

/// <summary>
///     Catalog of domain errors of the Subscriptions bounded context.
/// </summary>
public static class SubscriptionsErrors
{
    public static readonly Error SubscriptionNotFound =
        Error.NotFound("Subscriptions.SubscriptionNotFound", "The specified subscription was not found.");

    public static readonly Error PlanNotFound =
        Error.NotFound("Subscriptions.PlanNotFound", "The specified plan was not found.");

    public static readonly Error PaymentNotFound =
        Error.NotFound("Subscriptions.PaymentNotFound", "The specified payment was not found.");

    public static readonly Error SubscriptionAlreadyCancelled =
        Error.Conflict("Subscriptions.SubscriptionAlreadyCancelled", "The subscription is already cancelled.");

    public static readonly Error PlanNotAvailable =
        Error.Forbidden("Subscriptions.PlanNotAvailable", "The role cannot select this plan.");

    public static readonly Error PlanMismatch =
        Error.Conflict("Subscriptions.PlanMismatch",
            "The selected plan must match the existing subscription.");

    public static readonly Error PaymentGatewayError =
        Error.Failure("Subscriptions.PaymentGatewayError", "The payment provider could not be reached.");

    public static readonly Error InvalidPayment =
        Error.Validation("Subscriptions.InvalidPayment", "The payment data is invalid.");

    public static readonly Error CheckoutFailed =
        Error.Failure("Subscriptions.CheckoutFailed", "The checkout could not be completed.");

    public static readonly Error ChargedAmountMismatch =
        Error.Conflict("Subscriptions.ChargedAmountMismatch", "The charged amount does not match the plan.");
}
