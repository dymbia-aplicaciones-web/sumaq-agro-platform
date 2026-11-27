namespace SumaqAgro.Platform.Profiles.Domain.Model.Queries;

/// <summary>
///     Query to get an agronomist assignment by its identifier.
/// </summary>
/// <param name="AgronomistAssignmentId">The identifier of the assignment to find.</param>
public record GetAgronomistAssignmentByIdQuery(long AgronomistAssignmentId);
