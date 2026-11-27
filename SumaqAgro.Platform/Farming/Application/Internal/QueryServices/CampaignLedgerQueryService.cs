using SumaqAgro.Platform.Farming.Domain.Model.Aggregates;
using SumaqAgro.Platform.Farming.Domain.Model.Queries;
using SumaqAgro.Platform.Farming.Domain.Repositories;
using SumaqAgro.Platform.Farming.Application.QueryServices;
namespace SumaqAgro.Platform.Farming.Application.Internal.QueryServices;
public class CampaignLedgerQueryService(ICampaignLedgerRepository repository) : ICampaignLedgerQueryService
{
    public Task<CampaignLedger?> Handle(GetCampaignLedgerByIdQuery q, CancellationToken ct) => repository.FindByIdAsNoTrackingAsync(q.CampaignLedgerId, ct);
    public Task<CampaignLedger?> Handle(GetCampaignLedgerByCropCampaignIdQuery q, CancellationToken ct) => repository.FindByCampaign(q.CropCampaignId, ct);
}
