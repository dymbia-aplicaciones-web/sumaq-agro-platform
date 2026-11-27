using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Model.Queries;
namespace SumaqAgro.Platform.Crop.Application.QueryServices;
public interface IClimateForecastQueryService
{
    Task<ClimateForecast?> Handle(GetClimateForecastByIdQuery q,CancellationToken ct);
    Task<IEnumerable<ClimateForecast>> Handle(GetClimateForecastsByRegionQuery q,CancellationToken ct);
}
