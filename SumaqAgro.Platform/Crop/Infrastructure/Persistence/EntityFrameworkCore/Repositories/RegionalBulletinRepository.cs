using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
namespace SumaqAgro.Platform.Crop.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
public class RegionalBulletinRepository(AppDbContext db) : BaseRepository<RegionalBulletin>(db),IRegionalBulletinRepository
{
    public async Task<IEnumerable<RegionalBulletin>> FindByRegion(string region,CancellationToken ct) => await Context.Set<RegionalBulletin>().AsNoTracking().Where(x => x.Region == region).OrderByDescending(x => x.PublishedAt).ThenByDescending(x => x.Id).ToListAsync(ct);
    
}
