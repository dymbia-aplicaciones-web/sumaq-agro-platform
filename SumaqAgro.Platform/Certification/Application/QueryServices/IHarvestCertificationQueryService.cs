using SumaqAgro.Platform.Certification.Domain.Model.Aggregates;
using SumaqAgro.Platform.Certification.Domain.Model.Queries;
namespace SumaqAgro.Platform.Certification.Application.QueryServices;

public interface IHarvestCertificationQueryService
{
    Task<HarvestBatch?> Handle(GetHarvestBatchByIdQuery query, CancellationToken ct);
    Task<IEnumerable<HarvestBatch>> Handle(GetAllHarvestBatchesByCooperativeIdQuery query, CancellationToken ct);
    Task<IEnumerable<HarvestBatch>> Handle(GetAllHarvestBatchesByCooperativeIdAndMemberIdsQuery query, CancellationToken ct);
    Task<QualityCertificate?> Handle(GetQualityCertificateByIdQuery query, CancellationToken ct);
    Task<QualityCertificate?> Handle(GetQualityCertificateByNumberQuery query, CancellationToken ct);
    Task<QualityCertificate?> Handle(GetQualityCertificateByHarvestBatchIdQuery query, CancellationToken ct);
    Task<PublicTraceability?> Handle(GetQualityCertificateByPublicHashQuery query, CancellationToken ct);
}
