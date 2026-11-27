using SumaqAgro.Platform.Crop.Domain.Model.Commands;
using SumaqAgro.Platform.Crop.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Crop.Interfaces.Rest.Transform;
public static class ImportSatelliteObservationCommandFromResourceAssembler
{
    public static ImportSatelliteObservationCommand ToCommandFromResource(long userId,ImportSatelliteObservationResource r) => new(r.PlotId,userId,r.Start!.Value,r.End!.Value);
}
