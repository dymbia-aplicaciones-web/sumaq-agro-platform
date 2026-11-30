namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

/// <summary>
///     Past agronomist of an assignment, for the REST API.
/// </summary>
/// <param name="AgronomistUserId">The IAM account of the agronomist that held the assignment.</param>
/// <param name="AssignedAt">The instant the agronomist took the plot.</param>
/// <param name="EndedAt">The instant the agronomist was replaced.</param>
public record AssignmentHistoryEntryResource(
    long AgronomistUserId,
    DateTime AssignedAt,
    DateTime EndedAt);
