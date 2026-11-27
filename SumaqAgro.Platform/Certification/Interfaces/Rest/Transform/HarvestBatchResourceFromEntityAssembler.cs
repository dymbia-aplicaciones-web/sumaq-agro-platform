using SumaqAgro.Platform.Certification.Domain.Model.Aggregates;
using SumaqAgro.Platform.Certification.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Certification.Interfaces.Rest.Transform;

public static class HarvestBatchResourceFromEntityAssembler
{
    public static HarvestBatchResource ToResourceFromEntity(HarvestBatch model) => new(model.Id, model.BatchCode, model.CooperativeId, model.MemberId, model.PlotId, model.CropType, model.HarvestedOn, model.RegisteredAt, model.Status, model.NetWeightKg, model.SampleIdentifier, model.SampleWeightKg, model.FirstCaliberPercentage, model.SecondCaliberPercentage, model.ThirdCaliberPercentage, model.PestDamagePercentage, model.CoffeeCuppingScore, model.CoffeeFermentDefect, model.QualityScore, model.QualityCategory);
}
