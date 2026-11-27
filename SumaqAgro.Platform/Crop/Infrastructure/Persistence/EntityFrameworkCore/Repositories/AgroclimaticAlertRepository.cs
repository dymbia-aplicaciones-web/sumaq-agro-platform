using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
namespace SumaqAgro.Platform.Crop.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
public class AgroclimaticAlertRepository(AppDbContext db) : BaseRepository<AgroclimaticAlert>(db),IAgroclimaticAlertRepository
{
    public async Task<IEnumerable<AgroclimaticAlert>> FindByRegion(string region,CancellationToken ct) => await Context.Set<AgroclimaticAlert>().AsNoTracking().Where(x => x.Region == region).OrderByDescending(x => x.IssuedAt).ThenByDescending(x => x.Id).ToListAsync(ct);
    
}
