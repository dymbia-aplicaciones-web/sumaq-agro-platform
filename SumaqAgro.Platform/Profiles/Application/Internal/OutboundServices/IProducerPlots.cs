namespace SumaqAgro.Platform.Profiles.Application.Internal.OutboundServices;

/// <summary>
///     Outbound port the Profiles context uses to learn which field plots a producer owns.
/// </summary>
/// <remarks>
///     Implemented against the Farming context facade, so Profiles never reaches its aggregates.
/// </remarks>
public interface IProducerPlots
{
    /// <summary>
    ///     Fetches the identifiers of the plots owned by a producer.
    /// </summary>
    /// <param name="ownerUserId">The IAM account of the producer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifiers of the plots owned by the producer.</returns>
    Task<IReadOnlyCollection<long>> FetchPlotIdsByOwnerUserId(long ownerUserId, CancellationToken cancellationToken);
}
