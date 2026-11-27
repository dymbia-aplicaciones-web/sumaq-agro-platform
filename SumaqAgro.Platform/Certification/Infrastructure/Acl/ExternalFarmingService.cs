using SumaqAgro.Platform.Certification.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Farming.Interfaces.Acl;
namespace SumaqAgro.Platform.Certification.Infrastructure.Acl;

public sealed class ExternalFarmingService(IFieldPlotFacade fields) : IExternalFarmingService
{
    public async Task<FieldOrigin?> FindOriginByPlotId(long plotId, CancellationToken ct)
    {
        var location = await fields.FindLocationAsync(plotId, ct);
        return location is null ? null : new(location.Name, location.Region, null);
    }
    public Task<long?> FetchOwnerUserIdByPlotId(long plotId, CancellationToken ct) => fields.FetchOwnerUserIdByFieldPlotId(plotId, ct);
}
