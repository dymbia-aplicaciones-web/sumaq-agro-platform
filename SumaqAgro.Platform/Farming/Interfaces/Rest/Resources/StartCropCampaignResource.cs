using System.ComponentModel.DataAnnotations;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest.Resources;
public record StartCropCampaignResource(
    [param: Range(1, long.MaxValue, ErrorMessage = "Range")] long FieldPlotId,
    [param: Required(ErrorMessage = "Required")] [param: RegularExpression("^[0-9]{4}-(I|II)$", ErrorMessage = "RegularExpression")] string Season,
    [param: Required(ErrorMessage = "Required")] [param: RegularExpression("(?i)^\\s*(ANDEAN_POTATO|SPECIALTY_COFFEE)\\s*$", ErrorMessage = "RegularExpression")] string CropType,
    [param: Required(ErrorMessage = "Required")] [param: StringLength(60, ErrorMessage = "StringLength")] string SeedVariety,
    bool CustomSeedVariety,
    DateOnly? SowingDate = null);
