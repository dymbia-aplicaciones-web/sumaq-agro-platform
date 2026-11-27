using SumaqAgro.Platform.Crop.Domain.Model.Events;
using SumaqAgro.Platform.Crop.Domain.Repositories;
using SumaqAgro.Platform.Shared.Application.Internal.EventHandlers;
namespace SumaqAgro.Platform.Crop.Application.Internal.EventHandlers;
public class FieldInspectionCompletedEventHandler(IPestReportRepository reports,ILogger<FieldInspectionCompletedEventHandler> logger) : IEventHandler<FieldInspectionCompletedEvent>
{
    public async Task Handle(FieldInspectionCompletedEvent e,CancellationToken ct)
    {
        var report=await reports.FindByIdAsync(e.PestReportId,ct);
        if(report?.Status == "PENDING") report.MarkInspected();
        else logger.LogWarning("Inspection {InspectionId} completed without a pending report to synchronize.",e.FieldInspectionId);
    }
}
