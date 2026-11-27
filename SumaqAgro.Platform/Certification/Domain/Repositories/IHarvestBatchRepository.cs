using SumaqAgro.Platform.Certification.Domain.Model.Aggregates;
using SumaqAgro.Platform.Shared.Domain.Repositories;
namespace SumaqAgro.Platform.Certification.Domain.Repositories;

public interface IHarvestBatchRepository : IBaseRepository<HarvestBatch>
{
    Task<bool> ExistsByBatchCode(string code, CancellationToken ct);
    Task<IEnumerable<HarvestBatch>> FindByCooperativeId(long cooperativeId, CancellationToken ct);
    Task<IEnumerable<HarvestBatch>> FindByCooperativeIdAndMemberIds(long cooperativeId, IReadOnlyCollection<long> memberIds, CancellationToken ct);
}
