
namespace SumaqAgro.Platform.Subscriptions.Application.Internal.OutboundServices;

/// <summary>
///     The checkout created by the provider.
/// </summary>
/// <param name="ProviderCheckoutId">The checkout id in the provider.</param>
/// <param name="CheckoutUrl">The page where the producer pays.</param>
/// <param name="SandboxCheckoutUrl">The test page of the provider, when it has one.</param>
public record CheckoutSession(string ProviderCheckoutId, Uri CheckoutUrl, Uri? SandboxCheckoutUrl);
