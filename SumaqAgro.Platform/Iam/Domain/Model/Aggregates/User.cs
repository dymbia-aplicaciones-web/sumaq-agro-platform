using System.Text.Json.Serialization;
using SumaqAgro.Platform.Iam.Domain.Model.Entities;
using SumaqAgro.Platform.Iam.Domain.Model.Events;
using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Shared.Domain.Model.Aggregates.Internal;

namespace SumaqAgro.Platform.Iam.Domain.Model.Aggregates;

/// <summary>
///     The user aggregate root within the IAM bounded context.
/// </summary>
/// <remarks>
///     Holds the credentials of an account and the roles granted to it.
/// </remarks>
public partial class User : AggregateRoot
{
    /// <summary>
    ///     Parameterless constructor required by the persistence layer.
    /// </summary>
    public User() : this(new EmailAddress(string.Empty), string.Empty)
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="User" /> aggregate.
    /// </summary>
    /// <param name="email">The email address that identifies the account.</param>
    /// <param name="passwordHash">The already hashed password.</param>
    public User(EmailAddress email, string passwordHash)
    {
        Email = email.Value;
        PasswordHash = passwordHash;
    }

    /// <summary>
    ///     Gets the unique identifier of the user.
    /// </summary>
    public UserId Id { get; }

    /// <summary>
    ///     Gets the normalized email address of the user.
    /// </summary>
    public string Email { get; private set; }

    /// <summary>
    ///     Gets the hashed password of the user.
    /// </summary>
    [JsonIgnore]
    public string PasswordHash { get; private set; }

    /// <summary>
    ///     Gets the roles granted to the user.
    /// </summary>
    public ICollection<Role> Roles { get; } = new List<Role>();

    /// <summary>
    ///     Gets the role names of the user as exchanged by the REST contract.
    /// </summary>
    public IEnumerable<string> RoleNames => Roles.Select(role => role.ToRoleName());

    /// <summary>
    ///     Grants a role to the user when it is not granted yet.
    /// </summary>
    /// <param name="role">The role to grant.</param>
    /// <returns>The updated user.</returns>
    public User GrantRole(Role role)
    {
        ArgumentNullException.ThrowIfNull(role);
        if (Roles.All(granted => granted.Name != role.Name)) Roles.Add(role);
        return this;
    }

    /// <summary>
    ///     Tells whether the user holds the given role.
    /// </summary>
    /// <param name="role">The role to check.</param>
    /// <returns><c>true</c> when the role is granted, <c>false</c> otherwise.</returns>
    public bool HasRole(ERoles role) => Roles.Any(granted => granted.Name == role);

    /// <summary>
    ///     Replaces the password hash of the user.
    /// </summary>
    /// <param name="passwordHash">The new hashed password.</param>
    /// <returns>The updated user.</returns>
    public User UpdatePasswordHash(string passwordHash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);
        PasswordHash = passwordHash;
        return this;
    }

    /// <summary>
    ///     Records the registration of the user so the Profiles context can create the initial profile.
    /// </summary>
    /// <param name="firstName">The first name given at sign-up.</param>
    /// <param name="lastName">The last name given at sign-up.</param>
    public void RecordRegistration(string firstName, string lastName)
    {
        AddDomainEvent(new UserRegisteredEvent(Id, firstName, lastName));
    }
}
