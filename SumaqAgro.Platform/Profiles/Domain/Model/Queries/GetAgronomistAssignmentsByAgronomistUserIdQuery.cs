namespace SumaqAgro.Platform.Profiles.Domain.Model.Queries;

/// <summary>
///     Query to get the active assignments of an agronomist.
/// </summary>
/// <param name="AgronomistUserId">The IAM account of the agronomist.</param>
public record GetAgronomistAssignmentsByAgronomistUserIdQuery(long AgronomistUserId);
