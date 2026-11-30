namespace SumaqAgro.Platform.Profiles.Domain.Model.Commands;

public record InviteAgronomistCommand(long CooperativeId, string Email, long DirectorUserId);
