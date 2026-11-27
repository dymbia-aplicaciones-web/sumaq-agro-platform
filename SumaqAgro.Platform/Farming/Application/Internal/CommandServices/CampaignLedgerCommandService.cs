using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Shared.Domain.Repositories;
using SumaqAgro.Platform.Farming.Application.CommandServices;
using SumaqAgro.Platform.Farming.Domain.Model;
using SumaqAgro.Platform.Farming.Domain.Model.Aggregates;
using SumaqAgro.Platform.Farming.Domain.Model.Commands;
using SumaqAgro.Platform.Farming.Domain.Model.Errors;
using SumaqAgro.Platform.Farming.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Farming.Domain.Repositories;
namespace SumaqAgro.Platform.Farming.Application.Internal.CommandServices;
public class CampaignLedgerCommandService(ICampaignLedgerRepository repository, IUnitOfWork uow) : ICampaignLedgerCommandService
{
    private static Result<CampaignLedger> Fail(FarmingError e) => Result<CampaignLedger>.Failure(FarmingErrors.For(e), e);
    public async Task<Result<CampaignLedger>> Handle(OpenCampaignLedgerCommand c, CancellationToken ct)
    {
        if (await repository.FindByCampaign(c.CropCampaignId, ct) is not null) return Fail(FarmingError.LedgerAlreadyOpened);
        try { var ledger = new CampaignLedger(c.CropCampaignId, c.YieldUnit); await repository.AddAsync(ledger, ct); await uow.CompleteAsync(ct); return Result<CampaignLedger>.Success(ledger); }
        catch (ArgumentException) { return Fail(FarmingError.InvalidData); }
        catch (DbUpdateException e) when (e.InnerException is MySqlException { Number: 1062 }) { return Fail(FarmingError.LedgerAlreadyOpened); }
    }
    public async Task<Result<CampaignLedger>> Handle(FreezeCampaignLedgerCommand c, CancellationToken ct)
    {
        var ledger = await repository.FindByCampaign(c.CropCampaignId, ct);
        if (ledger is null) return Fail(FarmingError.LedgerNotFound);
        if (!ledger.Frozen) { ledger.Freeze(); await uow.CompleteAsync(ct); }
        return Result<CampaignLedger>.Success(ledger);
    }
    public Task<Result<CampaignLedger>> Handle(RecordInputExpenseCommand c, CancellationToken ct) => Change(c.CampaignLedgerId, l => l.Record("INPUTS", c.InputName, c.Quantity, c.UnitPrice, c.ExpenseDate, c.ClientSyncId), ct);
    public Task<Result<CampaignLedger>> Handle(RecordFieldFreightExpenseCommand c, CancellationToken ct) => Change(c.CampaignLedgerId, l => l.Record("FREIGHT", c.Route, 1m, c.Cost, c.ExpenseDate, c.ClientSyncId), ct);
    public Task<Result<CampaignLedger>> Handle(RecordDailyLaborExpenseCommand c, CancellationToken ct) => Change(c.CampaignLedgerId, l =>
    {
        if (c.Workers <= 0 || c.Days <= 0) throw new ArgumentException("Workers and days must be positive.");
        l.Record("LABOR", c.Activity, (long)c.Workers * c.Days, c.DailyWage, c.ExpenseDate, c.ClientSyncId);
    }, ct);
    public Task<Result<CampaignLedger>> Handle(EstimateCampaignYieldCommand c, CancellationToken ct) => Change(c.CampaignLedgerId, l => l.Estimate(c.ExpectedYield, c.ActualYield), ct);
    private async Task<Result<CampaignLedger>> Change(long id, Action<CampaignLedger> change, CancellationToken ct)
    {
        var ledger = await repository.FindByIdAsync(id, ct); if (ledger is null) return Fail(FarmingError.LedgerNotFound);
        try { change(ledger); await uow.CompleteAsync(ct); return Result<CampaignLedger>.Success(ledger); }
        catch (ArgumentException) { return Fail(FarmingError.InvalidData); }
        catch (InvalidOperationException) { return Fail(FarmingError.LedgerFrozen); }
        catch (DbUpdateConcurrencyException) { return Fail(FarmingError.ConcurrentChange); }
    }
}
