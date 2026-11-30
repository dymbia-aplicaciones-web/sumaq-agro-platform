using SumaqAgro.Platform.Shared.Domain.Model.Events;
using SumaqAgro.Platform.Crop.Domain.Model.ValueObjects;
namespace SumaqAgro.Platform.Crop.Domain.Model.Events;
public record ClimateForecastRecordedEvent(string Region,double TemperatureCelsius,Percentage RainChance,
    DateTimeOffset ForecastDate,string ForecastSource) : IEvent;
