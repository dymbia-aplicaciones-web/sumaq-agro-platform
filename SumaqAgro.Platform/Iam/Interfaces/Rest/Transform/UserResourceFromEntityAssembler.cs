using SumaqAgro.Platform.Iam.Domain.Model.Aggregates;
using SumaqAgro.Platform.Iam.Interfaces.Rest.Resources;

namespace SumaqAgro.Platform.Iam.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming a <see cref="User" /> aggregate into a <see cref="UserResource" />.
/// </summary>
public static class UserResourceFromEntityAssembler
{
    /// <summary>
    ///     Converts a <see cref="User" /> aggregate to its <see cref="UserResource" /> representation.
    /// </summary>
    /// <param name="entity">The aggregate to convert. Must not be null.</param>
    /// <returns>A <see cref="UserResource" /> representing the provided user.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the entity is null.</exception>
    public static UserResource ToResourceFromEntity(User entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return new UserResource(entity.Id.Value, entity.Email, entity.RoleNames.ToList());
    }
}
