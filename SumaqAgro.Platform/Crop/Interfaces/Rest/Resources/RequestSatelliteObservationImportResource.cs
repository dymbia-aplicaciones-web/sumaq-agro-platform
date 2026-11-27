using System.ComponentModel.DataAnnotations;
namespace SumaqAgro.Platform.Crop.Interfaces.Rest.Resources;
public record RequestSatelliteObservationImportResource(
    [param: Range(1,long.MaxValue,ErrorMessage="Range")] long PlotId);
