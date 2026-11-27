using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Profiles.Domain.Model.Entities;
using SumaqAgro.Platform.Profiles.Domain.Model.Queries;

namespace SumaqAgro.Platform.Profiles.Application.QueryServices;

/// <summary>
///     Represents the cooperative query service in the SumaqAgro platform.
/// </summary>
public interface ICooperativeQueryService
{
    /// <summary>
    ///     Handles the get cooperative by id query.
    /// </summary>
    /// <param name="query">The query to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The <see cref="Cooperative" /> if found, otherwise null.</returns>
    Task<Cooperative?> Handle(GetCooperativeByIdQuery query, CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the get all cooperatives query.
    /// </summary>
    /// <param name="query">The query to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Every cooperative.</returns>
    Task<IEnumerable<Cooperative>> Handle(GetAllCooperativesQuery query, CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the get cooperatives by manager user id query.
    /// </summary>
    /// <param name="query">The query to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cooperatives directed by the account.</returns>
    Task<IEnumerable<Cooperative>> Handle(GetCooperativesByManagerUserIdQuery query,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the get cooperative members by cooperative id query.
    /// </summary>
    /// <param name="query">The query to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The members of the cooperative.</returns>
    Task<IEnumerable<CooperativeMember>> Handle(GetCooperativeMembersByCooperativeIdQuery query,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the get cooperative members by user id query.
    /// </summary>
    /// <param name="query">The query to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The memberships of the account.</returns>
    Task<IEnumerable<CooperativeMember>> Handle(GetCooperativeMembersByUserIdQuery query,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Lists the invitations sent by a cooperative.
    /// </summary>
    /// <param name="cooperativeId">The identifier of the cooperative.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invitations of the cooperative.</returns>
    Task<IEnumerable<AgronomistInvitation>> FindInvitationsByCooperativeIdAsync(long cooperativeId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Finds a member of a cooperative by its national identity document.
    /// </summary>
    /// <param name="cooperativeId">The identifier of the cooperative.</param>
    /// <param name="dni">The national identity document of the member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The <see cref="CooperativeMember" /> if found, otherwise null.</returns>
    Task<CooperativeMember?> FindMemberByDniAsync(long cooperativeId, string dni,
        CancellationToken cancellationToken);
}
