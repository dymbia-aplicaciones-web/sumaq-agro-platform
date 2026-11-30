using SumaqAgro.Platform.Subscriptions.Domain.Model.Entities;
using SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Resources;

namespace SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming a <see cref="Payment" /> entity into a
///     <see cref="PaymentResource" />.
/// </summary>
public static class PaymentResourceFromEntityAssembler
{
    /// <summary>
    ///     Converts the entity to its resource representation.
    /// </summary>
    /// <param name="entity">The entity to convert. Must not be null.</param>
    /// <returns>A <see cref="PaymentResource" /> representing the provided payment.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the entity is null.</exception>
    public static PaymentResource ToResourceFromEntity(Payment entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return new PaymentResource(entity.Reference, entity.SubscriptionId, entity.PlanCode.ToCode(),
            entity.BillingCycle.ToCycleName(), entity.Amount, entity.Currency,
            entity.Status.ToString().ToUpperInvariant(), entity.AttemptedAt);
    }
}
