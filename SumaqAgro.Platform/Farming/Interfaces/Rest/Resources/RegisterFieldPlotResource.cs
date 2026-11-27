using System.ComponentModel.DataAnnotations;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest.Resources;
public record RegisterFieldPlotResource(
    [param: Range(1, long.MaxValue, ErrorMessage = "Range")] long OwnerUserId,
    [param: Required(ErrorMessage = "Required")] [param: StringLength(100, ErrorMessage = "StringLength")] string Name,
    [param: Required(ErrorMessage = "Required")] [param: StringLength(150, ErrorMessage = "StringLength")] string Region,
    [param: Required(ErrorMessage = "Required")] [param: Range(typeof(decimal), "0", "99999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = "Range")] decimal? AreaHectares,
    [param: Range(1, long.MaxValue, ErrorMessage = "Range")] long? CooperativeId = null,
    [param: Range(1, long.MaxValue, ErrorMessage = "Range")] long? CooperativeMemberId = null);
