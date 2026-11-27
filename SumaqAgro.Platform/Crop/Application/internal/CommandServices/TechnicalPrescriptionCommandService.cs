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
public class TechnicalPrescriptionCommandService(ITechnicalPrescriptionRepository repository,IPestReportRepository reports,IUnitOfWork uow,TimeProvider clock) : ITechnicalPrescriptionCommandService
{
    private static readonly TimeZoneInfo Zone=TimeZoneInfo.FindSystemTimeZoneById("America/Lima");
    public async Task<Result<TechnicalPrescription>> Handle(IssueTechnicalPrescriptionCommand c,CancellationToken ct)
    {
        var report=await reports.FindByIdAsync(c.PestReportId,ct); if(report is null) return CropResults.Fail<TechnicalPrescription>(CropError.PestReportNotFound);
        if(report.Status != "INSPECTED") return CropResults.Fail<TechnicalPrescription>(CropError.ReportMustBeInspected);
        if(await repository.ExistsForReport(c.PestReportId,ct)) return CropResults.Fail<TechnicalPrescription>(CropError.DuplicatePrescription);
        try { if(c.ApplicationDate < DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(clock.GetUtcNow(),Zone).DateTime)) throw new ArgumentException(); var entity=new TechnicalPrescription(c.PestReportId,report.PlotId,c.AgronomistId,c.Product,c.Dosage,c.Instructions,c.ApplicationDate,DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(clock.GetUtcNow(),Zone).DateTime)); await repository.AddAsync(entity,ct); await uow.CompleteAsync(ct); return Result<TechnicalPrescription>.Success(entity); }
        catch(ArgumentException) { return CropResults.Fail<TechnicalPrescription>(CropError.InvalidData); }
        catch(DbUpdateException e) when(e.InnerException is MySqlException { Number:1062 }) { return CropResults.Fail<TechnicalPrescription>(CropError.DuplicatePrescription); }
    }
    public async Task<Result<TechnicalPrescription>> Handle(RegisterTechnicalPrescriptionApplicationCommand c,CancellationToken ct)
    {
        var entity=await repository.FindByIdAsync(c.Id,ct); if(entity is null) return CropResults.Fail<TechnicalPrescription>(CropError.TechnicalPrescriptionNotFound);
        try { entity.RegisterApplication(clock.GetUtcNow()); await uow.CompleteAsync(ct); return Result<TechnicalPrescription>.Success(entity); }
        catch(InvalidOperationException) { return CropResults.Fail<TechnicalPrescription>(CropError.PrescriptionAlreadyApplied); }
        catch(DbUpdateConcurrencyException) { return CropResults.Fail<TechnicalPrescription>(CropError.ConcurrentChange); }
    }
}
