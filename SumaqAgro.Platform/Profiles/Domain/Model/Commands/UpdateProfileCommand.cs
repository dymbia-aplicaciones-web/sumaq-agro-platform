namespace SumaqAgro.Platform.Profiles.Domain.Model.Commands;

/// <summary>
///     Command to replace the editable data of a profile.
/// </summary>
/// <param name="UserId">The IAM account that owns the profile.</param>
/// <param name="FirstName">The given names.</param>
/// <param name="LastName">The family names.</param>
/// <param name="PhoneNumber">The phone number, when given.</param>
/// <param name="PhotoUrl">The photo, when given.</param>
/// <param name="Language">The preferred language, when given.</param>
public record UpdateProfileCommand(
    long UserId,
    string FirstName,
    string LastName,
    string? PhoneNumber,
    string? PhotoUrl,
    string? Language);
