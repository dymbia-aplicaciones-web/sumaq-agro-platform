using SumaqAgro.Platform.Subscriptions.Interfaces.Acl;
namespace SumaqAgro.Platform.Profiles.Application.Internal.OutboundServices;
public class CooperativeMemberQuota(ISubscriptionsContextFacade subscriptions, IAdvisorPlotQuota locks) : ICooperativeMemberQuota
{
    public Task<int?> FetchLimit(long userId, CancellationToken ct) => subscriptions.FetchCurrentMemberLimit(userId, ct);
    public Task<IAdvisorPlotQuotaLock> LockAccount(long userId, CancellationToken ct) => locks.LockAccountAsync(userId, ct);
}
