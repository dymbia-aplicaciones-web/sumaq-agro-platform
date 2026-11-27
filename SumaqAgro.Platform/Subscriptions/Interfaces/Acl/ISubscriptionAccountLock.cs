
namespace SumaqAgro.Platform.Subscriptions.Interfaces.Acl;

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
