using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming a <see cref="Profile" /> aggregate into a
///     <see cref="ProfileResource" />.
/// </summary>
public static class ProfileResourceFromEntityAssembler
{
    /// <summary>
    ///     Converts the aggregate to its resource representation.
    /// </summary>
    /// <param name="entity">The aggregate to convert. Must not be null.</param>
    /// <returns>A <see cref="ProfileResource" /> representing the provided profile.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the entity is null.</exception>
    public static ProfileResource ToResourceFromEntity(Profile entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return new ProfileResource(entity.Id.Value, entity.UserId, entity.FirstName, entity.LastName,
            entity.PhoneNumber, entity.PhotoUrl, entity.PreferredLanguage.ToString().ToUpperInvariant());
    }

    /// <summary>
    ///     Converts the aggregate to its resource representation, hiding the contact data from other users.
    /// </summary>
    /// <param name="entity">The aggregate to convert. Must not be null.</param>
    /// <param name="requestedByUserId">The IAM account of the caller.</param>
    /// <returns>A <see cref="ProfileResource" /> with the contact data only for the owner.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the entity is null.</exception>
    public static ProfileResource ToResourceFromEntity(Profile entity, long? requestedByUserId)
    {
        ArgumentNullException.ThrowIfNull(entity);
        var isOwner = requestedByUserId is not null && requestedByUserId == entity.UserId;

        return new ProfileResource(entity.Id.Value, entity.UserId, entity.FirstName, entity.LastName,
            isOwner ? entity.PhoneNumber : null, entity.PhotoUrl,
            entity.PreferredLanguage.ToString().ToUpperInvariant());
    }
}
