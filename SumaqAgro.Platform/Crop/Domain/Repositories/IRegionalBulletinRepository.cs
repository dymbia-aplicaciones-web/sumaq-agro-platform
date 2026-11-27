using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Shared.Domain.Repositories;
namespace SumaqAgro.Platform.Crop.Domain.Repositories;
public interface IRegionalBulletinRepository : IBaseRepository<RegionalBulletin>
{
    Task<IEnumerable<RegionalBulletin>> FindByRegion(string region,CancellationToken ct);
    
}
