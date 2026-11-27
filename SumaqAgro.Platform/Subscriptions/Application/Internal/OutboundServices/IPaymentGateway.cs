namespace SumaqAgro.Platform.Subscriptions.Application.Internal.OutboundServices;

/// <summary>
///     Outbound port to the payment provider.
/// </summary>
/// <remarks>
///     Subscriptions only knows this contract; the Mercado Pago adapter of the infrastructure implements it.
///     The provider never decides the subscription: the application asks it for the payment and checks it.
/// </remarks>
public interface IPaymentGateway
{
    /// <summary>
    ///     Creates a checkout where the producer pays a plan.
    /// </summary>
    /// <param name="request">What is paid.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The checkout links.</returns>
    /// <exception cref="PaymentGatewayUnavailableException">
    ///     Thrown when the provider is not configured, cannot be reached or rejects the request.
    /// </exception>
    Task<CheckoutSession> CreateCheckout(CheckoutRequest request, CancellationToken cancellationToken);

    /// <summary>
    ///     Reads a payment from the provider.
    /// </summary>
    /// <param name="providerPaymentId">The payment id given by the provider.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payment, or null when the provider does not know it.</returns>
    /// <exception cref="PaymentGatewayUnavailableException">
    ///     Thrown when the provider is not configured or cannot be reached.
    /// </exception>
    Task<ProviderPayment?> FindPayment(string providerPaymentId, CancellationToken cancellationToken);
}

/// <summary>
///     What the producer pays.
/// </summary>
/// <param name="Reference">The payment reference; the provider sends it back with the payment.</param>
/// <param name="Title">The text shown in the checkout.</param>
/// <param name="Amount">The price of the plan.</param>
/// <param name="Currency">The ISO currency code, for example <c>PEN</c>.</param>
public record CheckoutRequest(string Reference, string Title, decimal Amount, string Currency);

/// <summary>
///     The checkout created by the provider.
/// </summary>
/// <param name="ProviderCheckoutId">The checkout id in the provider.</param>
/// <param name="CheckoutUrl">The page where the producer pays.</param>
/// <param name="SandboxCheckoutUrl">The test page of the provider, when it has one.</param>
public record CheckoutSession(string ProviderCheckoutId, Uri CheckoutUrl, Uri? SandboxCheckoutUrl);

/// <summary>
///     A payment as the provider sees it.
/// </summary>
/// <param name="ProviderPaymentId">The payment id in the provider.</param>
/// <param name="Reference">The payment reference of the platform.</param>
/// <param name="Status">The outcome.</param>
/// <param name="Amount">The charged amount.</param>
/// <param name="Currency">The charged currency.</param>
public record ProviderPayment(
    string ProviderPaymentId,
    string? Reference,
    EProviderPaymentStatus Status,
    decimal? Amount,
    string? Currency);

/// <summary>
///     Outcomes the payment provider can report.
/// </summary>
public enum EProviderPaymentStatus
{
    Approved,
    Pending,
    Rejected
}

/// <summary>
///     Raised when the payment provider is not configured, cannot be reached or rejects the request.
/// </summary>
/// <param name="reason">The reason of the failure, without personal data.</param>
public sealed class PaymentGatewayUnavailableException(string reason) : Exception(reason);
