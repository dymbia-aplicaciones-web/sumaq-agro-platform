using SumaqAgro.Platform.Crop.Domain.Model.Queries;
using SumaqAgro.Platform.Shared.Application.Model;

namespace SumaqAgro.Platform.Crop.Application.QueryServices;

public interface ISatelliteRasterQueryService
{
    Task<Result<SatelliteRasterMetadata>> Handle(GetSatelliteImageryQuery query, CancellationToken ct);
    Task<Result<byte[]>> Handle(GetSatelliteTileQuery query, CancellationToken ct);
}

public sealed record SatelliteRasterMetadata(
    long ObservationId, long PlotId, DateTimeOffset CapturedAt, string Source, IReadOnlyCollection<string> AvailableIndices);
