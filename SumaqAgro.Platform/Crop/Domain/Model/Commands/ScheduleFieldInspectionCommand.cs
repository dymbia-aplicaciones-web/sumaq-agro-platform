namespace SumaqAgro.Platform.Crop.Domain.Model.Commands;
public record ScheduleFieldInspectionCommand(long PestReportId,long AgronomistId,DateTimeOffset ScheduledAt);
