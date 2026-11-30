using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Shared.Domain.Repositories;
namespace SumaqAgro.Platform.Crop.Domain.Repositories;
public interface ITechnicalPrescriptionRepository : IBaseRepository<TechnicalPrescription>
{
    Task<IEnumerable<TechnicalPrescription>> FindByPlotId(long plotId,CancellationToken ct);
    Task<bool> ExistsForReport(long reportId,CancellationToken ct);
}
