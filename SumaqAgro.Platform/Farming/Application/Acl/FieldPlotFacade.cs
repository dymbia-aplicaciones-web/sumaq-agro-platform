using SumaqAgro.Platform.Farming.Application.QueryServices;
using SumaqAgro.Platform.Farming.Domain.Model.Queries;
using SumaqAgro.Platform.Farming.Interfaces.Acl;

namespace SumaqAgro.Platform.Farming.Application.Acl;

/// <summary>
///     Facade of the Farming context.
/// </summary>
/// <param name="plots">The farming query service.</param>
public class FieldPlotFacade(IFarmingQueryService plots) : IFieldPlotFacade
{
    /// <inheritdoc />
    public async Task<FieldPlotLocation?> FindLocationAsync(long plotId, CancellationToken cancellationToken)
    {
        var plot = await plots.FindPlotAsync(new GetFieldPlotByIdQuery(plotId), cancellationToken);
        return plot is null ? null : new FieldPlotLocation(plot.Name, plot.Region);
    }

    /// <inheritdoc />
    public async Task<FieldPlotMonitoring?> FindMonitoringAsync(long plotId, long ownerUserId,
        CancellationToken cancellationToken)
    {
        var plot = await plots.FindPlotAsync(new GetFieldPlotByIdQuery(plotId), cancellationToken);
        return plot is null || plot.OwnerUserId != ownerUserId
            ? null
            : new FieldPlotMonitoring(plot.AgroMonitoringPolygonId);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyCollection<long>> FetchPlotIdsByOwnerUserId(long ownerUserId,
        CancellationToken cancellationToken)
    {
        var ownedPlots = await plots.ListPlotsAsync(new GetFieldPlotsByOwnerQuery(ownerUserId), cancellationToken);
        return ownedPlots.Select(plot => plot.Id).ToList();
    }
}
