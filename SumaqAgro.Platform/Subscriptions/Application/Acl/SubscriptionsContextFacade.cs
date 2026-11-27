using SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Subscriptions.Domain.Repositories;
using SumaqAgro.Platform.Subscriptions.Interfaces.Acl;

namespace SumaqAgro.Platform.Subscriptions.Application.Acl;

/// <summary>
///     Facade of the Subscriptions context.
/// </summary>
/// <param name="subscriptionRepository">The subscription repository.</param>
/// <param name="planRepository">The plan repository.</param>
/// <param name="timeProvider">The time provider.</param>
public class SubscriptionsContextFacade(
    ISubscriptionRepository subscriptionRepository,
    IPlanRepository planRepository,
    TimeProvider timeProvider)
    : ISubscriptionsContextFacade
{
    private static readonly TimeZoneInfo BillingZone = TimeZoneInfo.FindSystemTimeZoneById("America/Lima");

    /// <inheritdoc />
    public async Task<int?> FetchCurrentPlotLimit(long userId, CancellationToken cancellationToken)
    {
        var subscription = await subscriptionRepository.FindByUserIdAsync(userId, cancellationToken);
        if (subscription is not { PlanCode: EPlanCode.TechnicalAdvisor }) return null;

        var today = DateOnly.FromDateTime(
            TimeZoneInfo.ConvertTime(timeProvider.GetUtcNow(), BillingZone).DateTime);
        if (!subscription.Period.Covers(today)) return null;

        var plan = await planRepository.FindByCodeAsync(subscription.PlanCode, cancellationToken);
        return plan?.SupervisedPlotLimit ?? 0;
    }

    /// <inheritdoc />
    public async Task<ISubscriptionAccountLock> LockAccount(long userId, CancellationToken cancellationToken) =>
        new AccountLock(await subscriptionRepository.BeginAccountUpdateAsync(userId, cancellationToken));

    private sealed class AccountLock(ISubscriptionTransaction transaction) : ISubscriptionAccountLock
    {
        public Task CommitAsync(CancellationToken cancellationToken) =>
            transaction.CommitAsync(cancellationToken);

        public ValueTask DisposeAsync() => transaction.DisposeAsync();
    }
}
