namespace SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Resources;

/// <summary>
///     Payment checkout resource for the REST API.
/// </summary>
/// <param name="Reference">The payment reference the provider echoes back.</param>
/// <param name="Amount">The amount to pay.</param>
/// <param name="Currency">The currency of the charge.</param>
/// <param name="CheckoutUrl">The page where the producer pays.</param>
/// <param name="SandboxCheckoutUrl">The test page of the provider, when it has one.</param>
public record PaymentCheckoutResource(
    string Reference,
    decimal Amount,
    string Currency,
    string CheckoutUrl,
    string? SandboxCheckoutUrl);
