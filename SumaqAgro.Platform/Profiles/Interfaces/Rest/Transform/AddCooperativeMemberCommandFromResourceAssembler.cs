using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming an <see cref="AddCooperativeMemberResource" /> into an
///     <see cref="AddCooperativeMemberCommand" />.
/// </summary>
public static class AddCooperativeMemberCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the resource to a command.
    /// </summary>
    /// <param name="cooperativeId">The cooperative that gains the member.</param>
    /// <param name="resource">The resource to convert. Must not be null.</param>
    /// <returns>A new <see cref="AddCooperativeMemberCommand" /> instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the resource is null.</exception>
    public static AddCooperativeMemberCommand ToCommandFromResource(long cooperativeId,
        AddCooperativeMemberResource resource)
    {
        ArgumentNullException.ThrowIfNull(resource);
        return new AddCooperativeMemberCommand(cooperativeId, new Dni(resource.Dni), resource.FirstName,
            resource.LastName, resource.Community, resource.JoinedAt, resource.UserId);
    }
}
