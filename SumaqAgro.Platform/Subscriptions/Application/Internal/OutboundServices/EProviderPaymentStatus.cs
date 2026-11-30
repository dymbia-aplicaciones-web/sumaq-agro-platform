
namespace SumaqAgro.Platform.Subscriptions.Application.Internal.OutboundServices;

/// <summary>
///     Outcomes the payment provider can report.
/// </summary>
public enum EProviderPaymentStatus
{
    Approved,
    Pending,
    Rejected
}
