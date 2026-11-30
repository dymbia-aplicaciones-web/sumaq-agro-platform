using SumaqAgro.Platform.Shared.Domain.Repositories;
using SumaqAgro.Platform.Farming.Domain.Model.Aggregates;
namespace SumaqAgro.Platform.Farming.Domain.Repositories;
public interface IFieldPlotRepository : IBaseRepository<FieldPlot>
{
    Task<bool> ExistsName(long owner, string name, CancellationToken ct);
    Task<int> CountByOwner(long owner, CancellationToken ct);
    Task<int> CountByCooperative(long cooperativeId, CancellationToken ct);
    Task<IEnumerable<FieldPlot>> FindByOwner(long owner, CancellationToken ct);
    Task<IEnumerable<FieldPlot>> FindByRegion(string region, CancellationToken ct);
}
