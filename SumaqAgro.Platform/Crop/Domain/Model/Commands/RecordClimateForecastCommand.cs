namespace SumaqAgro.Platform.Crop.Domain.Model.Commands;
public record RecordClimateForecastCommand(string Region,double TemperatureCelsius,double RainChance,DateTimeOffset ForecastDate,string Source);
