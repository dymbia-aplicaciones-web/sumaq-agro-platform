namespace SumaqAgro.Platform.Profiles.Domain.Model.Queries;

/// <summary>
///     Query to get the agronomist assignments of a cooperative.
/// </summary>
/// <param name="CooperativeId">The identifier of the cooperative.</param>
public record GetAgronomistAssignmentsByCooperativeQuery(long CooperativeId);
