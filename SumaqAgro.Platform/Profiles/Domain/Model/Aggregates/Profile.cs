using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Domain.Model.Events;
using SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Shared.Domain.Model.Aggregates.Internal;

namespace SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;

/// <summary>
///     Represents the Profile aggregate root within the Profiles bounded context.
/// </summary>
/// <remarks>
///     Holds the personal data of the owner of an IAM account.
/// </remarks>
public partial class Profile : AggregateRoot
{
    /// <summary>
    ///     Parameterless constructor required by the persistence layer.
    /// </summary>
    private Profile() { Name = null!; }

    /// <summary>
    ///     Initializes a new instance of the <see cref="Profile" /> aggregate.
    /// </summary>
    /// <param name="userId">The identifier of the IAM account that owns the profile.</param>
    /// <param name="firstName">The given names.</param>
    /// <param name="lastName">The family names.</param>
    public Profile(long userId, string firstName, string lastName)
    {
        UserId = userId;
        Name = new PersonName(firstName, lastName);
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="Profile" /> aggregate from a command.
    /// </summary>
    /// <param name="command">The command carrying the data of the new profile.</param>
    public Profile(CreateProfileCommand command) : this(command.UserId, command.FirstName, command.LastName)
    {
    }

    /// <summary>
    ///     Gets the unique identifier of the profile.
    /// </summary>
    public ProfileId Id { get; }

    /// <summary>
    ///     Gets the identifier of the IAM account that owns the profile.
    /// </summary>
    public long UserId { get; private set; }

    /// <summary>
    ///     Gets the name of the profile owner.
    /// </summary>
    public PersonName Name { get; private set; }

    /// <summary>
    ///     Gets the given names of the profile owner.
    /// </summary>
    public string FirstName => Name.FirstName;

    /// <summary>
    ///     Gets the family names of the profile owner.
    /// </summary>
    public string LastName => Name.LastName;

    /// <summary>
    ///     Gets the phone number of the profile owner, when given.
    /// </summary>
    public string? Dni { get; private set; }

    public string? PhoneNumber { get; private set; }

    /// <summary>
    ///     Gets the photo of the profile owner, when given.
    /// </summary>
    public string? PhotoUrl { get; private set; }

    /// <summary>
    ///     Gets the language the profile owner prefers to be served in.
    /// </summary>
    public EPreferredLanguage PreferredLanguage { get; private set; } = EPreferredLanguage.Es;

    /// <summary>
    ///     Replaces the editable data of the profile.
    /// </summary>
    /// <param name="command">The command carrying the new data.</param>
    /// <returns>The updated profile.</returns>
    public Profile Update(UpdateProfileCommand command)
    {
        Name = new PersonName(command.FirstName, command.LastName);
        PhoneNumber = string.IsNullOrWhiteSpace(command.PhoneNumber) ? null : new PhoneNumber(command.PhoneNumber).Value;
        if (command.PhotoUrl is not null) PhotoUrl = string.IsNullOrWhiteSpace(command.PhotoUrl) ? null : command.PhotoUrl.Trim();
        if (command.Dni is not null) Dni = command.Dni.Length == 0 ? null : new ValueObjects.Dni(command.Dni).Value;
        if (Enum.TryParse<EPreferredLanguage>(command.Language, true, out var language))
            PreferredLanguage = language;

        AddDomainEvent(new ProfileUpdatedEvent(Id, UserId, Name.FullName));
        return this;
    }
}
