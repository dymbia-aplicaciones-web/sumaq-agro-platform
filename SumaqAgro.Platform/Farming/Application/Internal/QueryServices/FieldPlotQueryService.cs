using SumaqAgro.Platform.Farming.Domain.Model.Aggregates;
using SumaqAgro.Platform.Farming.Domain.Model.Queries;
using SumaqAgro.Platform.Farming.Domain.Repositories;
using SumaqAgro.Platform.Farming.Application.QueryServices;
namespace SumaqAgro.Platform.Farming.Application.Internal.QueryServices;
public class FieldPlotQueryService(IFieldPlotRepository repository) : IFieldPlotQueryService
{
    public Task<FieldPlot?> Handle(GetFieldPlotByIdQuery q, CancellationToken ct) => repository.FindByIdAsNoTrackingAsync(q.FieldPlotId, ct);
    public Task<IEnumerable<FieldPlot>> Handle(GetFieldPlotsByOwnerQuery q, CancellationToken ct) => repository.FindByOwner(q.OwnerUserId, ct);
    public Task<IEnumerable<FieldPlot>> Handle(GetFieldPlotsByRegionQuery q, CancellationToken ct) => repository.FindByRegion(q.Region, ct);
}
