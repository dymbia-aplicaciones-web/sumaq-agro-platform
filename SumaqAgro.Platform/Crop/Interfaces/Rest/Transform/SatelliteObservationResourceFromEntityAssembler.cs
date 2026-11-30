using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Crop.Interfaces.Rest.Transform;
public static class SatelliteObservationResourceFromEntityAssembler
{
    public static SatelliteObservationResource ToResourceFromEntity(SatelliteObservation e) => new(e.Id,e.PlotId,e.CapturedAt,e.Source,e.NdviMean,e.NdwiMean,e.CloudCoveragePercent,e.SurfaceTempKelvin);
}
