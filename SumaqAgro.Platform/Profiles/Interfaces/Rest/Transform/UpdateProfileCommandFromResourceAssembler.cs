using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming an <see cref="UpdateProfileResource" /> into an
///     <see cref="UpdateProfileCommand" />.
/// </summary>
public static class UpdateProfileCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the resource to a command.
    /// </summary>
    /// <param name="userId">The IAM account that owns the profile.</param>
    /// <param name="resource">The resource to convert. Must not be null.</param>
    /// <returns>A new <see cref="UpdateProfileCommand" /> instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the resource is null.</exception>
    public static UpdateProfileCommand ToCommandFromResource(long userId, UpdateProfileResource resource)
    {
        ArgumentNullException.ThrowIfNull(resource);
        return new UpdateProfileCommand(userId, resource.FirstName, resource.LastName, resource.PhoneNumber,
            resource.PhotoUrl, resource.PreferredLanguage);
    }
}
