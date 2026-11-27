using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Model.Queries;
namespace SumaqAgro.Platform.Crop.Application.QueryServices;
public interface IAgroclimaticAlertQueryService
{
    Task<AgroclimaticAlert?> Handle(GetAgroclimaticAlertByIdQuery q,CancellationToken ct);
    Task<IEnumerable<AgroclimaticAlert>> Handle(GetAgroclimaticAlertsByRegionQuery q,CancellationToken ct);
}
