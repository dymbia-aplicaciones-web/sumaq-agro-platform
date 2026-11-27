using SumaqAgro.Platform.Shared.Domain.Repositories;
using SumaqAgro.Platform.Farming.Domain.Model.Aggregates;
namespace SumaqAgro.Platform.Farming.Domain.Repositories;
public interface ICropCampaignRepository : IBaseRepository<CropCampaign>
{
    Task<bool> HasActive(long plotId, CancellationToken ct);
    Task<IEnumerable<CropCampaign>> FindByPlot(long plotId, CancellationToken ct);
}
