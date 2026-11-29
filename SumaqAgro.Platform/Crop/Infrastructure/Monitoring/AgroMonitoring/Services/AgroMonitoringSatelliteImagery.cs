using System.Net;
using SumaqAgro.Platform.Shared.Infrastructure.Monitoring.AgroMonitoring;
using Microsoft.AspNetCore.WebUtilities;
using SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;

namespace SumaqAgro.Platform.Crop.Infrastructure.Monitoring.AgroMonitoring.Services;

public sealed class AgroMonitoringSatelliteImagery(HttpClient client, IConfiguration configuration) : ISatelliteImagery
{
    public async Task<SatelliteMeasurement?> FindLatestAsync(string polygonId, long start, long end, CancellationToken ct)
    {
        var key = configuration.GetApiKey();
        if (string.IsNullOrWhiteSpace(key)) throw new HttpRequestException("Satellite provider is not configured.");

        var path = QueryHelpers.AddQueryString("image/search", new Dictionary<string, string?>
        {
            ["polyid"] = polygonId, ["start"] = start.ToString(System.Globalization.CultureInfo.InvariantCulture),
            ["end"] = end.ToString(System.Globalization.CultureInfo.InvariantCulture), ["appid"] = key
        });
        var scenes = await client.GetFromJsonAsync<Scene[]>(path, ct) ?? [];
        SatelliteMeasurement? latestPartial=null;
        foreach (var scene in scenes.Where(s => s is not null && s.Dt is not null && s.Dt >= start && s.Dt <= end &&
                     !string.IsNullOrWhiteSpace(s.Type) && s.Cl is not null && s.Stats is not null)
                     .OrderByDescending(HasBothLinks).ThenByDescending(s => s.Dt).ThenBy(s => s.Type, StringComparer.Ordinal))
        {
            // The catalog tells us which scenes can have both indices without downloading their statistics.
            var paired = HasBothLinks(scene);
            if (!paired && latestPartial is not null &&
                (scene.Dt < latestPartial.Timestamp ||
                 (scene.Dt == latestPartial.Timestamp && string.CompareOrdinal(scene.Type, latestPartial.Source) >= 0)))
                break;

            var ndvi = await ReadMeanAsync(scene.Stats!.Ndvi, polygonId, key, ct);
            var ndwi = await ReadMeanAsync(scene.Stats.Ndwi, polygonId, key, ct);
            if (ndvi is not null || ndwi is not null)
            {
                var capture=new SatelliteMeasurement(scene.Dt!.Value,scene.Type!,ndvi,ndwi,scene.Cl!.Value);
                if (!paired || (ndvi is not null && ndwi is not null)) return capture;
                latestPartial ??= capture;
            }
        }
        return latestPartial;
    }

    private static bool HasBothLinks(Scene scene) =>
        !string.IsNullOrWhiteSpace(scene.Stats?.Ndvi) && !string.IsNullOrWhiteSpace(scene.Stats?.Ndwi);

    private async Task<double?> ReadMeanAsync(string? link, string polygonId, string key, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(link)) return null;
        if (!Uri.TryCreate(link, UriKind.Absolute, out var uri) ||
            !string.Equals(uri.Host, client.BaseAddress!.Host, StringComparison.OrdinalIgnoreCase) ||
            !System.Text.RegularExpressions.Regex.IsMatch(uri.AbsolutePath,
                "^/stats/1[.]0/[A-Za-z0-9_-]+/" + System.Text.RegularExpressions.Regex.Escape(polygonId) + "$"))
            throw new HttpRequestException("Invalid satellite statistics link.");

        using var response = await client.GetAsync(QueryHelpers.AddQueryString(uri.AbsolutePath, "appid", key), ct);
        if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.NoContent) return null;
        response.EnsureSuccessStatusCode();
        var stats = await response.Content.ReadFromJsonAsync<Statistics>(cancellationToken: ct);
        return stats?.Mean is >= -1 and <= 1 ? stats.Mean : null;
    }

    private sealed record Scene(long? Dt, string? Type, double? Cl, Links? Stats);
    private sealed record Links(string? Ndvi, string? Ndwi);
    private sealed record Statistics(double? Mean);
}
