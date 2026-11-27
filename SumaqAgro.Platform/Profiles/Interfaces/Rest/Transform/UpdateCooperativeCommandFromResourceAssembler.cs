using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming an <see cref="UpdateCooperativeResource" /> into an
///     <see cref="UpdateCooperativeCommand" />.
/// </summary>
public static class UpdateCooperativeCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the resource to a command.
    /// </summary>
    /// <param name="cooperativeId">The cooperative to update.</param>
    /// <param name="resource">The resource to convert. Must not be null.</param>
    /// <returns>A new <see cref="UpdateCooperativeCommand" /> instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the resource is null.</exception>
    public static UpdateCooperativeCommand ToCommandFromResource(long cooperativeId,
        UpdateCooperativeResource resource)
    {
        ArgumentNullException.ThrowIfNull(resource);
        return new UpdateCooperativeCommand(cooperativeId, new Ruc(resource.Ruc), resource.BusinessName,
            resource.Region, resource.ManagerUserId);
    }
}
