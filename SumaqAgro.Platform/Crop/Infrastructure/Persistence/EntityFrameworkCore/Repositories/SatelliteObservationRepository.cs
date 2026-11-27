using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
namespace SumaqAgro.Platform.Crop.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
public class SatelliteObservationRepository(AppDbContext db) : BaseRepository<SatelliteObservation>(db),ISatelliteObservationRepository
{
    public async Task<IEnumerable<SatelliteObservation>> FindByPlotId(long plotId,CancellationToken ct) => await Context.Set<SatelliteObservation>().AsNoTracking().Where(x => x.PlotId == plotId).OrderByDescending(x => x.CapturedAt).ThenByDescending(x => x.Id).ToListAsync(ct);
    public Task<SatelliteObservation?> FindCapture(long plotId,DateTimeOffset capturedAt,string source,CancellationToken ct) => Context.Set<SatelliteObservation>().AsNoTracking().Where(x => x.PlotId == plotId && x.CapturedAt == capturedAt && x.Source == source).OrderBy(x => x.Id).FirstOrDefaultAsync(ct);
    public Task<SatelliteObservation?> FindImportKey(string key,CancellationToken ct) => Context.Set<SatelliteObservation>().AsNoTracking().SingleOrDefaultAsync(x => x.ImportKey == key,ct);
    public void DiscardPending(SatelliteObservation observation) => Context.Entry(observation).State=EntityState.Detached;
}
