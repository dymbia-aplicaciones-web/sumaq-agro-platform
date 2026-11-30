
namespace SumaqAgro.Platform.Subscriptions.Application.Internal.OutboundServices;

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
