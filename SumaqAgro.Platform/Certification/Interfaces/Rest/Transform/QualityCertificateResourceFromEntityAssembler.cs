using SumaqAgro.Platform.Certification.Domain.Model.Aggregates;
using SumaqAgro.Platform.Certification.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Certification.Interfaces.Rest.Transform;

public static class QualityCertificateResourceFromEntityAssembler
{
    public static QualityCertificateResource ToResourceFromEntity(QualityCertificate model) => new(model.Id, model.CertificateNumber, model.HarvestBatchId, model.QualityCategory, model.CertificateHash, model.IssuedByUserId, model.IssuedAt, model.Status);
}
