namespace SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;
public interface IExternalFarmingService
{
    Task<long?> FetchOwner(long plotId,CancellationToken ct);
    Task<string> FetchPolygon(long plotId,CancellationToken ct);
    Task<string> FetchRegion(long plotId,CancellationToken ct);
    Task<IReadOnlyCollection<long>> FetchOwnersByRegion(string region,CancellationToken ct);
}
