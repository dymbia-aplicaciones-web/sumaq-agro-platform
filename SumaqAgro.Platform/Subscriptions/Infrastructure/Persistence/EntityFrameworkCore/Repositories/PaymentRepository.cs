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
            .SingleOrDefaultAsync(payment => payment.Reference == reference, cancellationToken);
}
