using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming a <see cref="ReassignAgronomistResource" /> into a
///     <see cref="ReassignAgronomistToPlotCommand" />.
/// </summary>
public static class ReassignAgronomistCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the resource to a command.
    /// </summary>
    /// <param name="agronomistAssignmentId">The assignment to reassign.</param>
    /// <param name="resource">The resource to convert. Must not be null.</param>
    /// <returns>A new <see cref="ReassignAgronomistToPlotCommand" /> instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the resource is null.</exception>
    public static ReassignAgronomistToPlotCommand ToCommandFromResource(long agronomistAssignmentId,
        ReassignAgronomistResource resource)
    {
        ArgumentNullException.ThrowIfNull(resource);
        return new ReassignAgronomistToPlotCommand(agronomistAssignmentId, resource.AgronomistUserId);
    }
}
