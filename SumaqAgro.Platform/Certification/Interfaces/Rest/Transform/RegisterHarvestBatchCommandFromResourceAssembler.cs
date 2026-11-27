using SumaqAgro.Platform.Certification.Domain.Model.Commands;
using SumaqAgro.Platform.Certification.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Certification.Interfaces.Rest.Transform;

public static class RegisterHarvestBatchCommandFromResourceAssembler
{
    public static RegisterHarvestBatchCommand ToCommandFromResource(RegisterHarvestBatchResource resource) => new(resource.BatchCode.Trim(), resource.CooperativeId, resource.MemberId, resource.PlotId, resource.CropType.Trim().ToUpperInvariant(), resource.HarvestedOn!.Value);
}
