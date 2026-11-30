namespace SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;

/// <summary>
///     Records a past agronomist of an assignment and the period they covered.
/// </summary>
/// <param name="AgronomistUserId">The identifier of the agronomist that held the assignment.</param>
/// <param name="AssignedAt">The instant the agronomist took the plot.</param>
/// <param name="EndedAt">The instant the agronomist was replaced.</param>
public record AssignmentHistoryEntry
{
    public AssignmentHistoryEntry(long agronomistUserId, DateTime assignedAt, DateTime endedAt)
    {
        if (agronomistUserId <= 0) throw new ArgumentException("Agronomist id must be positive.");
        if (endedAt < assignedAt) throw new ArgumentException("The period cannot end before it starts.");
        AgronomistUserId = agronomistUserId;
        AssignedAt = assignedAt;
        EndedAt = endedAt;
    }

    public long AgronomistUserId { get; }
    public DateTime AssignedAt { get; }
    public DateTime EndedAt { get; }
}
