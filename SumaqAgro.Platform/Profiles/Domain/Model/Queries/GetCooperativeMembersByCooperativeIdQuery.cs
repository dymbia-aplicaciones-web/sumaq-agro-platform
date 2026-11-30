namespace SumaqAgro.Platform.Profiles.Domain.Model.Queries;

/// <summary>
///     Query to get the members of a cooperative.
/// </summary>
/// <param name="CooperativeId">The identifier of the cooperative.</param>
public record GetCooperativeMembersByCooperativeIdQuery(long CooperativeId);
