using SumaqAgro.Platform.Subscriptions.Domain.Model.Aggregates;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Queries;

namespace SumaqAgro.Platform.Subscriptions.Application.QueryServices;

/// <summary>
///     Represents the subscription query service in the SumaqAgro platform.
/// </summary>
public interface ISubscriptionQueryService
{
    /// <summary>
    ///     Handles the get subscription by user id query.
    /// </summary>
    /// <param name="query">The query to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The <see cref="Subscription" /> if found, otherwise null.</returns>
    Task<Subscription?> Handle(GetSubscriptionByUserIdQuery query, CancellationToken cancellationToken);
}
