using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using SumaqAgro.Platform.Farming.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Farming.Infrastructure.Monitoring.AgroMonitoring.Services;

namespace SharedIam.Verification;

internal static class PolygonMonitoringChecks
{
    public static async Task Run(Action<bool,string> check)
    {
        using var handler = new Handler();
        using var client = new HttpClient(handler) { BaseAddress = new Uri("https://monitoring.example/") };
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?> { ["AgroMonitoring:ApiKey"] = "", ["AGROMONITORING_API_KEY"] = "test-key" }).Build();
        var adapter = new PolygonMonitoring(client,config,NullLogger<PolygonMonitoring>.Instance);
        var id = await adapter.ReplaceAsync("previous","Plot",PlotBoundary.Create(FarmingChecks.Ring),default);
        check(id == "new-polygon" && handler.Methods.SequenceEqual(new[] { "DELETE","POST" }), "AgroMonitoring adapter removes previous polygon before registering replacement");
        using var payload = JsonDocument.Parse(handler.Payload!);
        var geometry = payload.RootElement.GetProperty("geo_json").GetProperty("geometry");
        var ring = geometry.GetProperty("coordinates")[0];
        check(geometry.GetProperty("type").GetString() == "Polygon" && ring.GetArrayLength() == 5 && ring[0][0].GetDouble() < -76,
            "AgroMonitoring sends closed counterclockwise longitude/latitude GeoJSON");
        handler.Fail = true;
        check(await adapter.ReplaceAsync(null,"Plot",PlotBoundary.Create(FarmingChecks.Ring),default) is null,
            "AgroMonitoring provider rejection leaves plot unlinked");
        var disabled = new PolygonMonitoring(client,new ConfigurationBuilder().Build(),NullLogger<PolygonMonitoring>.Instance);
        var calls = handler.Methods.Count;
        check(await disabled.ReplaceAsync(null,"Plot",PlotBoundary.Create(FarmingChecks.Ring),default) is null && handler.Methods.Count == calls,
            "AgroMonitoring without API key performs no external requests");
    }
    private sealed class Handler : HttpMessageHandler
    {
        public readonly List<string> Methods = [];
        public string? Payload;
        public bool Fail;
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken ct)
        {
            Methods.Add(request.Method.Method);
            if (request.Content is not null) Payload = await request.Content.ReadAsStringAsync(ct);
            return new HttpResponseMessage(Fail ? HttpStatusCode.BadRequest : HttpStatusCode.OK)
            { Content = new StringContent("{\"id\":\"new-polygon\"}",Encoding.UTF8,"application/json") };
        }
    }
}
