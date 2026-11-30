using SumaqAgro.Platform.Shared.Infrastructure.Monitoring.AgroMonitoring;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.WebUtilities;
using SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;
namespace SumaqAgro.Platform.Crop.Infrastructure.Monitoring.AgroMonitoring.Services;
public class AgroMonitoringWeatherForecast(HttpClient client,IConfiguration configuration) : IWeatherForecasting
{
    public async Task<IReadOnlyList<ForecastPoint>> FindForecast(string polygonId,CancellationToken ct)
    {
        var key=configuration.GetApiKey();
        if(string.IsNullOrWhiteSpace(key)) throw new MonitoringUnavailableException();
        var path=QueryHelpers.AddQueryString("weather/forecast",new Dictionary<string,string?> { ["polyid"]=polygonId,["appid"]=key });
        var items=await client.GetFromJsonAsync<Item?[]>(path,ct) ?? throw new MonitoringUnavailableException();
        return items.Where(x => x?.Dt is not null && x.Main?.Temp is not null).Select(x => new ForecastPoint(DateTimeOffset.FromUnixTimeSeconds(x!.Dt!.Value),x.Main!.Temp!.Value-273.15,x.Rain?.ThreeHours ?? 0)).OrderBy(x => x.At).ToArray();
    }
    private record Item(long? Dt,Main? Main,Rain? Rain);
    private record Main(double? Temp);
    private record Rain([property: JsonPropertyName("3h")] double? ThreeHours);
}
