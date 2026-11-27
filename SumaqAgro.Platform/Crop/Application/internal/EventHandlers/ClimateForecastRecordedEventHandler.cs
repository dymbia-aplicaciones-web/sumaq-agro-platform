using SumaqAgro.Platform.Crop.Domain.Model.Events;
using SumaqAgro.Platform.Shared.Application.Internal.EventHandlers;
namespace SumaqAgro.Platform.Crop.Application.Internal.EventHandlers;
public class ClimateForecastRecordedEventHandler(ILogger<ClimateForecastRecordedEventHandler> logger) : IEventHandler<ClimateForecastRecordedEvent>
{
    public Task Handle(ClimateForecastRecordedEvent e,CancellationToken ct) { logger.LogInformation("ClimateForecastRecorded: {Identifier}",e.Region); return Task.CompletedTask; }
}
