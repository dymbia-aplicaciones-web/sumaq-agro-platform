using SumaqAgro.Platform.Crop.Domain.Model.Events;
using SumaqAgro.Platform.Shared.Application.Internal.EventHandlers;
namespace SumaqAgro.Platform.Crop.Application.Internal.EventHandlers;
public class SatelliteObservationRecordedEventHandler(ILogger<SatelliteObservationRecordedEventHandler> logger) : IEventHandler<SatelliteObservationRecordedEvent>
{
    public Task Handle(SatelliteObservationRecordedEvent e,CancellationToken ct) { logger.LogInformation("SatelliteObservationRecorded: {Identifier}",e.PlotId); return Task.CompletedTask; }
}
