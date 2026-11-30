using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Farming.Domain.Model.Aggregates;
using SumaqAgro.Platform.Farming.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Farming.Domain.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
namespace SumaqAgro.Platform.Farming.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
public class FieldPlotRepository(AppDbContext context) : BaseRepository<FieldPlot>(context), IFieldPlotRepository
{
    public new Task<FieldPlot?> FindByIdAsync(long id, CancellationToken ct = default) => Context.Set<FieldPlot>().SingleOrDefaultAsync(x => x.Id == new FieldPlotId(id), ct);
    public new Task<FieldPlot?> FindByIdAsNoTrackingAsync(long id, CancellationToken ct = default) => Context.Set<FieldPlot>().AsNoTracking().SingleOrDefaultAsync(x => x.Id == new FieldPlotId(id), ct);
    public Task<bool> ExistsName(long owner, string name, CancellationToken ct) => Context.Set<FieldPlot>().AnyAsync(p => p.OwnerUserId == owner && p.Name == name, ct);
    public Task<int> CountByOwner(long owner, CancellationToken ct) => Context.Set<FieldPlot>().CountAsync(p => p.OwnerUserId == owner, ct);
    public Task<int> CountByCooperative(long id, CancellationToken ct) => Context.Set<FieldPlot>().CountAsync(p => p.CooperativeId == id, ct);
    public async Task<IEnumerable<FieldPlot>> FindByOwner(long owner, CancellationToken ct) => await Context.Set<FieldPlot>().AsNoTracking().Where(p => p.OwnerUserId == owner).OrderBy(p => p.Id).ToListAsync(ct);
    public async Task<IEnumerable<FieldPlot>> FindByRegion(string region, CancellationToken ct) => await Context.Set<FieldPlot>().AsNoTracking().Where(p => p.Region == region).ToListAsync(ct);
}
