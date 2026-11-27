namespace SumaqAgro.Platform.Farming.Interfaces.Acl;
public interface IFarmingContextFacade
{
    Task<long?> FetchOwnerUserIdByFieldPlotId(long id,CancellationToken ct);
    Task<bool> ExistsFieldPlotById(long id,CancellationToken ct);
    Task<string> FetchAgroMonitoringPolygonIdByFieldPlotId(long id,CancellationToken ct);
    Task<string> FetchFieldPlotNameById(long id,CancellationToken ct);
    Task<string> FetchFieldPlotRegionById(long id,CancellationToken ct);
    Task<IReadOnlyCollection<long>> FetchOwnerUserIdsByRegion(string region,CancellationToken ct);
}
