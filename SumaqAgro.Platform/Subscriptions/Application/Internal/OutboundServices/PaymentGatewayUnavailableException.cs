
namespace SumaqAgro.Platform.Subscriptions.Application.Internal.OutboundServices;

/// <summary>
///     Raised when the payment provider is not configured, cannot be reached or rejects the request.
/// </summary>
/// <param name="reason">The reason of the failure, without personal data.</param>
public sealed class PaymentGatewayUnavailableException(string reason) : Exception(reason);
