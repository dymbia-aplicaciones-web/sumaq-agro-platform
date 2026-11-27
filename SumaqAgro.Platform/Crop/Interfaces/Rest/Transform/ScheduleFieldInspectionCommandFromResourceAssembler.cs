using SumaqAgro.Platform.Crop.Domain.Model.Commands;
using SumaqAgro.Platform.Crop.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Crop.Interfaces.Rest.Transform;
public static class ScheduleFieldInspectionCommandFromResourceAssembler
{
    public static ScheduleFieldInspectionCommand ToCommandFromResource(ScheduleFieldInspectionResource r) => new(r.PestReportId,r.AgronomistId,r.ScheduledAt!.Value);
}
