using SumaqAgro.Platform.Subscriptions.Domain.Model.Aggregates;
using SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Resources;

namespace SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming a <see cref="Subscription" /> aggregate into a
///     <see cref="SubscriptionResource" />.
/// </summary>
public static class SubscriptionResourceFromEntityAssembler
{
    /// <summary>
    ///     Converts the aggregate to its resource representation.
    /// </summary>
    /// <param name="entity">The aggregate to convert. Must not be null.</param>
    /// <returns>A <see cref="SubscriptionResource" /> representing the provided subscription.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the entity is null.</exception>
    public static SubscriptionResource ToResourceFromEntity(Subscription entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return new SubscriptionResource(entity.Id.Value, entity.PlanCode.ToCode(),
            entity.BillingCycle.ToCycleName(), entity.Status.ToString().ToUpperInvariant(), entity.StartDate,
            entity.EndDate);
    }
}
