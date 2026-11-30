using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using SumaqAgro.Platform.Crop.Application.CommandServices;
using SumaqAgro.Platform.Crop.Domain.Model;
using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Model.Commands;
using SumaqAgro.Platform.Crop.Domain.Model.Errors;
using SumaqAgro.Platform.Crop.Domain.Repositories;
using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Shared.Domain.Repositories;
namespace SumaqAgro.Platform.Crop.Application.Internal.CommandServices;
public class FieldInspectionCommandService(IFieldInspectionRepository repository,IPestReportRepository reports,IUnitOfWork uow,TimeProvider clock) : IFieldInspectionCommandService
{
    public async Task<Result<FieldInspection>> Handle(ScheduleFieldInspectionCommand c,CancellationToken ct)
    {
        var report=await reports.FindByIdAsync(c.PestReportId,ct); if(report is null) return CropResults.Fail<FieldInspection>(CropError.PestReportNotFound);
        if(report.Status != "PENDING") return CropResults.Fail<FieldInspection>(CropError.ReportMustBePending);
        if(await repository.ExistsForReport(c.PestReportId,ct)) return CropResults.Fail<FieldInspection>(CropError.DuplicateInspection);
        try { if(c.ScheduledAt <= clock.GetUtcNow()) throw new ArgumentException(); var entity=new FieldInspection(c.PestReportId,report.PlotId,c.AgronomistId,c.ScheduledAt,clock.GetUtcNow()); await repository.AddAsync(entity,ct); await uow.CompleteAsync(ct); return Result<FieldInspection>.Success(entity); }
        catch(ArgumentException) { return CropResults.Fail<FieldInspection>(CropError.InvalidData); }
        catch(DbUpdateException e) when(e.InnerException is MySqlException { Number:1062 }) { return CropResults.Fail<FieldInspection>(CropError.DuplicateInspection); }
    }
    public async Task<Result<FieldInspection>> Handle(CompleteFieldInspectionCommand c,CancellationToken ct)
    {
        var entity=await repository.FindByIdAsync(c.Id,ct); if(entity is null) return CropResults.Fail<FieldInspection>(CropError.FieldInspectionNotFound);
        try { entity.Complete(c.Findings,clock.GetUtcNow()); await uow.CompleteAsync(ct); return Result<FieldInspection>.Success(entity); }
        catch(ArgumentException) { return CropResults.Fail<FieldInspection>(CropError.InvalidData); }
        catch(InvalidOperationException) { return CropResults.Fail<FieldInspection>(CropError.InspectionCannotComplete); }
        catch(DbUpdateConcurrencyException) { return CropResults.Fail<FieldInspection>(CropError.ConcurrentChange); }
    }
}
