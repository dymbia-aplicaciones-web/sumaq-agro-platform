using System.ComponentModel.DataAnnotations;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest.Resources;
public record DelineatePlotBoundaryResource(
    [param: Required(ErrorMessage = "Required")] [param: MinLength(3, ErrorMessage = "MinLength")] GeoCoordinateResource?[] Coordinates);
