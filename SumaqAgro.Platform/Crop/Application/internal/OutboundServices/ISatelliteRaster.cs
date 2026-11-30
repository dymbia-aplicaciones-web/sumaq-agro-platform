namespace SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;

public interface ISatelliteRaster
{
    Task<IReadOnlyCollection<string>> FindIndices(SatelliteCapture capture, CancellationToken ct);
    Task<byte[]?> ReadTile(SatelliteCapture capture, string index, int zoom, int x, int y, CancellationToken ct);
}

public sealed record SatelliteCapture(string PolygonId, DateTimeOffset CapturedAt, string Source);
