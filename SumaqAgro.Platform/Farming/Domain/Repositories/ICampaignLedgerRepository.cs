using SumaqAgro.Platform.Shared.Domain.Repositories;
using SumaqAgro.Platform.Farming.Domain.Model.Aggregates;
namespace SumaqAgro.Platform.Farming.Domain.Repositories;
public interface ICampaignLedgerRepository : IBaseRepository<CampaignLedger>
{
    Task<CampaignLedger?> FindByCampaign(long campaignId, CancellationToken ct);
}
