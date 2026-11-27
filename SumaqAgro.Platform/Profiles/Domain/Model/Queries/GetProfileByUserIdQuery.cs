namespace SumaqAgro.Platform.Profiles.Domain.Model.Queries;

/// <summary>
///     Query to get the profile of an IAM account.
/// </summary>
/// <param name="UserId">The identifier of the IAM account.</param>
public record GetProfileByUserIdQuery(long UserId);
