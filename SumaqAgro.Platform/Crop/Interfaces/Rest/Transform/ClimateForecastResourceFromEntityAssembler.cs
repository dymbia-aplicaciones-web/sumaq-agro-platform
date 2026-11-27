using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Crop.Interfaces.Rest.Transform;
public static class ClimateForecastResourceFromEntityAssembler
{
    public static ClimateForecastResource ToResourceFromEntity(ClimateForecast e) => new(e.Id,e.Region,e.TemperatureCelsius,e.RainChance,e.ForecastDate,e.Source);
}
