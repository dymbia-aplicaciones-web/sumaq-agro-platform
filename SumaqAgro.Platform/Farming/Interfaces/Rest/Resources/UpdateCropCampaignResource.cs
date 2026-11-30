using System.ComponentModel.DataAnnotations;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest.Resources;
public record UpdateCropCampaignResource(
    [param: RegularExpression("(?i)^\\s*(ANDEAN_POTATO|SPECIALTY_COFFEE)\\s*$", ErrorMessage = "RegularExpression")] string? CropType = null,
    [param: StringLength(60, ErrorMessage = "StringLength")] string? SeedVariety = null,
    bool? CustomSeedVariety = null,
    DateOnly? SowingDate = null);
