using SumaqAgro.Platform.Farming.Domain.Model.ValueObjects;
namespace SumaqAgro.Platform.Farming.Domain.Model.Commands;
public record UpdateCropCampaignCommand(long Id, string? Crop, string? Seed, bool? Custom, DateOnly? SowingDate);
