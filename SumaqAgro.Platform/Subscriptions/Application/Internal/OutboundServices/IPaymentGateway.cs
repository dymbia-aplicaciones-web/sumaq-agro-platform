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

    Task<string?> FindApprovedPaymentId(string reference, CancellationToken cancellationToken);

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
