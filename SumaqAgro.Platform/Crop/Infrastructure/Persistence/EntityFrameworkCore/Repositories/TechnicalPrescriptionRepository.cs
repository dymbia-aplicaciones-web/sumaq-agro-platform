using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
namespace SumaqAgro.Platform.Crop.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
public class TechnicalPrescriptionRepository(AppDbContext db) : BaseRepository<TechnicalPrescription>(db),ITechnicalPrescriptionRepository
{
    public async Task<IEnumerable<TechnicalPrescription>> FindByPlotId(long plotId,CancellationToken ct) => await Context.Set<TechnicalPrescription>().AsNoTracking().Where(x => x.PlotId == plotId).OrderBy(x => x.Id).ThenByDescending(x => x.Id).ToListAsync(ct);
    public Task<bool> ExistsForReport(long reportId,CancellationToken ct) => Context.Set<TechnicalPrescription>().AnyAsync(x => x.PestReportId == reportId,ct);
}
