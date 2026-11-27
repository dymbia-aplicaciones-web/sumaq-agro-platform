using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Certification.Domain.Model.Aggregates;
using SumaqAgro.Platform.Certification.Domain.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
namespace SumaqAgro.Platform.Certification.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public sealed class HarvestBatchRepository(AppDbContext db) : BaseRepository<HarvestBatch>(db), IHarvestBatchRepository
{
    public Task<bool> ExistsByBatchCode(string code, CancellationToken ct) => Context.Set<HarvestBatch>().AnyAsync(x => x.BatchCode == code, ct);
    public async Task<IEnumerable<HarvestBatch>> FindByCooperativeId(long cooperativeId, CancellationToken ct) => await Context.Set<HarvestBatch>().AsNoTracking().Where(x => x.CooperativeId == cooperativeId).OrderByDescending(x => x.Id).ToListAsync(ct);
    public async Task<IEnumerable<HarvestBatch>> FindByCooperativeIdAndMemberIds(long cooperativeId, IReadOnlyCollection<long> memberIds, CancellationToken ct) => await Context.Set<HarvestBatch>().AsNoTracking().Where(x => x.CooperativeId == cooperativeId && memberIds.Contains(x.MemberId)).OrderByDescending(x => x.Id).ToListAsync(ct);
}
