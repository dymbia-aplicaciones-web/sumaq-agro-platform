using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Model.Queries;
namespace SumaqAgro.Platform.Crop.Application.QueryServices;
public interface IFieldInspectionQueryService
{
    Task<FieldInspection?> Handle(GetFieldInspectionByIdQuery q,CancellationToken ct);
    Task<IEnumerable<FieldInspection>> Handle(GetFieldInspectionsByPlotIdQuery q,CancellationToken ct);
}
