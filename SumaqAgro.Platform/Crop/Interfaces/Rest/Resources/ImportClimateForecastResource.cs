using System.ComponentModel.DataAnnotations;
namespace SumaqAgro.Platform.Crop.Interfaces.Rest.Resources;
public record ImportClimateForecastResource(
    [param: Range(1,long.MaxValue,ErrorMessage="Range")] long PlotId);
