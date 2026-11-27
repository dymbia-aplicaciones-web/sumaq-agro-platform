namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

/// <summary>
///     Profile resource for the REST API.
/// </summary>
/// <param name="Id">The identifier of the profile.</param>
/// <param name="UserId">The IAM account that owns the profile.</param>
/// <param name="FirstName">The given names.</param>
/// <param name="LastName">The family names.</param>
/// <param name="PhoneNumber">The phone number, when visible to the caller.</param>
/// <param name="PhotoUrl">The photo, when given.</param>
/// <param name="PreferredLanguage">The preferred language.</param>
public record ProfileResource(
    long Id,
    long UserId,
    string FirstName,
    string LastName,
    string? PhoneNumber,
    string? PhotoUrl,
    string PreferredLanguage);
