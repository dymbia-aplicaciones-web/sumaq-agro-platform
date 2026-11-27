namespace SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;
public interface IWeatherForecasting { Task<IReadOnlyList<ForecastPoint>> FindForecast(string polygonId,CancellationToken ct); }
