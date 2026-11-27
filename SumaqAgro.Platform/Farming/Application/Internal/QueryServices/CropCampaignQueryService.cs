using SumaqAgro.Platform.Farming.Domain.Model.Aggregates;
using SumaqAgro.Platform.Farming.Domain.Model.Queries;
using SumaqAgro.Platform.Farming.Domain.Repositories;
using SumaqAgro.Platform.Farming.Application.QueryServices;
namespace SumaqAgro.Platform.Farming.Application.Internal.QueryServices;
public class CropCampaignQueryService(ICropCampaignRepository repository) : ICropCampaignQueryService
{
    public Task<CropCampaign?> Handle(GetCropCampaignByIdQuery q, CancellationToken ct) => repository.FindByIdAsNoTrackingAsync(q.CropCampaignId, ct);
    public Task<IEnumerable<CropCampaign>> Handle(GetCropCampaignsByPlotQuery q, CancellationToken ct) => repository.FindByPlot(q.FieldPlotId, ct);
}
