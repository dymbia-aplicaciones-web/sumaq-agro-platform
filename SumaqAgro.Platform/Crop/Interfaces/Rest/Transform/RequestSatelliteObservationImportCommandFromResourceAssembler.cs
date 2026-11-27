using SumaqAgro.Platform.Crop.Domain.Model.Commands;
using SumaqAgro.Platform.Crop.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Crop.Interfaces.Rest.Transform;
public static class RequestSatelliteObservationImportCommandFromResourceAssembler
{
    public static RequestSatelliteObservationImportCommand ToCommandFromResource(long userId,RequestSatelliteObservationImportResource r) => new(r.PlotId,userId);
}
