using SumaqAgro.Platform.Profiles.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Subscriptions.Interfaces.Acl;

namespace SumaqAgro.Platform.Profiles.Application.Internal.OutboundServices;

/// <summary>
///     Implementation of <see cref="IAdvisorPlotQuota" /> on top of the Subscriptions context facade.
/// </summary>
/// <param name="subscriptions">The Subscriptions context facade.</param>
public class AdvisorPlotQuota(ISubscriptionsContextFacade subscriptions) : IAdvisorPlotQuota
{
    /// <inheritdoc />
    public Task<int?> GetCurrentPlotLimitAsync(long userId, CancellationToken ct) =>
        subscriptions.FetchCurrentPlotLimit(userId, ct);

    /// <inheritdoc />
    public async Task<IAdvisorPlotQuotaLock> LockAccountAsync(long userId, CancellationToken ct) =>
        new AccountLock(await subscriptions.LockAccount(userId, ct));

    private sealed class AccountLock(ISubscriptionAccountLock accountLock) : IAdvisorPlotQuotaLock
    {
        public Task CommitAsync(CancellationToken ct) => accountLock.CommitAsync(ct);
        public ValueTask DisposeAsync() => accountLock.DisposeAsync();
    }
}
