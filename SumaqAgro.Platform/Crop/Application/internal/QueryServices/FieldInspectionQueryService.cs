using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Model.Queries;
using SumaqAgro.Platform.Crop.Domain.Repositories;
using SumaqAgro.Platform.Crop.Application.QueryServices;
namespace SumaqAgro.Platform.Crop.Application.Internal.QueryServices;
public class FieldInspectionQueryService(IFieldInspectionRepository repository) : IFieldInspectionQueryService
{
    public Task<FieldInspection?> Handle(GetFieldInspectionByIdQuery q,CancellationToken ct) => repository.FindByIdAsNoTrackingAsync(q.Id,ct);
    public Task<IEnumerable<FieldInspection>> Handle(GetFieldInspectionsByPlotIdQuery q,CancellationToken ct) => repository.FindByPlotId(q.PlotId,ct);
}
