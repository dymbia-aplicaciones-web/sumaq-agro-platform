using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Model.Queries;
using SumaqAgro.Platform.Crop.Domain.Repositories;
using SumaqAgro.Platform.Crop.Application.QueryServices;
namespace SumaqAgro.Platform.Crop.Application.Internal.QueryServices;
public class AgroclimaticAlertQueryService(IAgroclimaticAlertRepository repository) : IAgroclimaticAlertQueryService
{
    public Task<AgroclimaticAlert?> Handle(GetAgroclimaticAlertByIdQuery q,CancellationToken ct) => repository.FindByIdAsNoTrackingAsync(q.Id,ct);
    public Task<IEnumerable<AgroclimaticAlert>> Handle(GetAgroclimaticAlertsByRegionQuery q,CancellationToken ct) => repository.FindByRegion(q.Region,ct);
}
