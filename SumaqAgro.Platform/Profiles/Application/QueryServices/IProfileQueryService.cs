using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Profiles.Domain.Model.Queries;

namespace SumaqAgro.Platform.Profiles.Application.QueryServices;

/// <summary>
///     Represents the profile query service in the SumaqAgro platform.
/// </summary>
public interface IProfileQueryService
{
    /// <summary>
    ///     Handles the get profile by id query.
    /// </summary>
    /// <param name="query">The query to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The <see cref="Profile" /> if found, otherwise null.</returns>
    Task<Profile?> Handle(GetProfileByIdQuery query, CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the get profile by user id query.
    /// </summary>
    /// <param name="query">The query to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The <see cref="Profile" /> if found, otherwise null.</returns>
    Task<Profile?> Handle(GetProfileByUserIdQuery query, CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the get all profiles query.
    /// </summary>
    /// <param name="query">The query to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Every profile.</returns>
    Task<IEnumerable<Profile>> Handle(GetAllProfilesQuery query, CancellationToken cancellationToken);
}
