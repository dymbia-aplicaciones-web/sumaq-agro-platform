using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Shared.Domain.Repositories;
namespace SumaqAgro.Platform.Crop.Domain.Repositories;
public interface ISatelliteObservationRepository : IBaseRepository<SatelliteObservation>
{
    Task<IEnumerable<SatelliteObservation>> FindByPlotId(long plotId,CancellationToken ct);
    Task<SatelliteObservation?> FindCapture(long plotId,DateTimeOffset capturedAt,string source,CancellationToken ct);
    Task<SatelliteObservation?> FindImportKey(string key,CancellationToken ct);
    Task<SatelliteObservation> FillMissingIndices(long id, double? ndvi, double? ndwi, CancellationToken ct);
    void DiscardPending(SatelliteObservation observation);
}
