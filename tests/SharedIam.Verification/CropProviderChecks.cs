using System.Data.Common;
using System.Net;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using SumaqAgro.Platform.Crop.Infrastructure.Monitoring.AgroMonitoring.Services;
using SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Crop.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

namespace SharedIam.Verification;

internal static class CropProviderChecks
{
    public static async Task Run(Action<bool,string> check)
    {
        using var handler=new Handler();
        using var client=new HttpClient(handler) { BaseAddress=new Uri("https://provider.example/agro/1.0/") };
        var config=new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?> { ["AgroMonitoring:ApiKey"] = "", ["AGROMONITORING_API_KEY"] = "test-key" }).Build();
        var imagery=new AgroMonitoringSatelliteImagery(client,config);
        var capture=await imagery.FindLatestAsync("poly",0,300,default);
        check(capture?.Timestamp == 100 && capture.Ndvi is not null && capture.Ndwi is not null,
            "satellite adapter prefers complete older scene over latest partial scene");
        check(handler.Paths.Any(p => p.StartsWith("/stats/1.0/ndwi/poly")), "satellite adapter reads NDWI statistics as well as NDVI");
        check(!handler.Paths.Contains("/stats/1.0/ndvi/poly"),
            "complete scenes are checked before downloading statistics from single-index scenes");
        handler.MissingLatestStatistics = true;
        var callsBeforeMissing = handler.Paths.Count;
        capture = await imagery.FindLatestAsync("poly", 0, 300, default);
        check(handler.Paths.Skip(callsBeforeMissing).Contains("/stats/1.0/ndvi/poly") &&
              capture?.Timestamp == 100 && capture.Ndvi is not null && capture.Ndwi is not null,
            "a missing statistics resource does not abort the search for a complete capture");
        handler.MissingLatestStatistics = false;
        handler.BadLink=true;
        var rejected=false;
        try { await imagery.FindLatestAsync("poly",0,300,default); } catch(HttpRequestException) { rejected=true; }
        check(rejected, "satellite statistics reject links outside configured host");
        handler.BadLink=false;
        using var sceneCache = new SatelliteRasterSceneCache();
        var raster = new AgroMonitoringSatelliteRaster(client, config, sceneCache);
        var savedCapture = new SatelliteCapture("poly", DateTimeOffset.FromUnixTimeSeconds(100), "L8");
        var indices = await raster.FindIndices(savedCapture, default);
        check(indices.SequenceEqual(["NDVI"]) &&
              (await raster.FindIndices(savedCapture with { Source = "S2" }, default)).Count == 0,
            "raster adapter only exposes tiles for the exact timestamp and source");
        var callsBeforeTile = handler.Paths.Count;
        var tile = await raster.ReadTile(savedCapture, "NDVI", 0, 0, 0, default);
        check(tile is { Length: 8 } && handler.Paths.Count == callsBeforeTile + 1 && handler.Paths.Contains("/tile/1.0/0/0/0/ndvi/poly"),
            "raster adapter returns the PNG from the provider");
        var weather=new AgroMonitoringWeatherForecast(client,config);
        var points=await weather.FindForecast("poly",default);
        check(points.Count == 2 && points[0].At.ToUnixTimeSeconds() == 100 && points[0].TemperatureCelsius == 0 && points[0].RainMillimeters == 1.5,
            "weather adapter converts Kelvin and 3h rainfall and sorts points");
        check(points[1].RainMillimeters == 0, "weather adapter treats omitted rain as zero");
        var disabled=new AgroMonitoringWeatherForecast(client,new ConfigurationBuilder().Build());
        var calls=handler.Paths.Count;
        rejected=false;
        try { await disabled.FindForecast("poly",default); } catch(MonitoringUnavailableException) { rejected=true; }
        check(rejected && handler.Paths.Count == calls, "weather adapter without API key performs no HTTP request");

        var commandProbe = new CaptureUpdateCommand();
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
            .UseMySQL("Server=127.0.0.1;Database=verification_only;User=unused;Password=unused")
            .AddInterceptors(new SuppressConnection(), commandProbe).Options);
        try { await new SatelliteObservationRepository(db).FillMissingIndices(1, 0.5, 0, default); }
        catch (StopBeforeExecuting) { }
        check(commandProbe.Sql.Contains("UPDATE", StringComparison.OrdinalIgnoreCase) &&
              commandProbe.Sql.Split("COALESCE", StringSplitOptions.None).Length == 3,
            "MySQL translates missing-index repair into one atomic update without overwriting measured values");
    }

    private sealed class SuppressConnection : DbConnectionInterceptor
    {
        public override ValueTask<InterceptionResult> ConnectionOpeningAsync(DbConnection connection,
            ConnectionEventData eventData, InterceptionResult result, CancellationToken cancellationToken = default) =>
            ValueTask.FromResult(InterceptionResult.Suppress());
    }

    private sealed class StopBeforeExecuting : Exception;

    private sealed class CaptureUpdateCommand : DbCommandInterceptor
    {
        public string Sql { get; private set; } = "";

        public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(DbCommand command,
            CommandEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            Sql = command.CommandText;
            throw new StopBeforeExecuting();
        }
    }
    private sealed class Handler : HttpMessageHandler
    {
        public bool BadLink;
        public bool MissingLatestStatistics;
        public readonly List<string> Paths=[];
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken ct)
        {
            var path=request.RequestUri!.AbsolutePath; Paths.Add(path);
            if (MissingLatestStatistics && path == "/stats/1.0/ndvi/poly")
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
            string body;
            if(path.EndsWith("image/search")) body=BadLink
                ? """[{"dt":200,"type":"S2","cl":2,"stats":{"ndvi":"https://evil.example/stats/1.0/ndvi/poly"}}]"""
                : MissingLatestStatistics
                ? """[{"dt":200,"type":"S2","cl":2,"stats":{"ndvi":"https://provider.example/stats/1.0/ndvi/poly","ndwi":"https://provider.example/stats/1.0/ndwi/poly"}},{"dt":100,"type":"L8","cl":2,"stats":{"ndvi":"https://provider.example/stats/1.0/ndvi2/poly","ndwi":"https://provider.example/stats/1.0/ndwi/poly"}}]"""
                : """[{"dt":200,"type":"S2","cl":2,"stats":{"ndvi":"https://provider.example/stats/1.0/ndvi/poly"}},{"dt":100,"type":"L8","cl":2,"tile":{"ndvi":"https://provider.example/tile/1.0/{z}/{x}/{y}/ndvi/poly"},"stats":{"ndvi":"https://provider.example/stats/1.0/ndvi2/poly","ndwi":"https://provider.example/stats/1.0/ndwi/poly"}}]""";
            else if (path.StartsWith("/tile/"))
            {
                var tile = new ByteArrayContent([137, 80, 78, 71, 13, 10, 26, 10]);
                tile.Headers.ContentType = new("image/png");
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = tile });
            }
            else if(path.EndsWith("weather/forecast")) body="""[{"dt":200,"main":{"temp":303.15}},{"dt":100,"main":{"temp":273.15},"rain":{"3h":1.5}},null,{"dt":300}]""";
            else body="""{"mean":0.4}""";
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content=new StringContent(body,Encoding.UTF8,"application/json") });
        }
    }
}
