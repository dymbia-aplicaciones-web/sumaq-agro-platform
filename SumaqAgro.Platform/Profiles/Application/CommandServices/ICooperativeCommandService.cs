using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Domain.Model.Entities;
using SumaqAgro.Platform.Shared.Application.Model;

namespace SumaqAgro.Platform.Profiles.Application.CommandServices;

/// <summary>
///     Represents the cooperative command service in the SumaqAgro platform.
/// </summary>
public interface ICooperativeCommandService
{
    /// <summary>
    ///     Handles the register cooperative command.
    /// </summary>
    /// <param name="command">The <see cref="RegisterCooperativeCommand" /> command to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The registered <see cref="Cooperative" />.</returns>
    Task<Result<Cooperative>> Handle(RegisterCooperativeCommand command, CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the update cooperative command.
    /// </summary>
    /// <param name="command">The <see cref="UpdateCooperativeCommand" /> command to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated <see cref="Cooperative" />.</returns>
    Task<Result<Cooperative>> Handle(UpdateCooperativeCommand command, CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the add cooperative member command.
    /// </summary>
    /// <param name="command">The <see cref="AddCooperativeMemberCommand" /> command to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The added <see cref="CooperativeMember" />.</returns>
    Task<Result<CooperativeMember>> Handle(AddCooperativeMemberCommand command, CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the link cooperative member account command.
    /// </summary>
    /// <param name="command">The <see cref="LinkCooperativeMemberAccountCommand" /> command to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The linked <see cref="CooperativeMember" />.</returns>
    Task<Result<CooperativeMember>> Handle(LinkCooperativeMemberAccountCommand command,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the invite agronomist command.
    /// </summary>
    /// <param name="command">The <see cref="InviteAgronomistCommand" /> command to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sent <see cref="AgronomistInvitation" />.</returns>
    Task<Result<AgronomistInvitation>> Handle(InviteAgronomistCommand command, CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the accept agronomist invitations command.
    /// </summary>
    /// <param name="command">The <see cref="AcceptAgronomistInvitationsCommand" /> command to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A successful result once the pending invitations are accepted.</returns>
    Task<Result> Handle(AcceptAgronomistInvitationsCommand command, CancellationToken cancellationToken);
}
