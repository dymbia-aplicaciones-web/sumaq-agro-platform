using SumaqAgro.Platform.Crop.Application.CommandServices;
using SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Crop.Domain.Model.Commands;
namespace SumaqAgro.Platform.Crop.Application.Internal.Background;
public class SatelliteImportJobProcessor(IExternalFarmingService farming,ISatelliteObservationCommandService commands,ILogger<SatelliteImportJobProcessor> logger)
{
    public async Task Process(SatelliteImportJob job,CancellationToken ct)
    {
        if(await farming.FetchPolygon(job.PlotId,ct) != job.PolygonId) return;
        var owner=await farming.FetchOwner(job.PlotId,ct); if(owner is null) return;
        var result=await commands.Handle(new RequestSatelliteObservationImportCommand(job.PlotId,owner.Value),ct);
        if(result.IsFailure) logger.LogWarning("Automatic satellite import did not complete for plot {PlotId}: {Code}.",job.PlotId,result.Error);
    }
}
