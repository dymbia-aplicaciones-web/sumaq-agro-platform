namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

public record AgronomistAssignmentResource(
    long Id,
    long CooperativeId,
    long AgronomistUserId,
    long PlotId,
    long ProducerUserId,
    DateTime AssignedAt,
    bool Active,
    string Status,
    IEnumerable<AssignmentHistoryEntryResource> History);
