namespace SumaqAgro.Platform.Profiles.Application.Internal.OutboundServices;
public interface ICooperativeMemberQuota
{
    Task<int?> FetchLimit(long userId, CancellationToken ct);
    Task<IAdvisorPlotQuotaLock> LockAccount(long userId, CancellationToken ct);
}
