using SumaqAgro.Platform.Iam.Domain.Model.Commands;
using SumaqAgro.Platform.Iam.Interfaces.Rest.Resources;

namespace SumaqAgro.Platform.Iam.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming a <see cref="ResetPasswordResource" /> into a
///     <see cref="ResetPasswordCommand" />.
/// </summary>
public static class ResetPasswordCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts a <see cref="ResetPasswordResource" /> to a <see cref="ResetPasswordCommand" />.
    /// </summary>
    /// <param name="resource">The resource to convert. Must not be null.</param>
    /// <returns>A new <see cref="ResetPasswordCommand" /> instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the resource is null.</exception>
    public static ResetPasswordCommand ToCommandFromResource(ResetPasswordResource resource)
    {
        ArgumentNullException.ThrowIfNull(resource);
        return new ResetPasswordCommand(resource.Token, resource.NewPassword);
    }
}
