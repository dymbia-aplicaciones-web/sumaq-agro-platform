using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Model.Commands;
using SumaqAgro.Platform.Shared.Application.Model;
namespace SumaqAgro.Platform.Crop.Application.CommandServices;
public interface IFieldInspectionCommandService
{
    Task<Result<FieldInspection>> Handle(ScheduleFieldInspectionCommand c,CancellationToken ct);
    Task<Result<FieldInspection>> Handle(CompleteFieldInspectionCommand c,CancellationToken ct);
}
