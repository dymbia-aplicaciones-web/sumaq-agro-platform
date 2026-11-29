using Cortex.Mediator;
using SumaqAgro.Platform.Farming.Domain.Model.Events;
using SumaqAgro.Platform.Farming.Interfaces.Events;
using SumaqAgro.Platform.Shared.Application.Internal.EventHandlers;

namespace SumaqAgro.Platform.Farming.Application.Internal.EventHandlers;

public sealed class FieldPlotPolygonLinkedEventHandler(IMediator mediator) : IEventHandler<FieldPlotPolygonLinkedEvent>
{
    public Task Handle(FieldPlotPolygonLinkedEvent domainEvent, CancellationToken cancellationToken) =>
        mediator.PublishAsync(
            new FieldPlotPolygonLinkedIntegrationEvent(domainEvent.FieldPlotId, domainEvent.PolygonId),
            cancellationToken);
}
