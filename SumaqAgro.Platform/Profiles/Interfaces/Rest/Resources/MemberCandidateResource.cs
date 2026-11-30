namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

public record MemberCandidateResource(
    long UserId,
    string Email,
    string FirstName,
    string LastName,
    string? Dni,
    string? PhoneNumber,
    bool AlreadyMember);
