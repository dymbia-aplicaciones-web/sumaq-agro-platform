using SumaqAgro.Platform.Farming.Application.QueryServices;
using SumaqAgro.Platform.Farming.Domain.Model.Queries;
using SumaqAgro.Platform.Farming.Interfaces.Acl;
namespace SumaqAgro.Platform.Farming.Application.Acl;
public class FarmingContextFacade(IFieldPlotQueryService plots) : IFieldPlotFacade
{
    public async Task<long?> FetchOwnerUserIdByFieldPlotId(long id,CancellationToken ct) => (await plots.Handle(new GetFieldPlotByIdQuery(id),ct))?.OwnerUserId;
    public async Task<bool> ExistsFieldPlotById(long id,CancellationToken ct) => await FetchOwnerUserIdByFieldPlotId(id,ct) is > 0;
    public async Task<string> FetchAgroMonitoringPolygonIdByFieldPlotId(long id,CancellationToken ct) => (await plots.Handle(new GetFieldPlotByIdQuery(id),ct))?.AgroMonitoringPolygonId ?? "";
    public async Task<string> FetchFieldPlotNameById(long id,CancellationToken ct) => (await plots.Handle(new GetFieldPlotByIdQuery(id),ct))?.Name ?? "";
    public async Task<string> FetchFieldPlotRegionById(long id,CancellationToken ct) => (await plots.Handle(new GetFieldPlotByIdQuery(id),ct))?.Region ?? "";
    public async Task<IReadOnlyCollection<long>> FetchOwnerUserIdsByRegion(string region,CancellationToken ct) => string.IsNullOrWhiteSpace(region) ? [] : (await plots.Handle(new GetFieldPlotsByRegionQuery(region),ct)).Select(p => p.OwnerUserId).Distinct().ToArray();
    public async Task<FieldPlotLocation?> FindLocationAsync(long plotId,CancellationToken ct)
    {
        var p = await plots.Handle(new GetFieldPlotByIdQuery(plotId),ct); return p is null ? null : new(p.Name,p.Region);
    }
    public async Task<FieldPlotMonitoring?> FindMonitoringAsync(long plotId,long ownerUserId,CancellationToken ct)
    {
        var p = await plots.Handle(new GetFieldPlotByIdQuery(plotId),ct); return p is null || p.OwnerUserId != ownerUserId ? null : new(p.AgroMonitoringPolygonId);
    }
    public async Task<IReadOnlyCollection<long>> FetchPlotIdsByOwnerUserId(long ownerUserId,CancellationToken ct) => (await plots.Handle(new GetFieldPlotsByOwnerQuery(ownerUserId),ct)).Select(p => p.Id.Value).ToArray();
}
