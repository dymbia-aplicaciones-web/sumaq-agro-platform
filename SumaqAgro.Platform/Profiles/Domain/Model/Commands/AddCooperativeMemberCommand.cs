namespace SumaqAgro.Platform.Profiles.Domain.Model.Commands;

public record AddCooperativeMemberCommand(long CooperativeId, ValueObjects.Dni Dni, string FirstName, string LastName, string Community, DateOnly? JoinedAt, long? UserId = null, string? Email = null, long DirectorUserId = 0);
