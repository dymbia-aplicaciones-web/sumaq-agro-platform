using SumaqAgro.Platform.Subscriptions.Application.QueryServices;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Aggregates;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Queries;
using SumaqAgro.Platform.Subscriptions.Domain.Repositories;

namespace SumaqAgro.Platform.Subscriptions.Application.Internal.QueryServices;

/// <summary>
///     Subscription query service.
/// </summary>
/// <param name="subscriptionRepository">The subscription repository.</param>
public class SubscriptionQueryService(ISubscriptionRepository subscriptionRepository) : ISubscriptionQueryService
{
    /// <inheritdoc />
    public async Task<Subscription?> Handle(GetSubscriptionByUserIdQuery query,
        CancellationToken cancellationToken) =>
        await subscriptionRepository.FindByUserIdAsync(query.UserId, cancellationToken);
}
