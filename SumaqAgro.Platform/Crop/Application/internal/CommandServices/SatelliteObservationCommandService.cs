using System.Text.Json;
using SumaqAgro.Platform.Crop.Application.CommandServices;
using SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Crop.Domain.Model;
using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Model.Commands;
using SumaqAgro.Platform.Crop.Domain.Repositories;
using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Shared.Domain.Repositories;
namespace SumaqAgro.Platform.Crop.Application.Internal.CommandServices;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
public class SatelliteObservationCommandService(ISatelliteObservationRepository repository,IExternalFarmingService farming,
    ISatelliteImagery imagery,IUnitOfWork uow,TimeProvider clock,IConfiguration configuration) : ISatelliteObservationCommandService
{
    private readonly DateTimeOffset _archiveStart=configuration.GetValue("Crop:Satellite:ArchiveStart",new DateTimeOffset(2018,1,1,0,0,0,TimeSpan.Zero));
    public async Task<Result<SatelliteObservation>> Handle(RecordSatelliteObservationCommand c,CancellationToken ct)
    {
        try { var e=new SatelliteObservation(c.PlotId,c.CapturedAt,c.Source,c.NdviMean,c.NdwiMean,c.CloudCoveragePercent,c.SurfaceTempKelvin); await repository.AddAsync(e,ct); await uow.CompleteAsync(ct); return Result<SatelliteObservation>.Success(e); }
        catch(ArgumentException) { return CropResults.Fail<SatelliteObservation>(CropError.InvalidData); }
    }
    public async Task<Result<SatelliteObservation>> Handle(ImportSatelliteObservationCommand c,CancellationToken ct)
    {
        if(c.PlotId <= 0 || c.UserId <= 0 || c.Start.ToUnixTimeSeconds() >= c.End.ToUnixTimeSeconds()) return CropResults.Fail<SatelliteObservation>(CropError.InvalidData);
        var access=await Polygon(c.PlotId,c.UserId,ct); if(access.IsFailure) return CropResults.Fail<SatelliteObservation>((CropError)access.Error!);
        try { return await SaveMeasurement(c.PlotId,access.Value!,await imagery.FindLatestAsync(access.Value!,c.Start.ToUnixTimeSeconds(),c.End.ToUnixTimeSeconds(),ct),ct); }
        catch(Exception e) when(IsProviderError(e,ct)) { return CropResults.Fail<SatelliteObservation>(CropError.ProviderUnavailable); }
    }
    public async Task<Result<SatelliteObservation>> Handle(RequestSatelliteObservationImportCommand c,CancellationToken ct)
    {
        if(c.PlotId <= 0 || c.UserId <= 0) return CropResults.Fail<SatelliteObservation>(CropError.InvalidData);
        var access=await Polygon(c.PlotId,c.UserId,ct); if(access.IsFailure) return CropResults.Fail<SatelliteObservation>((CropError)access.Error!);
        try
        {
            var end=clock.GetUtcNow(); SatelliteMeasurement? partial=null;
            while(end > _archiveStart)
            {
                var start=end.AddDays(-365); if(start < _archiveStart) start=_archiveStart;
                var capture=await imagery.FindLatestAsync(access.Value!,start.ToUnixTimeSeconds(),end.ToUnixTimeSeconds(),ct);
                if(capture is not null) { if(capture.Ndvi is not null && capture.Ndwi is not null) return await SaveMeasurement(c.PlotId,access.Value!,capture,ct); partial ??= capture; }
                end=start;
            }
            return await SaveMeasurement(c.PlotId,access.Value!,partial,ct);
        }
        catch(Exception e) when(IsProviderError(e,ct)) { return CropResults.Fail<SatelliteObservation>(CropError.ProviderUnavailable); }
    }
    private async Task<Result<string>> Polygon(long plotId,long userId,CancellationToken ct)
    {
        if(await farming.FetchOwner(plotId,ct) != userId) return CropResults.Fail<string>(CropError.FieldPlotNotFound);
        var polygon=await farming.FetchPolygon(plotId,ct); return string.IsNullOrWhiteSpace(polygon) ? CropResults.Fail<string>(CropError.MonitoringPolygonRequired) : Result<string>.Success(polygon);
    }
    private async Task<Result<SatelliteObservation>> SaveMeasurement(long plotId,string polygon,SatelliteMeasurement? capture,CancellationToken ct)
    {
        if(capture is null) return CropResults.Fail<SatelliteObservation>(CropError.SatelliteObservationNotFound);
        if(await farming.FetchPolygon(plotId,ct) != polygon) return CropResults.Fail<SatelliteObservation>(CropError.MonitoringPolygonChanged);
        var at=DateTimeOffset.FromUnixTimeSeconds(capture.Timestamp);
        var observation=new SatelliteObservation(plotId,at,capture.Source,capture.Ndvi,capture.Ndwi,capture.Clouds,null);
        var existing=await repository.FindCapture(plotId,at,observation.Source,ct);
        if(existing is not null) return await ReuseCapture(existing, observation, ct);
        // Retain the existing .NET hash format; tuple lookup also recognizes manual and legacy captures.
        var identity=FormattableString.Invariant($"{plotId}|{capture.Timestamp}|{observation.Source}");
        var key=Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(identity))); observation.MarkImported(key);
        await repository.AddAsync(observation,ct);
        try { await uow.CompleteAsync(ct); }
        catch(DbUpdateException e) when(e.InnerException is MySqlException { Number:1062 })
        {
            repository.DiscardPending(observation);
            existing=await repository.FindImportKey(key,ct); if(existing is null) throw;
            return await ReuseCapture(existing, observation, ct);
        }
        return Result<SatelliteObservation>.Success(observation);
    }

    private async Task<Result<SatelliteObservation>> ReuseCapture(SatelliteObservation existing, SatelliteObservation imported, CancellationToken ct)
    {
        if ((existing.NdviMean is null && imported.NdviMean is not null) ||
            (existing.NdwiMean is null && imported.NdwiMean is not null))
            existing = await repository.FillMissingIndices(existing.Id, imported.NdviMean, imported.NdwiMean, ct);

        return Result<SatelliteObservation>.Success(existing);
    }

    private static bool IsProviderError(Exception e,CancellationToken ct) => e is MonitoringUnavailableException or HttpRequestException or JsonException or ArgumentException || e is OperationCanceledException && !ct.IsCancellationRequested;
}
