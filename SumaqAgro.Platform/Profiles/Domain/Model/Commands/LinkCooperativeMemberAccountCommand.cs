namespace SumaqAgro.Platform.Profiles.Domain.Model.Commands;

/// <summary>
///     Command to link an IAM account to an existing cooperative member.
/// </summary>
/// <param name="CooperativeId">The cooperative the member belongs to.</param>
/// <param name="MemberId">The member to link.</param>
/// <param name="UserId">The IAM account to link.</param>
public record LinkCooperativeMemberAccountCommand(long CooperativeId, long MemberId, long UserId);
