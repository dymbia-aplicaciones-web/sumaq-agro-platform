using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Profiles.Domain.Model.Entities;

/// <summary>
///     Represents an invitation sent by a cooperative so an agronomist creates an account.
/// </summary>
public class AgronomistInvitation
{
    /// <summary>
    ///     Parameterless constructor required by the persistence layer.
    /// </summary>
    public AgronomistInvitation() : this(0, string.Empty)
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="AgronomistInvitation" /> entity.
    /// </summary>
    /// <param name="cooperativeId">The cooperative that sends the invitation.</param>
    /// <param name="email">The email address of the invited agronomist.</param>
    public AgronomistInvitation(long cooperativeId, string email)
    {
        CooperativeId = cooperativeId;
        Email = email;
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="AgronomistInvitation" /> entity from a command.
    /// </summary>
    /// <param name="command">The command carrying the data of the new invitation.</param>
    public AgronomistInvitation(InviteAgronomistCommand command)
        : this(command.CooperativeId, new EmailAddress(command.Email).Address)
    {
    }

    /// <summary>
    ///     Gets the unique identifier of the invitation.
    /// </summary>
    public AgronomistInvitationId Id { get; }

    /// <summary>
    ///     Gets the cooperative that sent the invitation.
    /// </summary>
    public CooperativeId CooperativeId { get; private set; }

    /// <summary>
    ///     Gets the email address of the invited agronomist.
    /// </summary>
    public string Email { get; private set; }

    /// <summary>
    ///     Gets the state of the invitation.
    /// </summary>
    public EInvitationStatus Status { get; private set; } = EInvitationStatus.Pending;

    /// <summary>
    ///     Gets the instant the invitation was sent.
    /// </summary>
    public DateTime SentAt { get; private set; } = DateTime.UtcNow;

    /// <summary>
    ///     Marks the invitation as accepted.
    /// </summary>
    /// <returns>The updated invitation.</returns>
    public string InvitationToken { get; private set; } = Guid.NewGuid().ToString();
    public long? AgronomistUserId { get; private set; }

    public AgronomistInvitation Accept(long agronomistUserId)
    {
        if (agronomistUserId <= 0) throw new ArgumentException("Agronomist id must be positive.");
        if (Status != EInvitationStatus.Pending) throw new InvalidOperationException("Only pending invitations can be accepted.");
        AgronomistUserId = agronomistUserId;
        Status = EInvitationStatus.Accepted;
        return this;
    }

    /// <summary>
    ///     Marks the invitation as expired.
    /// </summary>
    /// <returns>The updated invitation.</returns>
    public AgronomistInvitation Expire()
    {
        Status = EInvitationStatus.Expired;
        return this;
    }
}
