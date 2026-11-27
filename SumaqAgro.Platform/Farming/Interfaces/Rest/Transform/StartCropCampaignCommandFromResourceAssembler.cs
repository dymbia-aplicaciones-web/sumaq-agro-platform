using SumaqAgro.Platform.Farming.Domain.Model.Commands;
using SumaqAgro.Platform.Farming.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest.Transform;
public static class StartCropCampaignCommandFromResourceAssembler
{
    public static StartCropCampaignCommand ToCommandFromResource(StartCropCampaignResource r) => new(r.FieldPlotId, new Domain.Model.ValueObjects.CropSeason(r.Season), r.CropType, r.SeedVariety, r.CustomSeedVariety, r.SowingDate);
}
