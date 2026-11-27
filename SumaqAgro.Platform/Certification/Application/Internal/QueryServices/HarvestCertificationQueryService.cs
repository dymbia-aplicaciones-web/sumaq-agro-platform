using SumaqAgro.Platform.Certification.Application.QueryServices;
using SumaqAgro.Platform.Certification.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Certification.Domain.Model.Aggregates;
using SumaqAgro.Platform.Certification.Domain.Model.Queries;
using SumaqAgro.Platform.Certification.Domain.Repositories;
namespace SumaqAgro.Platform.Certification.Application.Internal.QueryServices;

public sealed class HarvestCertificationQueryService(IHarvestBatchRepository batches, IQualityCertificateRepository certificates, IExternalFarmingService fields) : IHarvestCertificationQueryService
{
    public Task<HarvestBatch?> Handle(GetHarvestBatchByIdQuery q, CancellationToken ct) => batches.FindByIdAsync(q.Id, ct);
    public Task<IEnumerable<HarvestBatch>> Handle(GetAllHarvestBatchesByCooperativeIdQuery q, CancellationToken ct) => batches.FindByCooperativeId(q.CooperativeId, ct);
    public Task<IEnumerable<HarvestBatch>> Handle(GetAllHarvestBatchesByCooperativeIdAndMemberIdsQuery q, CancellationToken ct) => q.MemberIds.Count == 0 ? Task.FromResult(Enumerable.Empty<HarvestBatch>()) : batches.FindByCooperativeIdAndMemberIds(q.CooperativeId, q.MemberIds, ct);
    public Task<QualityCertificate?> Handle(GetQualityCertificateByIdQuery q, CancellationToken ct) => certificates.FindByIdAsync(q.Id, ct);
    public Task<QualityCertificate?> Handle(GetQualityCertificateByNumberQuery q, CancellationToken ct) => certificates.FindByCertificateNumber(q.Number.Trim(), ct);
    public Task<QualityCertificate?> Handle(GetQualityCertificateByHarvestBatchIdQuery q, CancellationToken ct) => certificates.FindByHarvestBatchId(q.HarvestBatchId, ct);
    public async Task<PublicTraceability?> Handle(GetQualityCertificateByPublicHashQuery q, CancellationToken ct)
    {
        var certificate = await certificates.FindByCertificateNumber(q.Number.Trim(), ct);
        if (certificate is null) return null;
        var batch = await batches.FindByIdAsync(certificate.HarvestBatchId, ct);
        if (batch is null) return null;
        if (!certificate.Verify(q.Hash)) return new(certificate.CertificateNumber, certificate.Status, false, null, null, null, null, null, null, null);
        var origin = await fields.FindOriginByPlotId(batch.PlotId, ct);
        return new(certificate.CertificateNumber, certificate.Status, true, batch.BatchCode, batch.CropType, certificate.QualityCategory, batch.QualityScore, origin?.Name, origin?.Region, origin?.SeedVariety);
    }
}
