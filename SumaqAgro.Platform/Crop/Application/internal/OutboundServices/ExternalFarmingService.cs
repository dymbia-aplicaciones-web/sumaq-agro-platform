using SumaqAgro.Platform.Farming.Interfaces.Acl;
namespace SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;
public class ExternalFarmingService(IFieldPlotFacade farming) : IExternalFarmingService
{
    public Task<long?> FetchOwner(long id,CancellationToken ct) => farming.FetchOwnerUserIdByFieldPlotId(id,ct);
    public Task<string> FetchPolygon(long id,CancellationToken ct) => farming.FetchAgroMonitoringPolygonIdByFieldPlotId(id,ct);
    public Task<string> FetchRegion(long id,CancellationToken ct) => farming.FetchFieldPlotRegionById(id,ct);
    public Task<IReadOnlyCollection<long>> FetchOwnersByRegion(string region,CancellationToken ct) => farming.FetchOwnerUserIdsByRegion(region,ct);
}
