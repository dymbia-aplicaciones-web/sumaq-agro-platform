namespace SumaqAgro.Platform.Subscriptions.Interfaces.Acl;

/// <summary>
///     Facade of the Subscriptions context, used by the other bounded contexts.
/// </summary>
public interface ISubscriptionsContextFacade
{
    /// <summary>
    ///     Fetches the number of plots an agronomist may supervise under their current subscription.
    /// </summary>
    /// <param name="userId">The IAM account of the agronomist.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plot limit, or null when there is no current advisor subscription.</returns>
    Task<int?> FetchCurrentPlotLimit(long userId, CancellationToken cancellationToken);

    /// <summary>
    ///     Opens the transaction that serializes the subscription changes of an account.
    /// </summary>
    /// <param name="userId">The IAM account to lock.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account lock.</returns>
    Task<ISubscriptionAccountLock> LockAccount(long userId, CancellationToken cancellationToken);
}

/// <summary>
///     Lock that serializes the subscription changes of one account.
/// </summary>
public interface ISubscriptionAccountLock : IAsyncDisposable
{
    /// <summary>
    ///     Commits the account update.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task CommitAsync(CancellationToken cancellationToken);
}
