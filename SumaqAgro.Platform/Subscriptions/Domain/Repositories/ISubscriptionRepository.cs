using SumaqAgro.Platform.Shared.Domain.Repositories;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Aggregates;

namespace SumaqAgro.Platform.Subscriptions.Domain.Repositories;

/// <summary>
///     Represents the subscription repository in the SumaqAgro platform.
/// </summary>
public interface ISubscriptionRepository : IBaseRepository<Subscription>
{
    /// <summary>
    ///     Finds the subscription of an account without change tracking.
    /// </summary>
    /// <param name="userId">The IAM account that owns the subscription.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The <see cref="Subscription" /> if found, otherwise null.</returns>
    Task<Subscription?> FindByUserIdAsync(long userId, CancellationToken cancellationToken);

    /// <summary>
    ///     Finds the subscription of an account for update.
    /// </summary>
    /// <param name="userId">The IAM account that owns the subscription.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked <see cref="Subscription" /> if found, otherwise null.</returns>
    Task<Subscription?> FindTrackedByUserIdAsync(long userId, CancellationToken cancellationToken);

    /// <summary>
    ///     Opens the transaction that serializes the subscription changes of an account.
    /// </summary>
    /// <param name="userId">The IAM account to lock.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account update transaction.</returns>
    Task<ISubscriptionTransaction> BeginAccountUpdateAsync(long userId, CancellationToken cancellationToken);
}

/// <summary>
///     Transaction that serializes the subscription changes of one account.
/// </summary>
public interface ISubscriptionTransaction : IAsyncDisposable
{
    /// <summary>
    ///     Commits the account update.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task CommitAsync(CancellationToken cancellationToken);
}
