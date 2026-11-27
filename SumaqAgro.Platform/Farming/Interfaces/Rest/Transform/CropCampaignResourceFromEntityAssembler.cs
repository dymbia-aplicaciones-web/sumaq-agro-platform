using SumaqAgro.Platform.Farming.Domain.Model.Aggregates;
using SumaqAgro.Platform.Farming.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest.Transform;
public static class CropCampaignResourceFromEntityAssembler
{
    public static CropCampaignResource ToResourceFromEntity(CropCampaign e) => new(e.Id, e.FieldPlotId, e.Season, e.CropType, e.SeedVariety, e.CustomSeedVariety, e.SowingDate, e.Status);
}
