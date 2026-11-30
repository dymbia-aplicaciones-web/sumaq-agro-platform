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
using SumaqAgro.Platform.Farming.Application.Internal.OutboundServices;
namespace SumaqAgro.Platform.Farming.Application.Internal.CommandServices;
public class FieldPlotCommandService(IFieldPlotRepository repository, IUnitOfWork uow,
    IExternalSubscriptionsService subscriptions, IExternalProfilesService profiles) : IFieldPlotCommandService
{
    private static Result<FieldPlot> Fail(FarmingError e) => Result<FieldPlot>.Failure(FarmingErrors.For(e), e);
    public async Task<Result<FieldPlot>> Handle(RegisterFieldPlotCommand c, CancellationToken ct)
    {
        try
        {
            _ = new FieldPlot(c);
            await using var transaction = await subscriptions.LockAccount(c.OwnerUserId, ct);
            var limit = await subscriptions.PlotLimit(c.OwnerUserId, c.CooperativeId is not null, ct);
            if (limit is null) return Fail(FarmingError.PlotPlanRequired);
            if (c.CooperativeId is not null && !await profiles.ManagesMember(c.OwnerUserId, c.CooperativeId.Value, c.CooperativeMemberId!.Value, ct)) return Fail(FarmingError.MemberNotFound);
            if (await repository.ExistsName(c.OwnerUserId, c.Name, ct)) return Fail(FarmingError.DuplicatePlot);
            var count = c.CooperativeId is null ? await repository.CountByOwner(c.OwnerUserId, ct) : await repository.CountByCooperative(c.CooperativeId.Value, ct);
            if (count >= limit) return Fail(FarmingError.PlotQuotaExceeded);
            var plot = new FieldPlot(c); await repository.AddAsync(plot, ct); await uow.CompleteAsync(ct);
            await transaction.CommitAsync(ct); return Result<FieldPlot>.Success(plot);
        }
        catch (ArgumentException) { return Fail(FarmingError.InvalidData); }
        catch (DbUpdateException e) when (e.InnerException is MySqlException { Number: 1062 }) { return Fail(FarmingError.DuplicatePlot); }
    }
    public Task<Result<FieldPlot>> Handle(DelineateFieldPlotCommand c, CancellationToken ct) => Change(c.Id, p => p.Delineate(PlotBoundary.Create(c.Vertices)), ct);
    public Task<Result<FieldPlot>> Handle(RecordSoilBaselineCommand c, CancellationToken ct) => Change(c.Id, p => p.RecordSoilBaseline(c.Baseline), ct);
    public Task<Result<FieldPlot>> Handle(LinkPlotPolygonCommand c, CancellationToken ct) => Change(c.Id, p => p.LinkPolygon(c.PolygonId), ct);
    private async Task<Result<FieldPlot>> Change(long id, Action<FieldPlot> change, CancellationToken ct)
    {
        var plot = await repository.FindByIdAsync(id, ct); if (plot is null) return Fail(FarmingError.PlotNotFound);
        try { change(plot); await uow.CompleteAsync(ct); return Result<FieldPlot>.Success(plot); }
        catch (ArgumentException) { return Fail(FarmingError.InvalidData); }
        catch (InvalidOperationException) { return Fail(FarmingError.ConcurrentChange); }
        catch (DbUpdateConcurrencyException) { return Fail(FarmingError.ConcurrentChange); }
    }
}
