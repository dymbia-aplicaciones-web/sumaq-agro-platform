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
    public Cooperative() : this(string.Empty, string.Empty, string.Empty, 0)
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="Cooperative" /> aggregate.
    /// </summary>
    /// <param name="ruc">The tax identifier of the cooperative.</param>
    /// <param name="businessName">The registered name of the cooperative.</param>
    /// <param name="region">The region the cooperative operates in.</param>
    /// <param name="managerUserId">The IAM account of the director.</param>
    public Cooperative(string ruc, string businessName, string region, long managerUserId)
    {
        Ruc = ruc;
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
        ManagerUserId = command.ManagerUserId;
        return this;
    }

    /// <summary>
    ///     Adds a member to the cooperative.
    /// </summary>
    /// <param name="member">The member to add.</param>
    /// <returns>The added member.</returns>
    public CooperativeMember AddMember(CooperativeMember member)
    {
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
        Invitations.Add(invitation);
        AddDomainEvent(new AgronomistInvitedEvent(Id, invitation.Email));
        return invitation;
    }
}
