using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Profiles.Domain.Model.Entities;
using SumaqAgro.Platform.Shared.Domain.Repositories;

namespace SumaqAgro.Platform.Profiles.Domain.Repositories;

/// <summary>
///     Represents the cooperative repository in the SumaqAgro platform.
/// </summary>
public interface ICooperativeRepository : IBaseRepository<Cooperative>
{
    Task<bool> ExistsByRucAsync(string ruc, long? exceptId, CancellationToken ct);
    /// <summary>
    ///     Tells whether a cooperative exists.
    /// </summary>
    /// <param name="cooperativeId">The identifier of the cooperative.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><c>true</c> when the cooperative exists, <c>false</c> otherwise.</returns>
    Task<bool> ExistsByIdAsync(long cooperativeId, CancellationToken cancellationToken);

    /// <summary>
    ///     Lists the cooperatives directed by an account.
    /// </summary>
    /// <param name="managerUserId">The IAM account of the director.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching cooperatives.</returns>
    Task<IEnumerable<Cooperative>> FindByManagerUserIdAsync(long managerUserId, CancellationToken cancellationToken);

    /// <summary>
    ///     Lists the members of a cooperative.
    /// </summary>
    /// <param name="cooperativeId">The identifier of the cooperative.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The members of the cooperative.</returns>
    Task<IEnumerable<CooperativeMember>> FindMembersByCooperativeIdAsync(long cooperativeId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Lists the memberships of an IAM account.
    /// </summary>
    /// <param name="userId">The IAM account of the member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The memberships of the account.</returns>
    Task<IEnumerable<CooperativeMember>> FindMembersByUserIdAsync(long userId, CancellationToken cancellationToken);

    /// <summary>
    ///     Finds a member of a cooperative.
    /// </summary>
    /// <param name="cooperativeId">The identifier of the cooperative.</param>
    /// <param name="memberId">The identifier of the member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The <see cref="CooperativeMember" /> if found, otherwise null.</returns>
    Task<CooperativeMember?> FindMemberAsync(long cooperativeId, long memberId, CancellationToken cancellationToken);

    /// <summary>
    ///     Finds a member of a cooperative by its national identity document.
    /// </summary>
    /// <param name="cooperativeId">The identifier of the cooperative.</param>
    /// <param name="dni">The national identity document of the member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The <see cref="CooperativeMember" /> if found, otherwise null.</returns>
    Task<CooperativeMember?> FindMemberByDniAsync(long cooperativeId, string dni, CancellationToken cancellationToken);

    /// <summary>
    ///     Tells whether a member belongs to a cooperative.
    /// </summary>
    /// <param name="cooperativeId">The identifier of the cooperative.</param>
    /// <param name="memberId">The identifier of the member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><c>true</c> when the member belongs to the cooperative, <c>false</c> otherwise.</returns>
    Task<bool> MemberBelongsAsync(long cooperativeId, long memberId, CancellationToken cancellationToken);

    /// <summary>
    ///     Lists the invitations sent by a cooperative.
    /// </summary>
    /// <param name="cooperativeId">The identifier of the cooperative.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invitations of the cooperative.</returns>
    Task<IEnumerable<AgronomistInvitation>> FindInvitationsByCooperativeIdAsync(long cooperativeId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Lists the pending invitations sent to an email address.
    /// </summary>
    /// <param name="email">The email address of the invited agronomist.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The pending invitations.</returns>
    Task<IEnumerable<AgronomistInvitation>> FindPendingInvitationsByEmailAsync(string email,
        CancellationToken cancellationToken);
}
