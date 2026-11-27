using SumaqAgro.Platform.Shared.Domain.Repositories;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Aggregates;

namespace SumaqAgro.Platform.Subscriptions.Domain.Repositories;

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
