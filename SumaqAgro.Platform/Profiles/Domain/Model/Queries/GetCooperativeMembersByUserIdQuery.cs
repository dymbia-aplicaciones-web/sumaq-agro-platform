namespace SumaqAgro.Platform.Profiles.Domain.Model.Queries;

/// <summary>
///     Query to get the memberships of an account.
/// </summary>
/// <param name="UserId">The IAM account of the member.</param>
public record GetCooperativeMembersByUserIdQuery(long UserId);
