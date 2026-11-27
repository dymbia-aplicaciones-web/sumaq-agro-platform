using System.ComponentModel.DataAnnotations;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest.Resources;
public record GeoCoordinateResource(
    [param: Required(ErrorMessage = "Required")] [param: Range(-90d,90d, ErrorMessage = "Range")] double? Latitude,
    [param: Required(ErrorMessage = "Required")] [param: Range(-180d,180d, ErrorMessage = "Range")] double? Longitude);
