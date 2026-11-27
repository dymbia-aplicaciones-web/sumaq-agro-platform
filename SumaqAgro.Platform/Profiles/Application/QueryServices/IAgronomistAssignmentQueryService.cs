using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Profiles.Domain.Model.Queries;

namespace SumaqAgro.Platform.Profiles.Application.QueryServices;

/// <summary>
///     Represents the agronomist assignment query service in the SumaqAgro platform.
/// </summary>
public interface IAgronomistAssignmentQueryService
{
    /// <summary>
    ///     Handles the get agronomist assignment by id query.
    /// </summary>
    /// <param name="query">The query to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The <see cref="AgronomistAssignment" /> if found, otherwise null.</returns>
    Task<AgronomistAssignment?> Handle(GetAgronomistAssignmentByIdQuery query, CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the get all agronomist assignments query.
    /// </summary>
    /// <param name="query">The query to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Every assignment.</returns>
    Task<IEnumerable<AgronomistAssignment>> Handle(GetAllAgronomistAssignmentsQuery query,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the get agronomist assignments by cooperative query.
    /// </summary>
    /// <param name="query">The query to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The assignments of the cooperative.</returns>
    Task<IEnumerable<AgronomistAssignment>> Handle(GetAgronomistAssignmentsByCooperativeQuery query,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the get agronomist assignments by plot id query.
    /// </summary>
    /// <param name="query">The query to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The assignments covering the plot.</returns>
    Task<IEnumerable<AgronomistAssignment>> Handle(GetAgronomistAssignmentsByPlotIdQuery query,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the get agronomist assignments by agronomist user id query.
    /// </summary>
    /// <param name="query">The query to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The active assignments of the agronomist.</returns>
    Task<IEnumerable<AgronomistAssignment>> Handle(GetAgronomistAssignmentsByAgronomistUserIdQuery query,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the get agronomist assignments by producer user id query.
    /// </summary>
    /// <param name="query">The query to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The assignments covering the plots of the producer.</returns>
    Task<IEnumerable<AgronomistAssignment>> Handle(GetAgronomistAssignmentsByProducerUserIdQuery query,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the get agronomist assigned to plot query.
    /// </summary>
    /// <param name="query">The query to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The active assignment of the plot, when it exists.</returns>
    Task<AgronomistAssignment?> Handle(GetAgronomistAssignedToPlotQuery query, CancellationToken cancellationToken);
}
