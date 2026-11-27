using SumaqAgro.Platform.Farming.Domain.Model.Aggregates;
using SumaqAgro.Platform.Farming.Domain.Model.Queries;
namespace SumaqAgro.Platform.Farming.Application.QueryServices;
public interface ICropCampaignQueryService
{
    Task<CropCampaign?> Handle(GetCropCampaignByIdQuery q, CancellationToken ct);
    Task<IEnumerable<CropCampaign>> Handle(GetCropCampaignsByPlotQuery q, CancellationToken ct);
}
