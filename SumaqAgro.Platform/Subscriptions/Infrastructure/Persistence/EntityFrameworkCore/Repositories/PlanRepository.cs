using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Entities;
using SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Subscriptions.Domain.Repositories;

namespace SumaqAgro.Platform.Subscriptions.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
///     Represents the plan repository in the SumaqAgro platform.
/// </summary>
/// <param name="context">The <see cref="AppDbContext" /> to use.</param>
public class PlanRepository(AppDbContext context) : BaseRepository<Plan>(context), IPlanRepository
{
    /// <inheritdoc />
    public async Task<Plan?> FindByCodeAsync(EPlanCode code, CancellationToken cancellationToken) =>
        await Context.Set<Plan>().FirstOrDefaultAsync(plan => plan.Code == code, cancellationToken);

    /// <inheritdoc />
    public async Task<bool> ExistsByCodeAsync(EPlanCode code, CancellationToken cancellationToken) =>
        await Context.Set<Plan>().AnyAsync(plan => plan.Code == code, cancellationToken);

    /// <inheritdoc />
    public new async Task<IEnumerable<Plan>> ListAsNoTrackingAsync(CancellationToken cancellationToken = default) =>
        await Context.Set<Plan>().AsNoTracking().OrderBy(plan => plan.Code).ToListAsync(cancellationToken);
}
