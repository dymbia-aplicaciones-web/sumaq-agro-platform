namespace SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;
public record ForecastPoint
{
    public ForecastPoint(DateTimeOffset at,double temperatureCelsius,double rainMillimeters)
    {
        if(!double.IsFinite(temperatureCelsius) || temperatureCelsius < -273.15 || !double.IsFinite(rainMillimeters) || rainMillimeters < 0) throw new ArgumentException("Invalid forecast point.");
        At=at; TemperatureCelsius=temperatureCelsius; RainMillimeters=rainMillimeters;
    }
    public DateTimeOffset At { get; }
    public double TemperatureCelsius { get; }
    public double RainMillimeters { get; }
}
