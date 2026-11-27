using SumaqAgro.Platform.Profiles.Domain.Model.Entities;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming an <see cref="AgronomistInvitation" /> entity into an
///     <see cref="AgronomistInvitationResource" />.
/// </summary>
public static class AgronomistInvitationResourceFromEntityAssembler
{
    /// <summary>
    ///     Converts the entity to its resource representation.
    /// </summary>
    /// <param name="entity">The entity to convert. Must not be null.</param>
    /// <returns>An <see cref="AgronomistInvitationResource" /> representing the provided invitation.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the entity is null.</exception>
    public static AgronomistInvitationResource ToResourceFromEntity(AgronomistInvitation entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return new AgronomistInvitationResource(entity.Id.Value, entity.CooperativeId.Value, entity.Email,
            entity.Status.ToString().ToUpperInvariant(), entity.SentAt);
    }
}
