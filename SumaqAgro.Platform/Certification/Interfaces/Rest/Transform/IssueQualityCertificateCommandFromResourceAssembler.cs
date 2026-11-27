using SumaqAgro.Platform.Certification.Domain.Model.Commands;
using SumaqAgro.Platform.Certification.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Certification.Interfaces.Rest.Transform;

public static class IssueQualityCertificateCommandFromResourceAssembler
{
    public static IssueQualityCertificateCommand ToCommandFromResource(IssueQualityCertificateResource resource) => new(resource.CertificateNumber.Trim(), resource.HarvestBatchId, resource.IssuedByUserId);
}
