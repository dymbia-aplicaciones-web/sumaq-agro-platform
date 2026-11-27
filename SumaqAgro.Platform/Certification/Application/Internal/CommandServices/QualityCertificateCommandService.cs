using SumaqAgro.Platform.Certification.Domain.Model;
using SumaqAgro.Platform.Certification.Domain.Model.Aggregates;
using SumaqAgro.Platform.Certification.Domain.Model.Commands;
using SumaqAgro.Platform.Certification.Domain.Repositories;
using SumaqAgro.Platform.Certification.Application.CommandServices;
using SumaqAgro.Platform.Certification.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Shared.Domain.Repositories;
using SumaqAgro.Platform.Certification.Infrastructure.Documents;
namespace SumaqAgro.Platform.Certification.Application.Internal.CommandServices;

public sealed class QualityCertificateCommandService(IQualityCertificateRepository certificates, IHarvestBatchRepository batches, IUnitOfWork work, TimeProvider time) : IQualityCertificateCommandService
{
    public async Task<Result<QualityCertificate>> Handle(IssueQualityCertificateCommand c, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(c.Number) || c.IssuerId <= 0 || c.BatchId <= 0) return CertificationResults.Fail<QualityCertificate>(CertificationError.InvalidData);
        var batch = await batches.FindByIdAsync(c.BatchId, ct);
        if (batch is null) return CertificationResults.Fail<QualityCertificate>(CertificationError.HarvestBatchNotFound);
        if (!batch.IsReadyForCertification) return CertificationResults.Fail<QualityCertificate>(CertificationError.BatchRuleViolation);
        if (await certificates.ExistsByCertificateNumber(c.Number.Trim(), ct) || await certificates.ExistsByHarvestBatchId(c.BatchId, ct)) return CertificationResults.Fail<QualityCertificate>(CertificationError.DuplicateCertificate);
        try
        {
            var at = time.GetUtcNow();
            // Persist milliseconds so a reloaded certificate has the exact issuance timestamp used in its seal.
            at = DateTimeOffset.FromUnixTimeMilliseconds(at.ToUnixTimeMilliseconds());
            var hash = CertificateSeal.Create(batch, c.Number.Trim(), c.IssuerId, at);
            var certificate = new QualityCertificate(c.Number, c.BatchId, batch.QualityCategory!, hash, c.IssuerId, at);
            batch.Certify();
            await certificates.AddAsync(certificate, ct);
            return await CertificationResults.Save(certificate, work, CertificationError.DuplicateCertificate, ct);
        }
        catch (ArgumentException) { return CertificationResults.Fail<QualityCertificate>(CertificationError.InvalidData); }
        catch (InvalidOperationException) { return CertificationResults.Fail<QualityCertificate>(CertificationError.CertificateRuleViolation); }
    }
    public async Task<Result<QualityCertificate>> Handle(RevokeQualityCertificateCommand c, CancellationToken ct)
    {
        var certificate = await certificates.FindByIdAsync(c.Id, ct);
        if (certificate is null) return CertificationResults.Fail<QualityCertificate>(CertificationError.QualityCertificateNotFound);
        try { certificate.Revoke(); }
        catch (InvalidOperationException) { return CertificationResults.Fail<QualityCertificate>(CertificationError.CertificateRuleViolation); }
        return await CertificationResults.Save(certificate, work, CertificationError.DuplicateCertificate, ct);
    }
}
