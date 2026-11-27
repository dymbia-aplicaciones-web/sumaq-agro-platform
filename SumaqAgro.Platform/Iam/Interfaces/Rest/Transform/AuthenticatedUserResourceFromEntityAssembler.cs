using SumaqAgro.Platform.Iam.Domain.Model.Aggregates;
using SumaqAgro.Platform.Iam.Interfaces.Rest.Resources;

namespace SumaqAgro.Platform.Iam.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming a <see cref="User" /> aggregate and its access token into an
///     <see cref="AuthenticatedUserResource" />.
/// </summary>
public static class AuthenticatedUserResourceFromEntityAssembler
{
    /// <summary>
    ///     Converts a <see cref="User" /> aggregate to its <see cref="AuthenticatedUserResource" /> representation.
    /// </summary>
    /// <param name="entity">The aggregate to convert. Must not be null.</param>
    /// <param name="token">The signed access token.</param>
    /// <param name="fullName">The name taken from the user profile, when present.</param>
    /// <returns>An <see cref="AuthenticatedUserResource" /> representing the authenticated user.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the entity is null.</exception>
    public static AuthenticatedUserResource ToResourceFromEntity(User entity, string token, string? fullName)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return new AuthenticatedUserResource(entity.Id.Value, entity.Email, entity.RoleNames.ToList(), token,
            fullName);
    }
}
