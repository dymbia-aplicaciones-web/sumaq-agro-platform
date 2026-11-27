using SumaqAgro.Platform.Certification.Domain.Model.Aggregates;
using SumaqAgro.Platform.Shared.Domain.Repositories;
namespace SumaqAgro.Platform.Certification.Domain.Repositories;

public interface IQualityCertificateRepository : IBaseRepository<QualityCertificate>
{
    Task<QualityCertificate?> FindByCertificateNumber(string number, CancellationToken ct);
    Task<QualityCertificate?> FindByHarvestBatchId(long batchId, CancellationToken ct);
    Task<bool> ExistsByCertificateNumber(string number, CancellationToken ct);
    Task<bool> ExistsByHarvestBatchId(long batchId, CancellationToken ct);
}
