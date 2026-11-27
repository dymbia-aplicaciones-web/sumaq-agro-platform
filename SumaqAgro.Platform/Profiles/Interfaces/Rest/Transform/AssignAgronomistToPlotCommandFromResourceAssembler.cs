using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming an <see cref="AssignAgronomistToPlotResource" /> into an
///     <see cref="AssignAgronomistToPlotCommand" />.
/// </summary>
public static class AssignAgronomistToPlotCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the resource to a command.
    /// </summary>
    /// <param name="resource">The resource to convert. Must not be null.</param>
    /// <returns>A new <see cref="AssignAgronomistToPlotCommand" /> instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the resource is null.</exception>
    public static AssignAgronomistToPlotCommand ToCommandFromResource(AssignAgronomistToPlotResource resource)
    {
        ArgumentNullException.ThrowIfNull(resource);
        return new AssignAgronomistToPlotCommand(resource.CooperativeId, resource.AgronomistUserId, resource.PlotId);
    }
}
