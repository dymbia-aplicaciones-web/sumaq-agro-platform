using SumaqAgro.Platform.Profiles.Domain.Model.Entities;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming a <see cref="CooperativeMember" /> entity into a
///     <see cref="CooperativeMemberResource" />.
/// </summary>
public static class CooperativeMemberResourceFromEntityAssembler
{
    /// <summary>
    ///     Converts the entity to its resource representation.
    /// </summary>
    /// <param name="entity">The entity to convert. Must not be null.</param>
    /// <returns>A <see cref="CooperativeMemberResource" /> representing the provided member.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the entity is null.</exception>
    public static CooperativeMemberResource ToResourceFromEntity(CooperativeMember entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return new CooperativeMemberResource(entity.Id.Value, entity.CooperativeId.Value, entity.Dni, entity.FirstName,
            entity.LastName, entity.Community, entity.JoinedAt, entity.UserId);
    }
}
