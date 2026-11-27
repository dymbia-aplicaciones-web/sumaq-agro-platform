using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Shared.Domain.Repositories;

namespace SumaqAgro.Platform.Profiles.Domain.Repositories;

/// <summary>
///     Represents the agronomist assignment repository in the SumaqAgro platform.
/// </summary>
public interface IAgronomistAssignmentRepository : IBaseRepository<AgronomistAssignment>
{
    Task<IEnumerable<AgronomistAssignment>> FindByProducerUserIdAsync(long id, CancellationToken ct);
    /// <summary>
    ///     Lists the assignments of a cooperative.
    /// </summary>
    /// <param name="cooperativeId">The identifier of the cooperative.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching assignments.</returns>
    Task<IEnumerable<AgronomistAssignment>> FindByCooperativeIdAsync(long cooperativeId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Lists the assignments covering a field plot.
    /// </summary>
    /// <param name="plotId">The identifier of the field plot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching assignments.</returns>
    Task<IEnumerable<AgronomistAssignment>> FindByPlotIdAsync(long plotId, CancellationToken cancellationToken);

    /// <summary>
    ///     Lists the active assignments of an agronomist.
    /// </summary>
    /// <param name="agronomistUserId">The IAM account of the agronomist.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching assignments.</returns>
    Task<IEnumerable<AgronomistAssignment>> FindByAgronomistUserIdAsync(long agronomistUserId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Lists the assignments covering a set of field plots.
    /// </summary>
    /// <param name="plotIds">The identifiers of the plots owned by the producer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching assignments.</returns>
    Task<IEnumerable<AgronomistAssignment>> FindByPlotIdsAsync(IReadOnlyCollection<long> plotIds,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Finds the active assignment of a field plot.
    /// </summary>
    /// <param name="plotId">The identifier of the field plot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The active <see cref="AgronomistAssignment" /> if found, otherwise null.</returns>
    Task<AgronomistAssignment?> FindActiveByPlotIdAsync(long plotId, CancellationToken cancellationToken);

    /// <summary>
    ///     Counts the active assignments of an agronomist.
    /// </summary>
    /// <param name="agronomistUserId">The IAM account of the agronomist.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of active assignments.</returns>
    Task<int> CountActiveByAgronomistUserIdAsync(long agronomistUserId, CancellationToken cancellationToken);
}
