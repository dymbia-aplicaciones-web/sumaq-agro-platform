using SumaqAgro.Platform.Farming.Domain.Model.Aggregates;
using SumaqAgro.Platform.Farming.Domain.Model.Queries;
namespace SumaqAgro.Platform.Farming.Application.QueryServices;
public interface IFieldPlotQueryService
{
    Task<FieldPlot?> Handle(GetFieldPlotByIdQuery q, CancellationToken ct);
    Task<IEnumerable<FieldPlot>> Handle(GetFieldPlotsByOwnerQuery q, CancellationToken ct);
    Task<IEnumerable<FieldPlot>> Handle(GetFieldPlotsByRegionQuery q, CancellationToken ct);
}
