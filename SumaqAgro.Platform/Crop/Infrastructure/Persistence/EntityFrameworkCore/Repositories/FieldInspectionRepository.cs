using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
namespace SumaqAgro.Platform.Crop.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
public class FieldInspectionRepository(AppDbContext db) : BaseRepository<FieldInspection>(db),IFieldInspectionRepository
{
    public async Task<IEnumerable<FieldInspection>> FindByPlotId(long plotId,CancellationToken ct) => await Context.Set<FieldInspection>().AsNoTracking().Where(x => x.PlotId == plotId).OrderBy(x => x.Id).ThenByDescending(x => x.Id).ToListAsync(ct);
    public Task<bool> ExistsForReport(long reportId,CancellationToken ct) => Context.Set<FieldInspection>().AnyAsync(x => x.PestReportId == reportId,ct);
}
