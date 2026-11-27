using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Profiles.Domain.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace SumaqAgro.Platform.Profiles.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
///     Represents the agronomist assignment repository in the SumaqAgro platform.
/// </summary>
/// <param name="context">The <see cref="AppDbContext" /> to use.</param>
public class AgronomistAssignmentRepository(AppDbContext context)
    : BaseRepository<AgronomistAssignment>(context), IAgronomistAssignmentRepository
{
    public async Task<IEnumerable<AgronomistAssignment>> FindByProducerUserIdAsync(long id, CancellationToken ct) =>
        await Context.Set<AgronomistAssignment>().AsNoTracking().AsSplitQuery().Where(a => a.ProducerUserId == id).ToListAsync(ct);

    /// <inheritdoc />
    public async Task<IEnumerable<AgronomistAssignment>> FindByCooperativeIdAsync(long cooperativeId,
        CancellationToken cancellationToken) =>
        await Context.Set<AgronomistAssignment>()
            .AsNoTracking()
            .Where(assignment => assignment.CooperativeId == cooperativeId)
            .OrderBy(assignment => assignment.Id)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IEnumerable<AgronomistAssignment>> FindByPlotIdAsync(long plotId,
        CancellationToken cancellationToken) =>
        await Context.Set<AgronomistAssignment>()
            .AsNoTracking()
            .Where(assignment => assignment.PlotId == plotId)
            .OrderBy(assignment => assignment.Id)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IEnumerable<AgronomistAssignment>> FindByAgronomistUserIdAsync(long agronomistUserId,
        CancellationToken cancellationToken) =>
        await Context.Set<AgronomistAssignment>()
            .AsNoTracking()
            .Where(assignment => assignment.AgronomistUserId == agronomistUserId)
            .OrderBy(assignment => assignment.Id)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IEnumerable<AgronomistAssignment>> FindByPlotIdsAsync(IReadOnlyCollection<long> plotIds,
        CancellationToken cancellationToken) =>
        await Context.Set<AgronomistAssignment>()
            .AsNoTracking()
            .Where(assignment => plotIds.Contains(assignment.PlotId))
            .OrderBy(assignment => assignment.Id)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<AgronomistAssignment?> FindActiveByPlotIdAsync(long plotId,
        CancellationToken cancellationToken) =>
        await Context.Set<AgronomistAssignment>()
            .AsNoTracking()
            .SingleOrDefaultAsync(assignment => assignment.PlotId == plotId && assignment.Active, cancellationToken);

    /// <inheritdoc />
    public async Task<int> CountActiveByAgronomistUserIdAsync(long agronomistUserId,
        CancellationToken cancellationToken) =>
        await Context.Set<AgronomistAssignment>()
            .CountAsync(assignment => assignment.Active && assignment.AgronomistUserId == agronomistUserId,
                cancellationToken);
}
