using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Domain.Model.Entities;
using SumaqAgro.Platform.Profiles.Domain.Model.Events;
using SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Shared.Domain.Model.Aggregates.Internal;

namespace SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;

/// <summary>
///     Represents the Cooperative aggregate root within the Profiles bounded context.
/// </summary>
/// <remarks>
///     Groups the producers of a region under a director account, and owns the member list
///     and the agronomist invitations.
/// </remarks>
public partial class Cooperative : AggregateRoot
{
    /// <summary>
    ///     Parameterless constructor required by the persistence layer.
    /// </summary>
    private Cooperative() { Ruc = string.Empty; BusinessName = string.Empty; Region = string.Empty; }

    /// <summary>
    ///     Initializes a new instance of the <see cref="Cooperative" /> aggregate.
    /// </summary>
    /// <param name="ruc">The tax identifier of the cooperative.</param>
    /// <param name="businessName">The registered name of the cooperative.</param>
    /// <param name="region">The region the cooperative operates in.</param>
    /// <param name="managerUserId">The IAM account of the director.</param>
    public Cooperative(string ruc, string businessName, string region, long managerUserId)
    {
        Ruc = new ValueObjects.Ruc(ruc).Value;
        ArgumentException.ThrowIfNullOrWhiteSpace(businessName);
        ArgumentException.ThrowIfNullOrWhiteSpace(region);
        BusinessName = businessName;
        Region = region;
        ManagerUserId = managerUserId;
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="Cooperative" /> aggregate from a command.
    /// </summary>
    /// <param name="command">The command carrying the data of the new cooperative.</param>
    public Cooperative(RegisterCooperativeCommand command)
        : this(command.Ruc.Value, command.Name.Trim(), command.Region.Trim(), command.ManagerUserId)
    {
        InstitutionalEmail = string.IsNullOrWhiteSpace(command.InstitutionalEmail) ? null : new EmailAddress(command.InstitutionalEmail).Address;
        LegalRepresentative = Optional(command.LegalRepresentative);
        HeadquartersAddress = Optional(command.HeadquartersAddress);
        SwitchboardPhone = string.IsNullOrWhiteSpace(command.SwitchboardPhone) ? null : new PhoneNumber(command.SwitchboardPhone).Value;
        AddDomainEvent(new CooperativeRegisteredEvent(Id, Ruc, ManagerUserId));
    }

    /// <summary>
    ///     Gets the unique identifier of the cooperative.
    /// </summary>
    public CooperativeId Id { get; }

    /// <summary>
    ///     Gets the tax identifier of the cooperative.
    /// </summary>
    public string Ruc { get; private set; }

    /// <summary>
    ///     Gets the registered name of the cooperative.
    /// </summary>
    public string BusinessName { get; private set; }

    /// <summary>
    ///     Gets the region the cooperative operates in.
    /// </summary>
    public string Region { get; private set; }

    /// <summary>
    ///     Gets the IAM account of the director of the cooperative.
    /// </summary>
    public string? InstitutionalEmail { get; private set; }
    public string? LegalRepresentative { get; private set; }
    public string? HeadquartersAddress { get; private set; }
    public string? SwitchboardPhone { get; private set; }
    private static string? Optional(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    public bool HasActiveMember(long userId) => Members.Any(m => m.Active && m.UserId == userId);
    public bool HasAgronomistInTeam(long userId) => Invitations.Any(i => i.Status == EInvitationStatus.Accepted && i.AgronomistUserId == userId);

    public long ManagerUserId { get; private set; }

    /// <summary>
    ///     Gets the members of the cooperative.
    /// </summary>
    public ICollection<CooperativeMember> Members { get; } = new List<CooperativeMember>();

    /// <summary>
    ///     Gets the agronomist invitations sent by the cooperative.
    /// </summary>
    public ICollection<AgronomistInvitation> Invitations { get; } = new List<AgronomistInvitation>();

    /// <summary>
    ///     Replaces the editable data of the cooperative.
    /// </summary>
    /// <param name="command">The command carrying the new data.</param>
    /// <returns>The updated cooperative.</returns>
    public Cooperative Update(UpdateCooperativeCommand command)
    {
        Ruc = command.Ruc.Value;
        BusinessName = command.Name.Trim();
        Region = command.Region.Trim();
        InstitutionalEmail = new EmailAddress(command.InstitutionalEmail).Address;
        ArgumentException.ThrowIfNullOrWhiteSpace(command.LegalRepresentative);
        ArgumentException.ThrowIfNullOrWhiteSpace(command.HeadquartersAddress);
        LegalRepresentative = command.LegalRepresentative.Trim();
        HeadquartersAddress = command.HeadquartersAddress.Trim();
        SwitchboardPhone = new PhoneNumber(command.SwitchboardPhone).Value;
        return this;
    }

    /// <summary>
    ///     Adds a member to the cooperative.
    /// </summary>
    /// <param name="member">The member to add.</param>
    /// <returns>The added member.</returns>
    public CooperativeMember AddMember(CooperativeMember member)
    {
        if (Members.Any(m => m.Dni == member.Dni || (member.UserId != null && m.UserId == member.UserId)))
            throw new ArgumentException("A member with this DNI or account already exists.");
        Members.Add(member);
        AddDomainEvent(new CooperativeMemberAddedEvent(Id, member.Dni, member.UserId));
        return member;
    }

    /// <summary>
    ///     Records an agronomist invitation sent by the cooperative.
    /// </summary>
    /// <param name="invitation">The invitation to record.</param>
    /// <returns>The recorded invitation.</returns>
    public AgronomistInvitation Invite(AgronomistInvitation invitation)
    {
        if (Invitations.Any(i => i.Status != EInvitationStatus.Expired && i.Email == invitation.Email))
            throw new ArgumentException("This agronomist was already invited.");
        Invitations.Add(invitation);
        AddDomainEvent(new AgronomistInvitedEvent(Id, invitation.Email, invitation.InvitationToken, invitation.AgronomistUserId is not null));
        return invitation;
    }
}
