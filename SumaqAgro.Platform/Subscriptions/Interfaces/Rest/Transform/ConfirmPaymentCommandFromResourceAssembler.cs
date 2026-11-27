using SumaqAgro.Platform.Subscriptions.Domain.Model.Commands;
using SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Resources;

namespace SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming a <see cref="ConfirmPaymentResource" /> into a
///     <see cref="ConfirmPaymentCommand" />.
/// </summary>
public static class ConfirmPaymentCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the resource to a command.
    /// </summary>
    /// <param name="resource">The resource to convert. Must not be null.</param>
    /// <param name="requestedByUserId">
    ///     The account that confirms from the browser, or null for a provider notification.
    /// </param>
    /// <returns>A new <see cref="ConfirmPaymentCommand" /> instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the resource is null.</exception>
    public static ConfirmPaymentCommand ToCommandFromResource(ConfirmPaymentResource resource,
        long? requestedByUserId)
    {
        ArgumentNullException.ThrowIfNull(resource);
        return new ConfirmPaymentCommand(resource.ProviderPaymentId.Trim(), requestedByUserId);
    }
}
