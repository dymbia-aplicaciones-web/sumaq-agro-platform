using SumaqAgro.Platform.Subscriptions.Interfaces.Acl;
namespace SumaqAgro.Platform.Farming.Application.Internal.OutboundServices;
public interface IExternalSubscriptionsService
{
    Task<ISubscriptionAccountLock> LockAccount(long id, CancellationToken ct);
    Task<int?> PlotLimit(long id, bool cooperative, CancellationToken ct);
}
