using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming a <see cref="Cooperative" /> aggregate into a
///     <see cref="CooperativeResource" />.
/// </summary>
public static class CooperativeResourceFromEntityAssembler
{
    /// <summary>
    ///     Converts the aggregate to its resource representation.
    /// </summary>
    /// <param name="entity">The aggregate to convert. Must not be null.</param>
    /// <returns>A <see cref="CooperativeResource" /> representing the provided cooperative.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the entity is null.</exception>
    public static CooperativeResource ToResourceFromEntity(Cooperative entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return new CooperativeResource(entity.Id.Value, entity.Ruc, entity.BusinessName, entity.Region,
            entity.ManagerUserId);
    }
}
