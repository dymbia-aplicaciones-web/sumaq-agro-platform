using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Model.Queries;
using SumaqAgro.Platform.Crop.Domain.Repositories;
using SumaqAgro.Platform.Crop.Application.QueryServices;
namespace SumaqAgro.Platform.Crop.Application.Internal.QueryServices;
public class SatelliteObservationQueryService(ISatelliteObservationRepository repository) : ISatelliteObservationQueryService
{
    public Task<SatelliteObservation?> Handle(GetSatelliteObservationByIdQuery q,CancellationToken ct) => repository.FindByIdAsNoTrackingAsync(q.Id,ct);
    public Task<IEnumerable<SatelliteObservation>> Handle(GetSatelliteObservationsByPlotIdQuery q,CancellationToken ct) => repository.FindByPlotId(q.PlotId,ct);
}
