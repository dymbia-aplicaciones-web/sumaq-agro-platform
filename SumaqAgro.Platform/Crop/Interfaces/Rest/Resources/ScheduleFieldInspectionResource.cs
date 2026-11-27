using System.ComponentModel.DataAnnotations;
namespace SumaqAgro.Platform.Crop.Interfaces.Rest.Resources;
public record ScheduleFieldInspectionResource(
    [param: Range(1,long.MaxValue,ErrorMessage="Range")] long PestReportId,
    [param: Range(1,long.MaxValue,ErrorMessage="Range")] long AgronomistId,
    [param: Required(ErrorMessage="Required")] DateTimeOffset? ScheduledAt);
