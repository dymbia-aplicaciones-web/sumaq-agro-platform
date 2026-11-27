namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

/// <summary>
///     Agronomist assignment resource for the REST API.
/// </summary>
/// <param name="Id">The identifier of the assignment.</param>
/// <param name="CooperativeId">The cooperative the assignment belongs to.</param>
/// <param name="AgronomistUserId">The IAM account of the current agronomist.</param>
/// <param name="PlotId">The field plot covered by the assignment.</param>
/// <param name="AssignedAt">The instant the current agronomist took the plot.</param>
/// <param name="Active">Whether the assignment is still in force.</param>
/// <param name="History">The agronomists that covered the plot before the current one.</param>
public record AgronomistAssignmentResource(
    long Id,
    long CooperativeId,
    long AgronomistUserId,
    long PlotId,
    DateTime AssignedAt,
    bool Active,
    IReadOnlyList<AssignmentHistoryEntryResource> History);
