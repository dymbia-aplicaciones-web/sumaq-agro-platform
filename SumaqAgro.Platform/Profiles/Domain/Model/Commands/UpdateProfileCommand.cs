namespace SumaqAgro.Platform.Profiles.Domain.Model.Commands;

public record UpdateProfileCommand(long ProfileId, string FirstName, string LastName, string? PhoneNumber, string? PhotoUrl, string? Language, string? Dni = null);
