using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Certification.Domain.Model.Aggregates;
using SumaqAgro.Platform.Certification.Domain.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
namespace SumaqAgro.Platform.Certification.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public sealed class QualityCertificateRepository(AppDbContext db) : BaseRepository<QualityCertificate>(db), IQualityCertificateRepository
{
    public Task<QualityCertificate?> FindByCertificateNumber(string number, CancellationToken ct) => Context.Set<QualityCertificate>().SingleOrDefaultAsync(x => x.CertificateNumber == number, ct);
    public Task<QualityCertificate?> FindByHarvestBatchId(long batchId, CancellationToken ct) => Context.Set<QualityCertificate>().SingleOrDefaultAsync(x => x.HarvestBatchId == batchId, ct);
    public Task<bool> ExistsByCertificateNumber(string number, CancellationToken ct) => Context.Set<QualityCertificate>().AnyAsync(x => x.CertificateNumber == number, ct);
    public Task<bool> ExistsByHarvestBatchId(long batchId, CancellationToken ct) => Context.Set<QualityCertificate>().AnyAsync(x => x.HarvestBatchId == batchId, ct);
}
