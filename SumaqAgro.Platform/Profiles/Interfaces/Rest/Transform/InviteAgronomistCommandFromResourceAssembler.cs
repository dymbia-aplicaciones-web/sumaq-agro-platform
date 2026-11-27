using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming an <see cref="InviteAgronomistResource" /> into an
///     <see cref="InviteAgronomistCommand" />.
/// </summary>
public static class InviteAgronomistCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the resource to a command.
    /// </summary>
    /// <param name="cooperativeId">The cooperative that sends the invitation.</param>
    /// <param name="resource">The resource to convert. Must not be null.</param>
    /// <returns>A new <see cref="InviteAgronomistCommand" /> instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the resource is null.</exception>
    public static InviteAgronomistCommand ToCommandFromResource(long cooperativeId,
        InviteAgronomistResource resource)
    {
        ArgumentNullException.ThrowIfNull(resource);
        return new InviteAgronomistCommand(cooperativeId, resource.Email);
    }
}
