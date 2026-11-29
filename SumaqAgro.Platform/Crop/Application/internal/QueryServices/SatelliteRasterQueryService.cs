using SumaqAgro.Platform.Crop.Application.Internal.CommandServices;
using SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Crop.Application.QueryServices;
using SumaqAgro.Platform.Crop.Domain.Model;
using SumaqAgro.Platform.Crop.Domain.Model.Queries;
using SumaqAgro.Platform.Crop.Domain.Repositories;
using SumaqAgro.Platform.Shared.Application.Model;

namespace SumaqAgro.Platform.Crop.Application.Internal.QueryServices;

public sealed class SatelliteRasterQueryService(
    ISatelliteObservationRepository observations, IExternalFarmingService farming,
    IProducerPlotAccess access, ISatelliteRaster raster) : ISatelliteRasterQueryService
{
    public Task<Result<SatelliteRasterMetadata>> Handle(GetSatelliteImageryQuery query, CancellationToken ct) =>
        Read(query, async capture => new SatelliteRasterMetadata(query.ObservationId, query.PlotId,
            capture.CapturedAt, capture.Source, await raster.FindIndices(capture, ct)), ct);

    public Task<Result<byte[]>> Handle(GetSatelliteTileQuery query, CancellationToken ct)
    {
        if (query.Index is not ("NDVI" or "NDWI") || query.Zoom is < 0 or > 22 ||
            query.X < 0 || query.Y < 0 || query.X >= (1 << query.Zoom) || query.Y >= (1 << query.Zoom))
            return Task.FromResult(CropResults.Fail<byte[]>(CropError.InvalidData));

        return Read(query.Capture,
            capture => raster.ReadTile(capture, query.Index, query.Zoom, query.X, query.Y, ct), ct);
    }

    private async Task<Result<T>> Read<T>(GetSatelliteImageryQuery query, Func<SatelliteCapture, Task<T?>> read,
        CancellationToken ct) where T : class
    {
        var owner = await farming.FetchOwner(query.PlotId, ct);
        if (owner is null || (owner != query.ViewerId &&
            !await access.CanView(query.ViewerId, owner.Value, query.PlotId, ct)))
            return CropResults.Fail<T>(CropError.SatelliteObservationNotFound);

        var observation = await observations.FindByIdAsNoTrackingAsync(query.ObservationId, ct);
        if (observation is null || observation.PlotId != query.PlotId)
            return CropResults.Fail<T>(CropError.SatelliteObservationNotFound);

        var polygon = await farming.FetchPolygon(query.PlotId, ct);
        if (string.IsNullOrWhiteSpace(polygon))
            return CropResults.Fail<T>(CropError.SatelliteObservationNotFound);

        try
        {
            var data = await read(new SatelliteCapture(polygon, observation.CapturedAt, observation.Source));
            return data is null ? CropResults.Fail<T>(CropError.SatelliteObservationNotFound) : Result<T>.Success(data);
        }
        catch (Exception ex) when (ex is HttpRequestException or System.Text.Json.JsonException or IOException ||
                                   ex is OperationCanceledException && !ct.IsCancellationRequested)
        {
            return CropResults.Fail<T>(CropError.ProviderUnavailable);
        }
    }
}
