using SumaqAgro.Platform.Profiles.Interfaces.Acl;

namespace SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;

public interface IProducerPlotAccess
{
    Task<bool> CanView(long viewerId, long producerId, long plotId, CancellationToken ct);
}

public sealed class ProducerPlotAccess(IProfilesContextFacade profiles) : IProducerPlotAccess
{
    public Task<bool> CanView(long viewerId, long producerId, long plotId, CancellationToken ct) =>
        profiles.CanViewProducerPlot(viewerId, producerId, plotId, ct);
}
