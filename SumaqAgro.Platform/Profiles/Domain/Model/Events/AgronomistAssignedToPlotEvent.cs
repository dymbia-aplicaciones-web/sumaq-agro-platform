using SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Shared.Domain.Model.Events;

namespace SumaqAgro.Platform.Profiles.Domain.Model.Events;

/// <summary>
///     Raised when an agronomist takes a field plot.
/// </summary>
/// <param name="AgronomistAssignmentId">The assignment that was created or reassigned.</param>
/// <param name="AgronomistUserId">The IAM account of the agronomist.</param>
/// <param name="PlotId">The field plot covered by the assignment.</param>
public record AgronomistAssignedToPlotEvent(
    AgronomistAssignmentId AgronomistAssignmentId,
    long AgronomistUserId,
    long PlotId) : IEvent;
