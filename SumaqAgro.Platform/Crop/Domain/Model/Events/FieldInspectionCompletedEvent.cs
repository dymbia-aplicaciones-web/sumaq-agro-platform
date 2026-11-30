using SumaqAgro.Platform.Shared.Domain.Model.Events;
namespace SumaqAgro.Platform.Crop.Domain.Model.Events;
public record FieldInspectionCompletedEvent(long FieldInspectionId,long PestReportId,long PlotId,DateTimeOffset CompletedAt) : IEvent;
