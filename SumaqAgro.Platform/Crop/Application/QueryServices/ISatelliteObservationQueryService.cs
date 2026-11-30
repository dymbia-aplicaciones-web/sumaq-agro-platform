using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Model.Queries;
namespace SumaqAgro.Platform.Crop.Application.QueryServices;
public interface ISatelliteObservationQueryService
{
    Task<SatelliteObservation?> Handle(GetSatelliteObservationByIdQuery q,CancellationToken ct);
    Task<IEnumerable<SatelliteObservation>> Handle(GetSatelliteObservationsByPlotIdQuery q,CancellationToken ct);
}
