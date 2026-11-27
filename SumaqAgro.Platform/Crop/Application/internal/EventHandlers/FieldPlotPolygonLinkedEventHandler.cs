using SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Farming.Domain.Model.Events;
using SumaqAgro.Platform.Shared.Application.Internal.EventHandlers;
using SumaqAgro.Platform.Shared.Application.Internal.OutboundServices;
namespace SumaqAgro.Platform.Crop.Application.Internal.EventHandlers;
public class FieldPlotPolygonLinkedEventHandler(ISatelliteImportQueue jobs,IAfterCommitActions actions) : IEventHandler<FieldPlotPolygonLinkedEvent>
{
    public Task Handle(FieldPlotPolygonLinkedEvent e,CancellationToken ct)
    {
        actions.Enqueue(_ => { jobs.Enqueue(new SatelliteImportJob(e.FieldPlotId,e.PolygonId)); return Task.CompletedTask; });
        return Task.CompletedTask;
    }
}
