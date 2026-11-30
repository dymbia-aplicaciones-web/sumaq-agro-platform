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
public class PestReportCommandService(IPestReportRepository repository,IUnitOfWork uow) : IPestReportCommandService
{
    public async Task<Result<PestReport>> Handle(RecordPestReportCommand c,CancellationToken ct)
    {
        try { var entity=new PestReport(c.PlotId,c.ReporterId,c.Description,c.Severity); await repository.AddAsync(entity,ct); await uow.CompleteAsync(ct); entity.OnRecorded(); await uow.CompleteAsync(ct); return Result<PestReport>.Success(entity); }
        catch(ArgumentException) { return CropResults.Fail<PestReport>(CropError.InvalidData); }
    }
    public async Task<Result<long>> Handle(DeletePestReportCommand c,CancellationToken ct)
    {
        var entity=await repository.FindByIdAsync(c.Id,ct); if(entity is null) return CropResults.Fail<long>(CropError.PestReportNotFound);
        repository.Remove(entity); await uow.CompleteAsync(ct); return Result<long>.Success(c.Id);
    }
    public Task<Result<PestReport>> Handle(MarkPestReportAsInspectedCommand c,CancellationToken ct) => Change(c.Id,p => p.MarkInspected(),ct);
    public Task<Result<PestReport>> Handle(ResolvePestReportCommand c,CancellationToken ct) => Change(c.Id,p => p.Resolve(),ct,CropError.ReportMustBeInspected);
    private async Task<Result<PestReport>> Change(long id,Action<PestReport> change,CancellationToken ct,CropError conflict=CropError.ReportMustBePending)
    {
        var entity=await repository.FindByIdAsync(id,ct); if(entity is null) return CropResults.Fail<PestReport>(CropError.PestReportNotFound);
        try { change(entity); await uow.CompleteAsync(ct); return Result<PestReport>.Success(entity); }
        catch(InvalidOperationException) { return CropResults.Fail<PestReport>(conflict); }
        catch(DbUpdateConcurrencyException) { return CropResults.Fail<PestReport>(CropError.ConcurrentChange); }
    }
}
