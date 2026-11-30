using System.ComponentModel.DataAnnotations;
namespace SumaqAgro.Platform.Crop.Interfaces.Rest.Resources;
public record ImportSatelliteObservationResource(
    [param: Range(1,long.MaxValue,ErrorMessage="Range")] long PlotId,
    [param: Required(ErrorMessage="Required")] DateTimeOffset? Start,
    [param: Required(ErrorMessage="Required")] DateTimeOffset? End);
