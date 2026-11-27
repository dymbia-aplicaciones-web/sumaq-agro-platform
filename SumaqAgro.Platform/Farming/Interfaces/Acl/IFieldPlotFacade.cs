namespace SumaqAgro.Platform.Farming.Interfaces.Acl;

/// <summary>
///     Facade of the Farming context, used by the other bounded contexts.
/// </summary>
public interface IFieldPlotFacade
{
    /// <summary>
    ///     Fetches the name and region of a field plot.
    /// </summary>
    /// <param name="plotId">The identifier of the field plot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The location of the plot if it exists, otherwise null.</returns>
    Task<FieldPlotLocation?> FindLocationAsync(long plotId, CancellationToken cancellationToken);

    /// <summary>
    ///     Fetches the monitoring data of a field plot owned by an account.
    /// </summary>
    /// <param name="plotId">The identifier of the field plot.</param>
    /// <param name="ownerUserId">The IAM account that must own the plot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The monitoring data if the account owns the plot, otherwise null.</returns>
    Task<FieldPlotMonitoring?> FindMonitoringAsync(long plotId, long ownerUserId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Fetches the identifiers of the plots owned by a producer.
    /// </summary>
    /// <param name="ownerUserId">The IAM account of the producer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifiers of the plots owned by the producer.</returns>
    Task<IReadOnlyCollection<long>> FetchPlotIdsByOwnerUserId(long ownerUserId, CancellationToken cancellationToken);
}

/// <summary>
///     Read model with the location of a field plot.
/// </summary>
/// <param name="Name">The name of the plot.</param>
/// <param name="Region">The region the plot is in.</param>
public record FieldPlotLocation(string Name, string Region);

/// <summary>
///     Read model with the monitoring data of a field plot.
/// </summary>
/// <param name="PolygonId">The AgroMonitoring polygon linked to the plot, when it exists.</param>
public record FieldPlotMonitoring(string? PolygonId);
