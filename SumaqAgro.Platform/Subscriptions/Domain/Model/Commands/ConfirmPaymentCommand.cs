namespace SumaqAgro.Platform.Subscriptions.Domain.Model.Commands;

/// <summary>
///     Command to apply the outcome of a provider payment.
/// </summary>
/// <remarks>
///     It only carries the provider payment id: the outcome is always read from the provider,
///     never trusted from the browser or the notification.
/// </remarks>
/// <param name="ProviderPaymentId">The payment id given by the provider, digits only.</param>
/// <param name="RequestedByUserId">
///     The account that confirms from the browser, or <c>null</c> for a provider notification.
/// </param>
public record ConfirmPaymentCommand(string ProviderPaymentId, long? RequestedByUserId);
