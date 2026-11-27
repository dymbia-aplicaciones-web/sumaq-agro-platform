using SumaqAgro.Platform.Iam.Domain.Model.Commands;
using SumaqAgro.Platform.Iam.Interfaces.Rest.Resources;

namespace SumaqAgro.Platform.Iam.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming a <see cref="RequestPasswordResetResource" /> into a
///     <see cref="RequestPasswordResetCommand" />.
/// </summary>
public static class RequestPasswordResetCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts a <see cref="RequestPasswordResetResource" /> to a <see cref="RequestPasswordResetCommand" />.
    /// </summary>
    /// <param name="resource">The resource to convert. Must not be null.</param>
    /// <returns>A new <see cref="RequestPasswordResetCommand" /> instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the resource is null.</exception>
    public static RequestPasswordResetCommand ToCommandFromResource(RequestPasswordResetResource resource)
    {
        ArgumentNullException.ThrowIfNull(resource);
        return new RequestPasswordResetCommand(resource.Email);
    }
}
