namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

public record CooperativeMemberResource(
    long Id,
    long CooperativeId,
    string Dni,
    string FirstName,
    string LastName,
    string FullName,
    string Community,
    DateOnly JoinedAt,
    bool Active,
    long? UserId);
