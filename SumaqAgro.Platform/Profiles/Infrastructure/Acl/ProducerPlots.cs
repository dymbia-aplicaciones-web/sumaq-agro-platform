using SumaqAgro.Platform.Farming.Interfaces.Acl;
using SumaqAgro.Platform.Profiles.Application.Internal.OutboundServices;

namespace SumaqAgro.Platform.Profiles.Infrastructure.Acl;

/// <summary>
///     Implementation of <see cref="IProducerPlots" /> on top of the Farming context facade.
/// </summary>
/// <param name="fieldPlots">The Farming context facade.</param>
public class ProducerPlots(IFieldPlotFacade fieldPlots) : IProducerPlots
{
    /// <inheritdoc />
    public Task<IReadOnlyCollection<long>> FetchPlotIdsByOwnerUserId(long ownerUserId,
        CancellationToken cancellationToken) =>
        fieldPlots.FetchPlotIdsByOwnerUserId(ownerUserId, cancellationToken);
}
