namespace SumaqAgro.Platform.Profiles.Domain.Model.Commands;

/// <summary>
///     Command to replace the agronomist of an existing assignment.
/// </summary>
/// <param name="AgronomistAssignmentId">The assignment to reassign.</param>
/// <param name="AgronomistUserId">The IAM account of the new agronomist.</param>
public record ReassignAgronomistToPlotCommand(long AgronomistAssignmentId, long AgronomistUserId);
