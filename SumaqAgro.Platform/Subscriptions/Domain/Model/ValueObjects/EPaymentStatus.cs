namespace SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;

/// <summary>
///     Outcomes a payment attempt can have.
/// </summary>
public enum EPaymentStatus
{
    Pending,
    Completed,
    Rejected
}
