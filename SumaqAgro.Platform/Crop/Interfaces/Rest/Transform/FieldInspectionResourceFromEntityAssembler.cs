using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Crop.Interfaces.Rest.Transform;
public static class FieldInspectionResourceFromEntityAssembler
{
    public static FieldInspectionResource ToResourceFromEntity(FieldInspection e) => new(e.Id,e.PestReportId,e.PlotId,e.AgronomistId,e.ScheduledAt,e.Status,e.Findings,e.CompletedAt);
}
