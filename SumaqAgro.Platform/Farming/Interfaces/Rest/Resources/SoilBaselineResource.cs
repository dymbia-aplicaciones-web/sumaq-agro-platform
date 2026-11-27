using System.ComponentModel.DataAnnotations;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest.Resources;
public record SoilBaselineResource(
    [param: Required(ErrorMessage = "Required")] [param: Range(typeof(decimal), "0", "14", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = "Range")] decimal? Ph,
    [param: Required(ErrorMessage = "Required")] [param: RegularExpression("(?i)^(SANDY|LOAMY|CLAY|SILTY|SANDY_LOAM|CLAY_LOAM)$", ErrorMessage = "RegularExpression")] string Texture,
    [param: Required(ErrorMessage = "Required")] [param: Range(typeof(decimal), "0", "100", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = "Range")] decimal? OrganicMatterPercentage,
    [param: Required(ErrorMessage = "Required")] DateOnly? RecordedAt);
