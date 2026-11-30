using SumaqAgro.Platform.Shared.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;

/// <summary>
///     Represents the strongly-typed identifier for a subscription.
/// </summary>
/// <param name="Value">The underlying identifier value.</param>
public readonly record struct SubscriptionId(long Value) : IEntityId<long>
{
    public static implicit operator long(SubscriptionId id) => id.Value;
    public static implicit operator SubscriptionId(long value) => new(value);

    public override string ToString() => Value.ToString();
}
