using SumaqAgro.Platform.Shared.Domain.Model.Aggregates.Internal;
using SumaqAgro.Platform.Crop.Domain.Model.Events;
using SumaqAgro.Platform.Crop.Domain.Model.ValueObjects;
namespace SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
public class ClimateForecast : AggregateRoot
{
    private ClimateForecast() { }
    public ClimateForecast(string region, double temperatureCelsius, double rainChance, DateTimeOffset forecastDate, string source)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(region); ArgumentException.ThrowIfNullOrWhiteSpace(source);
        if (!double.IsFinite(temperatureCelsius) || temperatureCelsius < -273.15) throw new ArgumentException("Invalid temperature."); _=new Percentage(rainChance);
        Region=region.Trim(); Source=source.Trim(); TemperatureCelsius=temperatureCelsius; RainChance=rainChance; ForecastDate=forecastDate.ToUniversalTime();
        AddDomainEvent(new ClimateForecastRecordedEvent(Region,TemperatureCelsius,new Percentage(RainChance),ForecastDate,Source));
    }

    public long Id { get; private set; }
    public string Region { get; private set; } = "";
    public double TemperatureCelsius { get; private set; }
    public double RainChance { get; private set; }
    public DateTimeOffset ForecastDate { get; private set; }
    public string Source { get; private set; } = "";
}
