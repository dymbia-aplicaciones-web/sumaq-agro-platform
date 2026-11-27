namespace SumaqAgro.Platform.Profiles.Domain.Model.Queries;

/// <summary>
///     Query to get the cooperatives directed by an account.
/// </summary>
/// <param name="ManagerUserId">The IAM account of the director.</param>
public record GetCooperativesByManagerUserIdQuery(long ManagerUserId);
