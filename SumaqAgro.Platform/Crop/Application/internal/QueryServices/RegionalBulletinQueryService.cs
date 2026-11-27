using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Model.Queries;
using SumaqAgro.Platform.Crop.Domain.Repositories;
using SumaqAgro.Platform.Crop.Application.QueryServices;
namespace SumaqAgro.Platform.Crop.Application.Internal.QueryServices;
public class RegionalBulletinQueryService(IRegionalBulletinRepository repository) : IRegionalBulletinQueryService
{
    public Task<RegionalBulletin?> Handle(GetRegionalBulletinByIdQuery q,CancellationToken ct) => repository.FindByIdAsNoTrackingAsync(q.Id,ct);
    public Task<IEnumerable<RegionalBulletin>> Handle(GetRegionalBulletinsByRegionQuery q,CancellationToken ct) => repository.FindByRegion(q.Region,ct);
}
