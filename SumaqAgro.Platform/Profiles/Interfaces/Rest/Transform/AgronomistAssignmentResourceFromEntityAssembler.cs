using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming an <see cref="AgronomistAssignment" /> aggregate into an
///     <see cref="AgronomistAssignmentResource" />.
/// </summary>
public static class AgronomistAssignmentResourceFromEntityAssembler
{
    /// <summary>
    ///     Converts the aggregate to its resource representation.
    /// </summary>
    /// <param name="entity">The aggregate to convert. Must not be null.</param>
    /// <returns>An <see cref="AgronomistAssignmentResource" /> representing the provided assignment.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the entity is null.</exception>
    public static AgronomistAssignmentResource ToResourceFromEntity(AgronomistAssignment entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var history = entity.History
            .OrderBy(entry => entry.EndedAt)
            .Select(entry => new AssignmentHistoryEntryResource(entry.AgronomistUserId, entry.AssignedAt,
                entry.EndedAt))
            .ToArray();

        return new AgronomistAssignmentResource(entity.Id.Value, entity.CooperativeId, entity.AgronomistUserId,
            entity.PlotId, entity.AssignedAt, entity.Active, history);
    }
}
