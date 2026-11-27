using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Shared.Domain.Repositories;
namespace SumaqAgro.Platform.Crop.Domain.Repositories;
public interface IAgroclimaticAlertRepository : IBaseRepository<AgroclimaticAlert>
{
    Task<IEnumerable<AgroclimaticAlert>> FindByRegion(string region,CancellationToken ct);
    
}
