using SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Crop.Application.Internal.Background;
namespace SumaqAgro.Platform.Crop.Infrastructure.Background;
public class SatelliteImportWorker(ISatelliteImportQueue queue,IServiceScopeFactory scopes,ILogger<SatelliteImportWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach(var job in queue.ReadAll(stoppingToken))
        {
            try { await using var scope=scopes.CreateAsyncScope(); await scope.ServiceProvider.GetRequiredService<SatelliteImportJobProcessor>().Process(job,stoppingToken); }
            catch(OperationCanceledException) when(stoppingToken.IsCancellationRequested) { break; }
            catch(Exception) { logger.LogWarning("Automatic satellite import failed for plot {PlotId}.",job.PlotId); }
        }
    }
}
