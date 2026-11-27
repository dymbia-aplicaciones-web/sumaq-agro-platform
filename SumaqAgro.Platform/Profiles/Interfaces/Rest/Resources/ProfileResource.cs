namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

public record ProfileResource(
    long Id,
    long UserId,
    string FirstName,
    string LastName,
    string FullName,
    string? Email,
    string? PhoneNumber,
    string? PhotoUrl,
    string PreferredLanguage,
    string? Dni);
