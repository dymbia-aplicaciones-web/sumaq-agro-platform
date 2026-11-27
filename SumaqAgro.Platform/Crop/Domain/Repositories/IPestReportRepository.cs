using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Shared.Domain.Repositories;
namespace SumaqAgro.Platform.Crop.Domain.Repositories;
public interface IPestReportRepository : IBaseRepository<PestReport>
{
    Task<IEnumerable<PestReport>> FindByPlotId(long plotId,CancellationToken ct);
    
}
