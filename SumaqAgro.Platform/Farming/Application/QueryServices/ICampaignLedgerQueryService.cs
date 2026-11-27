using SumaqAgro.Platform.Farming.Domain.Model.Aggregates;
using SumaqAgro.Platform.Farming.Domain.Model.Queries;
namespace SumaqAgro.Platform.Farming.Application.QueryServices;
public interface ICampaignLedgerQueryService
{
    Task<CampaignLedger?> Handle(GetCampaignLedgerByIdQuery q, CancellationToken ct);
    Task<CampaignLedger?> Handle(GetCampaignLedgerByCropCampaignIdQuery q, CancellationToken ct);
}
