using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Shared.Domain.Repositories;

namespace SumaqAgro.Platform.Profiles.Domain.Repositories;

/// <summary>
///     Represents the profile repository in the SumaqAgro platform.
/// </summary>
public interface IProfileRepository : IBaseRepository<Profile>
{
    /// <summary>
    ///     Finds the profile of an IAM account.
    /// </summary>
    /// <param name="userId">The identifier of the IAM account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The <see cref="Profile" /> if found, otherwise null.</returns>
    Task<Profile?> FindByUserIdAsync(long userId, CancellationToken cancellationToken);

    /// <summary>
    ///     Lists the profiles, optionally filtered by IAM account.
    /// </summary>
    /// <param name="userId">The identifier of the IAM account, or null for every profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching profiles.</returns>
    Task<IEnumerable<Profile>> ListByUserIdAsync(long? userId, CancellationToken cancellationToken);
}
