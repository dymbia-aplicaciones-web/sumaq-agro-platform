namespace SumaqAgro.Platform.Profiles.Domain.Model.Commands;

public record LinkCooperativeMemberAccountCommand(long CooperativeId, long MemberId, string Email, long DirectorUserId);
