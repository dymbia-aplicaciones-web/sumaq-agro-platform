using SumaqAgro.Platform.Shared.Domain.Model.Events;
namespace SumaqAgro.Platform.Crop.Domain.Model.Events;
public record PestReportRecordedEvent(long PestReportId,long PlotId,long ReporterId) : IEvent;
