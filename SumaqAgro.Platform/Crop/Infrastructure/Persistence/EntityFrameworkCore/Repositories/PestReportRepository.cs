using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
namespace SumaqAgro.Platform.Crop.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
public class PestReportRepository(AppDbContext db) : BaseRepository<PestReport>(db),IPestReportRepository
{
    public async Task<IEnumerable<PestReport>> FindByPlotId(long plotId,CancellationToken ct) => await Context.Set<PestReport>().AsNoTracking().Where(x => x.PlotId == plotId).OrderBy(x => x.Id).ThenByDescending(x => x.Id).ToListAsync(ct);
    
}
