using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Shared.Application.Model;

namespace SumaqAgro.Platform.Profiles.Application.CommandServices;

/// <summary>
///     Represents the profile command service in the SumaqAgro platform.
/// </summary>
public interface IProfileCommandService
{
    /// <summary>
    ///     Handles the create profile command.
    /// </summary>
    /// <param name="command">The <see cref="CreateProfileCommand" /> command to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created <see cref="Profile" />.</returns>
    Task<Result<Profile>> Handle(CreateProfileCommand command, CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the update profile command.
    /// </summary>
    /// <param name="command">The <see cref="UpdateProfileCommand" /> command to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated <see cref="Profile" />.</returns>
    Task<Result<Profile>> Handle(UpdateProfileCommand command, CancellationToken cancellationToken);
}
