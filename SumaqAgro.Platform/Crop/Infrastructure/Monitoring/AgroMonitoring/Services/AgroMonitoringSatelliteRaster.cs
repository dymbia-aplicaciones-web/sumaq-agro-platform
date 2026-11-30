using SumaqAgro.Platform.Shared.Infrastructure.Monitoring.AgroMonitoring;
using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Caching.Memory;
using SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;

namespace SumaqAgro.Platform.Crop.Infrastructure.Monitoring.AgroMonitoring.Services;

public sealed class AgroMonitoringSatelliteRaster(HttpClient client, IConfiguration configuration, SatelliteRasterSceneCache cache) : ISatelliteRaster
{
    private const int MaxTileSize = 1024 * 1024;
    private const int SearchMarginSeconds = 24 * 60 * 60;
    private static ReadOnlySpan<byte> PngSignature => [137, 80, 78, 71, 13, 10, 26, 10];

    public async Task<IReadOnlyCollection<string>> FindIndices(SatelliteCapture capture, CancellationToken ct) =>
        (await FindPaths(capture, ct)).Keys.ToArray();

    public async Task<byte[]?> ReadTile(SatelliteCapture capture, string index, int zoom, int x, int y, CancellationToken ct)
    {
        if (!(await FindPaths(capture, ct)).TryGetValue(index, out var template)) return null;

        var path = template.Replace("{z}", zoom.ToString(CultureInfo.InvariantCulture))
            .Replace("{x}", x.ToString(CultureInfo.InvariantCulture))
            .Replace("{y}", y.ToString(CultureInfo.InvariantCulture));
        var request = QueryHelpers.AddQueryString(path, "appid", ApiKey());
        if (index == "NDVI") request = QueryHelpers.AddQueryString(request, "paletteid", "1");
        using var response = await client.GetAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();

        if (!string.Equals(response.Content.Headers.ContentType?.MediaType, "image/png", StringComparison.OrdinalIgnoreCase)
            || response.Content.Headers.ContentLength > MaxTileSize)
            throw new HttpRequestException("Invalid satellite tile.");

        using var readTimeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        readTimeout.CancelAfter(client.Timeout);
        await using var stream = await response.Content.ReadAsStreamAsync(readTimeout.Token);
        var buffer = new byte[MaxTileSize + 1];
        var length = await stream.ReadAtLeastAsync(buffer, buffer.Length, false, readTimeout.Token);
        if (length > MaxTileSize || !buffer.AsSpan(0, length).StartsWith(PngSignature))
            throw new HttpRequestException("Invalid satellite tile.");

        return buffer.AsSpan(0, length).ToArray();
    }

    private async Task<Dictionary<string, string>> FindPaths(SatelliteCapture capture, CancellationToken ct)
    {
        if (cache.Entries.TryGetValue(capture, out Dictionary<string, string>? cached) && cached is not null)
            return cached;

        var timestamp = capture.CapturedAt.ToUnixTimeSeconds();
        var path = QueryHelpers.AddQueryString("image/search", new Dictionary<string, string?>
        {
            ["polyid"] = capture.PolygonId,
            ["start"] = (timestamp - SearchMarginSeconds).ToString(CultureInfo.InvariantCulture),
            ["end"] = (timestamp + SearchMarginSeconds).ToString(CultureInfo.InvariantCulture),
            ["appid"] = ApiKey()
        });

        var scenes = await client.GetFromJsonAsync<Scene?[]>(path, ct)
            ?? throw new HttpRequestException("Invalid satellite catalog.");
        var tile = scenes.FirstOrDefault(scene => scene?.Dt == timestamp && scene.Type == capture.Source)?.Tile;
        var paths = new Dictionary<string, string>();
        AddPath(paths, "NDVI", tile?.Ndvi, capture.PolygonId);
        AddPath(paths, "NDWI", tile?.Ndwi, capture.PolygonId);
        cache.Entries.Set(capture, paths, new MemoryCacheEntryOptions
        {
            Size = 1,
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
        });
        return paths;
    }

    private void AddPath(Dictionary<string, string> paths, string index, string? link, string polygonId)
    {
        if (string.IsNullOrWhiteSpace(link)) return;
        if (!Uri.TryCreate(link, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https") ||
            !string.IsNullOrEmpty(uri.UserInfo) ||
            !string.Equals(uri.Host, client.BaseAddress!.Host, StringComparison.OrdinalIgnoreCase))
            throw new HttpRequestException("Invalid satellite tile link.");

        var path = Uri.UnescapeDataString(uri.AbsolutePath);
        const string tilePattern = @"\A/tile/1[.]0/\{z\}/\{x\}/\{y\}/[A-Za-z0-9_-]+/[A-Za-z0-9_-]+\z";
        if (!Regex.IsMatch(path, tilePattern) || !path.EndsWith("/" + polygonId, StringComparison.Ordinal))
            throw new HttpRequestException("Invalid satellite tile link.");

        paths.Add(index, path);
    }

    private string ApiKey() =>
        configuration.GetApiKey() is { Length: > 0 } key
            ? key : throw new HttpRequestException("Satellite provider is not configured.");

    private sealed record Scene(long? Dt, string? Type, Tiles? Tile);
    private sealed record Tiles(string? Ndvi, string? Ndwi);
}

public sealed class SatelliteRasterSceneCache : IDisposable
{
    internal MemoryCache Entries { get; } = new(new MemoryCacheOptions { SizeLimit = 128 });

    public void Dispose() => Entries.Dispose();
}
