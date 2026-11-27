
namespace SumaqAgro.Platform.Subscriptions.Application.Internal.OutboundServices;

/// <summary>
///     What the producer pays.
/// </summary>
/// <param name="Reference">The payment reference; the provider sends it back with the payment.</param>
/// <param name="Title">The text shown in the checkout.</param>
/// <param name="Amount">The price of the plan.</param>
/// <param name="Currency">The ISO currency code, for example <c>PEN</c>.</param>
public record CheckoutRequest(string Reference, string Title, decimal Amount, string Currency);
