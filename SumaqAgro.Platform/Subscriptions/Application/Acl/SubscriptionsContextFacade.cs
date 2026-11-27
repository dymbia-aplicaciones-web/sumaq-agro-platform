using SumaqAgro.Platform.Subscriptions.Application.QueryServices;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Entities;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Queries;
using SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Subscriptions.Domain.Repositories;
using SumaqAgro.Platform.Subscriptions.Interfaces.Acl;
namespace SumaqAgro.Platform.Subscriptions.Application.Acl;

public class SubscriptionsContextFacade(ISubscriptionQueryService subscriptions, IPlanQueryService plans,
    ISubscriptionRepository locks, TimeProvider clock) : ISubscriptionsContextFacade
{
    private static readonly TimeZoneInfo BillingZone = TimeZoneInfo.FindSystemTimeZoneById("America/Lima");
    private async Task<Plan?> CurrentPlan(long userId, EPlanCode code, CancellationToken ct)
    {
        var subscription = await subscriptions.Handle(new GetSubscriptionByUserIdQuery(userId), ct);
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(clock.GetUtcNow(), BillingZone).DateTime);
        if (subscription is null || subscription.PlanCode != code || !subscription.Period.Covers(today)) return null;
        return (await plans.Handle(new GetAllPlansQuery(), ct)).SingleOrDefault(p => p.Code == code);
    }
    public async Task<int?> FetchCurrentMemberLimit(long userId, CancellationToken ct) =>
        (await CurrentPlan(userId, EPlanCode.CooperativePro, ct))?.ProducerLimit;
    public async Task<int?> FetchCurrentPlotLimit(long userId, CancellationToken ct) =>
        (await CurrentPlan(userId, EPlanCode.TechnicalAdvisor, ct))?.SupervisedPlotLimit;
    public async Task<int?> FetchCurrentSeedPlotLimit(long userId, CancellationToken ct) =>
        (await CurrentPlan(userId, EPlanCode.Seed, ct))?.RegisteredPlotLimit;
    public async Task<int?> FetchCurrentCooperativePlotLimit(long userId, CancellationToken ct) =>
        (await CurrentPlan(userId, EPlanCode.CooperativePro, ct))?.RegisteredPlotLimit;
    public async Task<ISubscriptionAccountLock> LockAccount(long userId, CancellationToken ct) =>
        new AccountLock(await locks.BeginAccountUpdateAsync(userId, ct));
    private sealed class AccountLock(ISubscriptionTransaction transaction) : ISubscriptionAccountLock
    {
        public Task CommitAsync(CancellationToken ct) => transaction.CommitAsync(ct);
        public ValueTask DisposeAsync() => transaction.DisposeAsync();
    }
}
