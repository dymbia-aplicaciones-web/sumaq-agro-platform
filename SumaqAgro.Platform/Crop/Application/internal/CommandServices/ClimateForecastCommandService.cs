using System.Text.Json;
using SumaqAgro.Platform.Crop.Application.CommandServices;
using SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Crop.Domain.Model;
using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Model.Commands;
using SumaqAgro.Platform.Crop.Domain.Repositories;
using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Shared.Domain.Repositories;
namespace SumaqAgro.Platform.Crop.Application.Internal.CommandServices;
using System.Globalization;
public class ClimateForecastCommandService(IClimateForecastRepository repository,IAgroclimaticAlertCommandService alerts,
    IExternalFarmingService farming,IWeatherForecasting weather,IUnitOfWork uow,TimeProvider clock,ILogger<ClimateForecastCommandService>? logger=null) : IClimateForecastCommandService
{
    private static readonly TimeZoneInfo Zone=TimeZoneInfo.FindSystemTimeZoneById("America/Lima");
    public async Task<Result<ClimateForecast>> Handle(RecordClimateForecastCommand c,CancellationToken ct)
    {
        try { var e=new ClimateForecast(c.Region,c.TemperatureCelsius,c.RainChance,c.ForecastDate,c.Source); await repository.AddAsync(e,ct); await uow.CompleteAsync(ct); return Result<ClimateForecast>.Success(e); }
        catch(ArgumentException) { return CropResults.Fail<ClimateForecast>(CropError.InvalidData); }
    }
    public async Task<Result<IReadOnlyList<ClimateForecast>>> Handle(ImportClimateForecastCommand c,CancellationToken ct)
    {
        if(c.PlotId <= 0 || c.UserId <= 0) return CropResults.Fail<IReadOnlyList<ClimateForecast>>(CropError.InvalidData);
        if(await farming.FetchOwner(c.PlotId,ct) != c.UserId) return CropResults.Fail<IReadOnlyList<ClimateForecast>>(CropError.FieldPlotNotFound);
        var polygon=await farming.FetchPolygon(c.PlotId,ct); var region=await farming.FetchRegion(c.PlotId,ct);
        if(string.IsNullOrWhiteSpace(polygon) || string.IsNullOrWhiteSpace(region)) return CropResults.Fail<IReadOnlyList<ClimateForecast>>(CropError.MonitoringPolygonRequired);
        IReadOnlyList<ForecastPoint> points;
        try { points=await weather.FindForecast(polygon,ct); }
        catch(Exception e) when(e is MonitoringUnavailableException or HttpRequestException or JsonException or ArgumentException || e is OperationCanceledException && !ct.IsCancellationRequested) { return CropResults.Fail<IReadOnlyList<ClimateForecast>>(CropError.ProviderUnavailable); }
        if(points.Count == 0) return CropResults.Fail<IReadOnlyList<ClimateForecast>>(CropError.ClimateForecastNotFound);
        var forecasts=new List<ClimateForecast>();
        foreach(var group in points.GroupBy(p => DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(p.At,Zone).DateTime)).OrderBy(g => g.Key))
        {
            var local=group.Key.ToDateTime(TimeOnly.MinValue); var day=new DateTimeOffset(local,Zone.GetUtcOffset(local)).ToUniversalTime();
            var forecast=new ClimateForecast(region,Round(group.Average(p => p.TemperatureCelsius)),Round(100d*group.Count(p => p.RainMillimeters > 0)/group.Count()),day,"AgroMonitoring");
            await repository.AddAsync(forecast,ct); await uow.CompleteAsync(ct); forecasts.Add(forecast);
        }
        var cold=points.MinBy(p => p.TemperatureCelsius)!; var hot=points.MaxBy(p => p.TemperatureCelsius)!;
        if(cold.TemperatureCelsius <= 0) await Issue(region,cold.TemperatureCelsius <= -3 ? "CRITICAL" : "HIGH","Riesgo de helada",$"Se pronostica una temperatura mínima de {Number(cold.TemperatureCelsius)} °C el {Day(cold)}. Protege los cultivos sensibles al frío.",ct);
        if(hot.TemperatureCelsius >= 30 && points.Sum(p => p.RainMillimeters) < 1) await Issue(region,"HIGH","Riesgo de estrés hídrico",$"Se pronostica una temperatura máxima de {Number(hot.TemperatureCelsius)} °C el {Day(hot)} y menos de 1.0 mm de lluvia en los próximos días. Revisa el riego.",ct);
        return Result<IReadOnlyList<ClimateForecast>>.Success(forecasts);
    }
    private async Task Issue(string region,string severity,string title,string description,CancellationToken ct)
    {
        var result=await alerts.Handle(new IssueAgroclimaticAlertCommand(title,description,severity,region,clock.GetUtcNow(),"AgroMonitoring"),ct);
        if(result.IsFailure) logger?.LogWarning("A derived weather alert could not be issued for region {Region}.",region);
    }
    private static double Round(double x) => Math.Abs(x) < (double)decimal.MaxValue ? (double)Math.Round((decimal)x,1,MidpointRounding.AwayFromZero) : Math.Round(x,1,MidpointRounding.AwayFromZero);
    private static string Number(double x) => Round(x).ToString("0.0",CultureInfo.InvariantCulture);
    private static string Day(ForecastPoint p) => TimeZoneInfo.ConvertTime(p.At,Zone).ToString("dd/MM",CultureInfo.InvariantCulture);
}
