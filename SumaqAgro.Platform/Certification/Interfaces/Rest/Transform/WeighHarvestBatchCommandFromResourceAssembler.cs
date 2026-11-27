using SumaqAgro.Platform.Certification.Domain.Model.Commands;
using SumaqAgro.Platform.Certification.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Certification.Interfaces.Rest.Transform;

public static class WeighHarvestBatchCommandFromResourceAssembler
{
    public static WeighHarvestBatchCommand ToCommandFromResource(long id, WeighHarvestBatchResource resource) => new(id, resource.GrossWeightKg!.Value, resource.TareKg!.Value);
}
