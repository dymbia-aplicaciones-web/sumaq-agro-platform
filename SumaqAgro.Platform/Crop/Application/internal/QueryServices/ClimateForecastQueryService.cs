using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Model.Queries;
using SumaqAgro.Platform.Crop.Domain.Repositories;
using SumaqAgro.Platform.Crop.Application.QueryServices;
namespace SumaqAgro.Platform.Crop.Application.Internal.QueryServices;
public class ClimateForecastQueryService(IClimateForecastRepository repository) : IClimateForecastQueryService
{
    public Task<ClimateForecast?> Handle(GetClimateForecastByIdQuery q,CancellationToken ct) => repository.FindByIdAsNoTrackingAsync(q.Id,ct);
    public Task<IEnumerable<ClimateForecast>> Handle(GetClimateForecastsByRegionQuery q,CancellationToken ct) => repository.FindByRegion(q.Region,ct);
}
