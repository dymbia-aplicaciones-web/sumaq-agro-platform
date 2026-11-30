namespace SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;
public interface ISatelliteImportQueue
{
    void Enqueue(SatelliteImportJob job);
    IAsyncEnumerable<SatelliteImportJob> ReadAll(CancellationToken ct);
}
