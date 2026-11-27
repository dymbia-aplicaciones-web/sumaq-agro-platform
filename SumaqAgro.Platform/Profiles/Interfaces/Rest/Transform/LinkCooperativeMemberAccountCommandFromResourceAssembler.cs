using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming a <see cref="LinkCooperativeMemberAccountResource" /> into a
///     <see cref="LinkCooperativeMemberAccountCommand" />.
/// </summary>
public static class LinkCooperativeMemberAccountCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the resource to a command.
    /// </summary>
    /// <param name="cooperativeId">The cooperative the member belongs to.</param>
    /// <param name="memberId">The member to link.</param>
    /// <param name="resource">The resource to convert. Must not be null.</param>
    /// <returns>A new <see cref="LinkCooperativeMemberAccountCommand" /> instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the resource is null.</exception>
    public static LinkCooperativeMemberAccountCommand ToCommandFromResource(long cooperativeId, long memberId,
        LinkCooperativeMemberAccountResource resource)
    {
        ArgumentNullException.ThrowIfNull(resource);
        return new LinkCooperativeMemberAccountCommand(cooperativeId, memberId, resource.UserId);
    }
}
