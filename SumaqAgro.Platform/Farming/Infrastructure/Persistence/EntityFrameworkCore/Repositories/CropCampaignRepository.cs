using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Farming.Domain.Model.Aggregates;
using SumaqAgro.Platform.Farming.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Farming.Domain.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
namespace SumaqAgro.Platform.Farming.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
public class CropCampaignRepository(AppDbContext context) : BaseRepository<CropCampaign>(context), ICropCampaignRepository
{
    public new Task<CropCampaign?> FindByIdAsync(long id, CancellationToken ct = default) => Context.Set<CropCampaign>().SingleOrDefaultAsync(x => x.Id == new CropCampaignId(id), ct);
    public new Task<CropCampaign?> FindByIdAsNoTrackingAsync(long id, CancellationToken ct = default) => Context.Set<CropCampaign>().AsNoTracking().SingleOrDefaultAsync(x => x.Id == new CropCampaignId(id), ct);
    public Task<bool> HasActive(long plotId, CancellationToken ct) => Context.Set<CropCampaign>().AnyAsync(c => c.FieldPlotId == new FieldPlotId(plotId) && c.Status == "IN_PROGRESS", ct);
    public async Task<IEnumerable<CropCampaign>> FindByPlot(long plotId, CancellationToken ct) => await Context.Set<CropCampaign>().AsNoTracking().Where(c => c.FieldPlotId == new FieldPlotId(plotId)).OrderBy(c => c.Id).ToListAsync(ct);
}
