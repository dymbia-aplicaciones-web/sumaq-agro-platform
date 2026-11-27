using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Entities;
using SumaqAgro.Platform.Subscriptions.Domain.Repositories;

namespace SumaqAgro.Platform.Subscriptions.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
///     Represents the payment repository in the SumaqAgro platform.
/// </summary>
/// <param name="context">The <see cref="AppDbContext" /> to use.</param>
public class PaymentRepository(AppDbContext context) : BaseRepository<Payment>(context), IPaymentRepository
{
    /// <inheritdoc />
    public async Task<IEnumerable<Payment>> FindByUserIdAsync(long userId, CancellationToken cancellationToken) =>
        await Context.Set<Payment>()
            .AsNoTracking()
            .Where(payment => payment.UserId == userId)
            .OrderByDescending(payment => payment.AttemptedAt)
            .ThenByDescending(payment => payment.Reference)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<Payment?> FindByReferenceAsync(string reference, CancellationToken cancellationToken) =>
        await Context.Set<Payment>()
            .AsNoTracking()
            .SingleOrDefaultAsync(payment => payment.Reference == reference, cancellationToken);

    public async Task<Payment?> FindByReferenceForUpdateAsync(string reference, CancellationToken cancellationToken)
    {
        if (Context.Database.CurrentTransaction is null)
            throw new InvalidOperationException("A transaction is required to lock a payment.");
        return (await Context.Set<Payment>()
            .FromSqlInterpolated($"SELECT * FROM payments WHERE reference = {reference} FOR UPDATE")
            .ToListAsync(cancellationToken)).SingleOrDefault();
    }
}
