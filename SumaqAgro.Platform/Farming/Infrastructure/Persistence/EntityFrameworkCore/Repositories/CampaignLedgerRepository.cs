using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Farming.Domain.Model.Aggregates;
using SumaqAgro.Platform.Farming.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Farming.Domain.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
namespace SumaqAgro.Platform.Farming.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
public class CampaignLedgerRepository(AppDbContext context) : BaseRepository<CampaignLedger>(context), ICampaignLedgerRepository
{
    public new Task<CampaignLedger?> FindByIdAsync(long id, CancellationToken ct = default) => Context.Set<CampaignLedger>().Include(x => x.Entries).SingleOrDefaultAsync(x => x.Id == id, ct);
    public new Task<CampaignLedger?> FindByIdAsNoTrackingAsync(long id, CancellationToken ct = default) => Context.Set<CampaignLedger>().AsNoTracking().Include(x => x.Entries).SingleOrDefaultAsync(x => x.Id == id, ct);
    public Task<CampaignLedger?> FindByCampaign(long campaignId, CancellationToken ct) => Context.Set<CampaignLedger>().Include(l => l.Entries).SingleOrDefaultAsync(l => l.CropCampaignId == new CropCampaignId(campaignId), ct);
}
