namespace SumaqAgro.Platform.Subscriptions.Domain.Model;

/// <summary>
///     Enumerates the errors the Subscriptions bounded context can report to the REST layer.
/// </summary>
public enum SubscriptionsError
{
    None,
    PlanMismatch,
    ChargedAmountMismatch,
    InvalidPayment,
    SubscriptionNotFound,
    PlanNotFound,
    PaymentNotFound,
    SubscriptionAlreadyCancelled,
    PlanNotAvailable,
    PaymentGatewayError,
    CheckoutFailed,
    OperationCancelled,
    DatabaseError,
    InternalServerError
}
