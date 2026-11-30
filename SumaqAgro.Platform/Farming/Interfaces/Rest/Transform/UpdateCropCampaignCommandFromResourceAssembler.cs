using SumaqAgro.Platform.Farming.Domain.Model.Commands;
using SumaqAgro.Platform.Farming.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest.Transform;
public static class UpdateCropCampaignCommandFromResourceAssembler
{
    public static UpdateCropCampaignCommand ToCommandFromResource(long id, UpdateCropCampaignResource r) => new(id, r.CropType, r.SeedVariety, r.CustomSeedVariety, r.SowingDate);
}
