using SumaqAgro.Platform.Iam.Domain.Model.Commands;
using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Iam.Interfaces.Rest.Resources;

namespace SumaqAgro.Platform.Iam.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming a <see cref="SignUpResource" /> into a <see cref="SignUpCommand" />.
/// </summary>
public static class SignUpCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts a <see cref="SignUpResource" /> to a <see cref="SignUpCommand" />.
    /// </summary>
    /// <param name="resource">The resource to convert. Must not be null.</param>
    /// <returns>A new <see cref="SignUpCommand" /> instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the resource is null.</exception>
    /// <exception cref="ArgumentException">Thrown when the requested role is not supported.</exception>
    public static SignUpCommand ToCommandFromResource(SignUpResource resource)
    {
        ArgumentNullException.ThrowIfNull(resource);

        var role = RolesExtensions.ToRole(resource.Roles.FirstOrDefault())
                   ?? throw new ArgumentException("The requested role is not supported.", nameof(resource));

        return new SignUpCommand(resource.Email, resource.Password, role,
            resource.Profile.FirstName, resource.Profile.LastName);
    }
}
