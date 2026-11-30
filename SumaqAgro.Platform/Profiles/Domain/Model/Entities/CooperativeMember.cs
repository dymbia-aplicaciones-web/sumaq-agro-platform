using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Profiles.Domain.Model.Entities;

/// <summary>
///     Represents a producer that belongs to a cooperative.
/// </summary>
public class CooperativeMember
{
    /// <summary>
    ///     Parameterless constructor required by the persistence layer.
    /// </summary>
    private CooperativeMember() { Dni = string.Empty; Name = null!; Community = string.Empty; }

    /// <summary>
    ///     Initializes a new instance of the <see cref="CooperativeMember" /> entity.
    /// </summary>
    /// <param name="cooperativeId">The cooperative the member belongs to.</param>
    /// <param name="dni">The national identity document of the member.</param>
    /// <param name="firstName">The given names of the member.</param>
    /// <param name="lastName">The family names of the member.</param>
    /// <param name="community">The community the member farms in.</param>
    /// <param name="joinedAt">The day the member joined the cooperative.</param>
    /// <param name="userId">The IAM account linked to the member, when it exists.</param>
    public CooperativeMember(long cooperativeId, string dni, string firstName, string lastName, string community,
        DateOnly joinedAt, long? userId = null)
    {
        CooperativeId = cooperativeId;
        Dni = new ValueObjects.Dni(dni).Value;
        if (userId is <= 0) throw new ArgumentException("User id must be positive.");
        Name = new PersonName(firstName, lastName);
        Community = community;
        JoinedAt = joinedAt;
        UserId = userId;
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="CooperativeMember" /> entity from a command.
    /// </summary>
    /// <param name="command">The command carrying the data of the new member.</param>
    public CooperativeMember(AddCooperativeMemberCommand command)
        : this(command.CooperativeId, command.Dni.Value, command.FirstName.Trim(), command.LastName.Trim(),
            command.Community.Trim(), command.JoinedAt ?? DateOnly.FromDateTime(DateTime.Today), command.UserId)
    {
    }

    /// <summary>
    ///     Gets the unique identifier of the member.
    /// </summary>
    public CooperativeMemberId Id { get; }

    /// <summary>
    ///     Gets the cooperative the member belongs to.
    /// </summary>
    public CooperativeId CooperativeId { get; private set; }

    /// <summary>
    ///     Gets the IAM account linked to the member, when it exists.
    /// </summary>
    public bool Active { get; private set; } = true;
    public void Deactivate() => Active = false;

    public long? UserId { get; private set; }

    /// <summary>
    ///     Gets the national identity document of the member.
    /// </summary>
    public string Dni { get; private set; }

    /// <summary>
    ///     Gets the name of the member.
    /// </summary>
    public PersonName Name { get; private set; }

    /// <summary>
    ///     Gets the given names of the member.
    /// </summary>
    public string FirstName => Name.FirstName;

    /// <summary>
    ///     Gets the family names of the member.
    /// </summary>
    public string LastName => Name.LastName;

    /// <summary>
    ///     Gets the community the member farms in.
    /// </summary>
    public string Community { get; private set; }

    /// <summary>
    ///     Gets the day the member joined the cooperative.
    /// </summary>
    public DateOnly JoinedAt { get; private set; }

    /// <summary>
    ///     Links an IAM account to the member.
    /// </summary>
    /// <param name="userId">The identifier of the IAM account.</param>
    /// <returns>The updated member.</returns>
    public CooperativeMember LinkAccount(long userId)
    {
        if (!Active || UserId is not null) throw new InvalidOperationException("The member is inactive or already linked.");
        if (userId <= 0) throw new ArgumentException("User id must be positive.");
        UserId = userId;
        return this;
    }
}
