namespace SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;

/// <summary>
///     States a subscription goes through.
/// </summary>
public enum ESubscriptionStatus
{
    Active,
    Cancelled,
    Expired
}
