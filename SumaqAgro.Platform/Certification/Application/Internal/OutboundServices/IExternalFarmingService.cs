namespace SumaqAgro.Platform.Certification.Application.Internal.OutboundServices;

public interface IExternalFarmingService
{
    Task<FieldOrigin?> FindOriginByPlotId(long plotId, CancellationToken ct);
    Task<long?> FetchOwnerUserIdByPlotId(long plotId, CancellationToken ct);
}
