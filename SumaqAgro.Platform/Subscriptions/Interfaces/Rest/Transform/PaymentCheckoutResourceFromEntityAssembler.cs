using SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Resources;

namespace SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming a <see cref="PaymentCheckout" /> into a
///     <see cref="PaymentCheckoutResource" />.
/// </summary>
public static class PaymentCheckoutResourceFromEntityAssembler
{
    /// <summary>
    ///     Converts the checkout to its resource representation.
    /// </summary>
    /// <param name="entity">The checkout to convert. Must not be null.</param>
    /// <returns>A <see cref="PaymentCheckoutResource" /> representing the provided checkout.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the entity is null.</exception>
    public static PaymentCheckoutResource ToResourceFromEntity(PaymentCheckout entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return new PaymentCheckoutResource(entity.Reference, entity.Amount, entity.Currency,
            entity.CheckoutUrl.ToString(), entity.SandboxCheckoutUrl?.ToString());
    }
}
