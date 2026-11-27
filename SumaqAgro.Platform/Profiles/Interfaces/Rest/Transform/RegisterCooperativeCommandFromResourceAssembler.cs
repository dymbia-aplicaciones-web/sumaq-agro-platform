using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming a <see cref="RegisterCooperativeResource" /> into a
///     <see cref="RegisterCooperativeCommand" />.
/// </summary>
public static class RegisterCooperativeCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the resource to a command.
    /// </summary>
    /// <param name="resource">The resource to convert. Must not be null.</param>
    /// <returns>A new <see cref="RegisterCooperativeCommand" /> instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the resource is null.</exception>
    public static RegisterCooperativeCommand ToCommandFromResource(RegisterCooperativeResource resource)
    {
        ArgumentNullException.ThrowIfNull(resource);
        return new RegisterCooperativeCommand(new Ruc(resource.Ruc), resource.BusinessName, resource.Region,
            resource.ManagerUserId);
    }
}
