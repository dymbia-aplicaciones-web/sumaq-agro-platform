using SumaqAgro.Platform.Certification.Application.QueryServices;
using SumaqAgro.Platform.Certification.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Certification.Interfaces.Rest.Transform;

public static class PublicTraceabilityResourceFromEntityAssembler
{
    public static PublicTraceabilityResource ToResourceFromEntity(PublicTraceability model) => new(model.CertificateNumber, model.Status, model.Authentic, model.BatchCode, model.CropType, model.QualityCategory, model.QualityScore, model.PlotName, model.Region, model.SeedVariety);
}
