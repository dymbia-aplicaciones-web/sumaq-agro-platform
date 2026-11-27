using SumaqAgro.Platform.Certification.Domain.Model.Commands;
using SumaqAgro.Platform.Certification.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Certification.Interfaces.Rest.Transform;

public static class ExtractRepresentativeSampleCommandFromResourceAssembler
{
    public static ExtractRepresentativeSampleCommand ToCommandFromResource(long id, ExtractRepresentativeSampleResource resource) => new(id, resource.SampleIdentifier.Trim(), resource.SampleWeightKg!.Value);
}
