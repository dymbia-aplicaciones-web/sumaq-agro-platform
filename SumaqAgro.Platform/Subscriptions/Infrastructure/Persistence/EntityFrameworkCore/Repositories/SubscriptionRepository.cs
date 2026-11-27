using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Aggregates;
using SumaqAgro.Platform.Subscriptions.Domain.Repositories;

namespace SumaqAgro.Platform.Subscriptions.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
///     Represents the subscription repository in the SumaqAgro platform.
/// </summary>
/// <param name="context">The <see cref="AppDbContext" /> to use.</param>
public class SubscriptionRepository(AppDbContext context)
    : BaseRepository<Subscription>(context), ISubscriptionRepository
{
    /// <inheritdoc />
    public async Task<Subscription?> FindByUserIdAsync(long userId, CancellationToken cancellationToken) =>
        await Context.Set<Subscription>()
            .AsNoTracking()
            .SingleOrDefaultAsync(subscription => subscription.UserId == userId, cancellationToken);

    /// <inheritdoc />
    public async Task<Subscription?> FindTrackedByUserIdAsync(long userId, CancellationToken cancellationToken) =>
        await Context.Set<Subscription>()
            .SingleOrDefaultAsync(subscription => subscription.UserId == userId, cancellationToken);

    /// <inheritdoc />
    public async Task<ISubscriptionTransaction> BeginAccountUpdateAsync(long userId,
        CancellationToken cancellationToken)
    {
        var transaction = await Context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            // Lock the account even before its first subscription exists
            await Context.Database
                .SqlQuery<long>($"SELECT id FROM users WHERE id = {userId} FOR UPDATE")
                .ToListAsync(cancellationToken);

            return new SubscriptionTransaction(transaction);
        }
        catch
        {
            await transaction.DisposeAsync();
            throw;
        }
    }

    private sealed class SubscriptionTransaction(IDbContextTransaction transaction) : ISubscriptionTransaction
    {
        public Task CommitAsync(CancellationToken cancellationToken) =>
            transaction.CommitAsync(cancellationToken);

        public ValueTask DisposeAsync() => transaction.DisposeAsync();
    }
}
