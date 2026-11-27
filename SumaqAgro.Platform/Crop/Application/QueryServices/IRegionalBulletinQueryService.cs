using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Model.Queries;
namespace SumaqAgro.Platform.Crop.Application.QueryServices;
public interface IRegionalBulletinQueryService
{
    Task<RegionalBulletin?> Handle(GetRegionalBulletinByIdQuery q,CancellationToken ct);
    Task<IEnumerable<RegionalBulletin>> Handle(GetRegionalBulletinsByRegionQuery q,CancellationToken ct);
}
