using SumaqAgro.Platform.Farming.Domain.Model.Events;
using SumaqAgro.Platform.Farming.Domain.Repositories;
using SumaqAgro.Platform.Shared.Application.Internal.EventHandlers;
using SumaqAgro.Platform.Farming.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Shared.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Shared.Domain.Repositories;
namespace SumaqAgro.Platform.Farming.Application.Internal.EventHandlers;
public class PlotBoundaryDelineatedEventHandler(IPolygonMonitoring monitoring, IFieldPlotRepository plots,
    IAfterCommitActions actions, IUnitOfWork uow) : IEventHandler<PlotBoundaryDelineatedEvent>
{
    public Task Handle(PlotBoundaryDelineatedEvent e, CancellationToken ct)
    {
        actions.Enqueue(async token =>
        {
            var id = await monitoring.ReplaceAsync(e.PreviousPolygonId, e.PlotName, e.Boundary, token);
            if (string.IsNullOrWhiteSpace(id)) return;
            var plot = await plots.FindByIdAsync(e.FieldPlotId, token);
            if (plot is null) return;
            plot.LinkPolygon(id); await uow.CompleteAsync(token);
        });
        return Task.CompletedTask;
    }
}
