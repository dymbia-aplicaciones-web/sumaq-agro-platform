using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Domain.Model.Events;
using SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Shared.Domain.Model.Aggregates.Internal;

namespace SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;

/// <summary>
///     Represents the AgronomistAssignment aggregate root within the Profiles bounded context.
/// </summary>
/// <remarks>
///     Links the agronomist of a cooperative to a field plot, and keeps the history of past agronomists.
/// </remarks>
public partial class AgronomistAssignment : AggregateRoot
{
    /// <summary>
    ///     Parameterless constructor required by the persistence layer.
    /// </summary>
    public AgronomistAssignment() : this(0, 0, 0)
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="AgronomistAssignment" /> aggregate.
    /// </summary>
    /// <param name="cooperativeId">The cooperative the assignment belongs to.</param>
    /// <param name="agronomistUserId">The IAM account of the agronomist.</param>
    /// <param name="plotId">The field plot covered by the assignment.</param>
    public AgronomistAssignment(long cooperativeId, long agronomistUserId, long plotId)
    {
        CooperativeId = cooperativeId;
        AgronomistUserId = agronomistUserId;
        PlotId = plotId;
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="AgronomistAssignment" /> aggregate from a command.
    /// </summary>
    /// <param name="command">The command carrying the data of the new assignment.</param>
    public AgronomistAssignment(AssignAgronomistToPlotCommand command, long producerUserId)
        : this(command.CooperativeId, command.AgronomistUserId, command.PlotId)
    {
        ProducerUserId = producerUserId;
        AddDomainEvent(new AgronomistAssignedToPlotEvent(Id, AgronomistUserId, PlotId));
    }

    /// <summary>
    ///     Gets the unique identifier of the assignment.
    /// </summary>
    public AgronomistAssignmentId Id { get; }

    /// <summary>
    ///     Gets the cooperative the assignment belongs to.
    /// </summary>
    public long CooperativeId { get; private set; }

    /// <summary>
    ///     Gets the IAM account of the agronomist currently covering the plot.
    /// </summary>
    public long AgronomistUserId { get; private set; }

    /// <summary>
    ///     Gets the field plot covered by the assignment.
    /// </summary>
    public long ProducerUserId { get; private set; }
    public void Deactivate() => Active = false;

    public long PlotId { get; private set; }

    /// <summary>
    ///     Gets the instant the current agronomist took the plot.
    /// </summary>
    public DateTime AssignedAt { get; private set; } = DateTime.UtcNow;

    /// <summary>
    ///     Gets a value indicating whether the assignment is still in force.
    /// </summary>
    public bool Active { get; private set; } = true;

    /// <summary>
    ///     Gets the agronomists that covered the plot before the current one.
    /// </summary>
    public List<AssignmentHistoryEntry> History { get; private set; } = [];

    /// <summary>
    ///     Replaces the agronomist of the assignment, keeping the previous one in the history.
    /// </summary>
    /// <param name="agronomistUserId">The IAM account of the new agronomist.</param>
    /// <param name="now">The current UTC instant.</param>
    /// <returns>The updated assignment.</returns>
    public AgronomistAssignment Reassign(long agronomistUserId, DateTime now)
    {
        if (AgronomistUserId == agronomistUserId && Active) return this;
        if (agronomistUserId <= 0) throw new ArgumentException("Agronomist id must be positive.");

        History.Add(new AssignmentHistoryEntry(AgronomistUserId, AssignedAt, now));
        AgronomistUserId = agronomistUserId;
        AssignedAt = now;
        Active = true;
        AddDomainEvent(new AgronomistAssignedToPlotEvent(Id, AgronomistUserId, PlotId));
        return this;
    }
}
