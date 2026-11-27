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
public class CropCampaignCommandService(ICropCampaignRepository campaigns, IFieldPlotRepository plots, IUnitOfWork uow) : ICropCampaignCommandService
{
    private static Result<CropCampaign> Fail(FarmingError e) => Result<CropCampaign>.Failure(FarmingErrors.For(e), e);
    public async Task<Result<CropCampaign>> Handle(StartCropCampaignCommand c, CancellationToken ct)
    {
        if (await plots.FindByIdAsync(c.PlotId, ct) is null) return Fail(FarmingError.PlotNotFound);
        if (await campaigns.HasActive(c.PlotId, ct)) return Fail(FarmingError.ActiveCampaign);
        try
        {
            var campaign = new CropCampaign(c.PlotId, c.Season.Value, c.Crop, c.Seed, c.Custom, c.SowingDate);
            await campaigns.AddAsync(campaign, ct); await uow.CompleteAsync(ct);
            campaign.OnStarted(); await uow.CompleteAsync(ct);
            return Result<CropCampaign>.Success(campaign);
        }
        catch (ArgumentException) { return Fail(FarmingError.InvalidData); }
        catch (DbUpdateException e) when (e.InnerException is MySqlException { Number: 1062 }) { return Fail(FarmingError.ActiveCampaign); }
    }
    public Task<Result<CropCampaign>> Handle(UpdateCropCampaignCommand c, CancellationToken ct) => Change(c.Id, p =>
    {
        if (c.Crop is null && c.Seed is null && c.SowingDate is null) throw new ArgumentException("No fields to update.");
        if (c.Crop is not null) p.SelectCrop(c.Crop);
        if (c.Seed is not null) p.SpecifySeed(c.Seed, c.Custom ?? false);
        if (c.SowingDate is not null) p.RecordSowing(c.SowingDate.Value);
    }, ct);
    public Task<Result<CropCampaign>> Handle(CloseCropCampaignCommand c, CancellationToken ct) => Change(c.Id, p => p.Close(), ct);
    private async Task<Result<CropCampaign>> Change(long id, Action<CropCampaign> change, CancellationToken ct)
    {
        var campaign = await campaigns.FindByIdAsync(id, ct); if (campaign is null) return Fail(FarmingError.CampaignNotFound);
        if (campaign.Status == "FINISHED") return Fail(FarmingError.CampaignFinished);
        try { change(campaign); await uow.CompleteAsync(ct); return Result<CropCampaign>.Success(campaign); }
        catch (ArgumentException) { return Fail(FarmingError.InvalidData); }
        catch (InvalidOperationException) { return Fail(FarmingError.CampaignFinished); }
        catch (DbUpdateConcurrencyException) { return Fail(FarmingError.ConcurrentChange); }
    }
}
