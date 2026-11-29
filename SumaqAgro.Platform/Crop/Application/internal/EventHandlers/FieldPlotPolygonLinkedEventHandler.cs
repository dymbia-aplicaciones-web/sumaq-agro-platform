using Cortex.Mediator.Notifications;
using SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Farming.Interfaces.Events;
using SumaqAgro.Platform.Shared.Application.Internal.OutboundServices;

namespace SumaqAgro.Platform.Crop.Application.Internal.EventHandlers;

public class FieldPlotPolygonLinkedEventHandler(ISatelliteImportQueue jobs, IAfterCommitActions actions)
    : INotificationHandler<FieldPlotPolygonLinkedIntegrationEvent>
{
    public Task Handle(FieldPlotPolygonLinkedIntegrationEvent integrationEvent, CancellationToken cancellationToken)
    {
        actions.Enqueue(_ =>
        {
            jobs.Enqueue(new SatelliteImportJob(integrationEvent.FieldPlotId, integrationEvent.PolygonId));
            return Task.CompletedTask;
        });
        return Task.CompletedTask;
    }
}
