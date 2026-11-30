using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
namespace SumaqAgro.Platform.Crop.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
public class ClimateForecastRepository(AppDbContext db) : BaseRepository<ClimateForecast>(db),IClimateForecastRepository
{
    public async Task<IEnumerable<ClimateForecast>> FindByRegion(string region,CancellationToken ct) => await Context.Set<ClimateForecast>().AsNoTracking().Where(x => x.Region == region).OrderByDescending(x => x.ForecastDate).ThenByDescending(x => x.Id).ToListAsync(ct);
    
}
