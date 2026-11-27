namespace SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;

/// <summary>
///     Checkout started in the payment provider so a producer can pay a plan.
/// </summary>
/// <param name="Reference">The payment reference the provider echoes back.</param>
/// <param name="Amount">The amount to pay.</param>
/// <param name="Currency">The currency of the charge.</param>
/// <param name="CheckoutUrl">The page where the producer pays.</param>
/// <param name="SandboxCheckoutUrl">The test page of the provider, when it has one.</param>
public record PaymentCheckout(
    string Reference,
    decimal Amount,
    string Currency,
    Uri CheckoutUrl,
    Uri? SandboxCheckoutUrl);
