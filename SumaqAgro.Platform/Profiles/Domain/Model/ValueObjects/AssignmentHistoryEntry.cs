namespace SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;

/// <summary>
///     Records a past agronomist of an assignment and the period they covered.
/// </summary>
/// <param name="AgronomistUserId">The identifier of the agronomist that held the assignment.</param>
/// <param name="AssignedAt">The instant the agronomist took the plot.</param>
/// <param name="EndedAt">The instant the agronomist was replaced.</param>
public record AssignmentHistoryEntry(long AgronomistUserId, DateTime AssignedAt, DateTime EndedAt);
