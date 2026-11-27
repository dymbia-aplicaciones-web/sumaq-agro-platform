using SumaqAgro.Platform.Farming.Interfaces.Acl;
namespace SumaqAgro.Platform.Profiles.Application.Internal.OutboundServices;
public class ExternalFarmingService(IFieldPlotFacade plots) : IExternalFarmingService
{
    public Task<long?> FetchProducerUserIdByPlotId(long id, CancellationToken ct) => plots.FetchOwnerUserIdByFieldPlotId(id, ct);
}
