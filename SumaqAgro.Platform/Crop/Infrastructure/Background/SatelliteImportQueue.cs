using System.Threading.Channels;
using SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;
namespace SumaqAgro.Platform.Crop.Infrastructure.Background;
public class SatelliteImportQueue : ISatelliteImportQueue
{
    private readonly Channel<SatelliteImportJob> _jobs=Channel.CreateUnbounded<SatelliteImportJob>(new UnboundedChannelOptions { SingleReader=true });
    public void Enqueue(SatelliteImportJob job) { if(!_jobs.Writer.TryWrite(job)) throw new InvalidOperationException("Satellite import queue is closed."); }
    public IAsyncEnumerable<SatelliteImportJob> ReadAll(CancellationToken ct) => _jobs.Reader.ReadAllAsync(ct);
}
