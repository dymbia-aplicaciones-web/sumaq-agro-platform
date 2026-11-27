using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Shared.Domain.Repositories;
namespace SumaqAgro.Platform.Crop.Domain.Repositories;
public interface IClimateForecastRepository : IBaseRepository<ClimateForecast>
{
    Task<IEnumerable<ClimateForecast>> FindByRegion(string region,CancellationToken ct);
    
}
