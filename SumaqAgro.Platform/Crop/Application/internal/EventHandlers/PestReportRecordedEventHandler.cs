using SumaqAgro.Platform.Crop.Domain.Model.Events;
using SumaqAgro.Platform.Shared.Application.Internal.EventHandlers;
namespace SumaqAgro.Platform.Crop.Application.Internal.EventHandlers;
public class PestReportRecordedEventHandler(ILogger<PestReportRecordedEventHandler> logger) : IEventHandler<PestReportRecordedEvent>
{
    public Task Handle(PestReportRecordedEvent e,CancellationToken ct) { logger.LogInformation("PestReportRecorded: {Identifier}",e.PestReportId); return Task.CompletedTask; }
}
