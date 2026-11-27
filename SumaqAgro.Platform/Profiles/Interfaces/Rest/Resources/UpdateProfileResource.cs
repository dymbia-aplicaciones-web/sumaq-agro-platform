using System.ComponentModel.DataAnnotations;

namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

/// <summary>
///     Update profile resource for the REST API.
/// </summary>
/// <param name="FirstName">The given names.</param>
/// <param name="LastName">The family names.</param>
/// <param name="PhoneNumber">The phone number, when given.</param>
/// <param name="PhotoUrl">The photo, when given.</param>
/// <param name="PreferredLanguage">The preferred language, when given.</param>
public record UpdateProfileResource(
    [property: Required, StringLength(100)] string FirstName,
    [property: Required, StringLength(100)] string LastName,
    [property: StringLength(15)] string? PhoneNumber,
    string? PhotoUrl,
    [property: RegularExpression(@"(?i)^(ES|EN|QU|\s*)$")] string? PreferredLanguage);
