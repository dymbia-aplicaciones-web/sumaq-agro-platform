using SumaqAgro.Platform.Subscriptions.Interfaces.Acl;
namespace SumaqAgro.Platform.Farming.Application.Internal.OutboundServices;
public class ExternalSubscriptionsService(ISubscriptionsContextFacade subscriptions) : IExternalSubscriptionsService
{
    public Task<ISubscriptionAccountLock> LockAccount(long id, CancellationToken ct) => subscriptions.LockAccount(id, ct);
    public Task<int?> PlotLimit(long id, bool cooperative, CancellationToken ct) => cooperative ? subscriptions.FetchCurrentCooperativePlotLimit(id, ct) : subscriptions.FetchCurrentSeedPlotLimit(id, ct);
}
