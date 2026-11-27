using SumaqAgro.Platform.Iam.Domain.Model.Entities;
using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Shared.Domain.Repositories;

namespace SumaqAgro.Platform.Iam.Domain.Repositories;

/// <summary>
///     Represents the role repository in the SumaqAgro platform.
/// </summary>
public interface IRoleRepository : IBaseRepository<Role>
{
    /// <summary>
    ///     Finds a role of the catalog by its name.
    /// </summary>
    /// <param name="name">The role to find.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The <see cref="Role" /> if found, otherwise null.</returns>
    Task<Role?> FindByNameAsync(ERoles name, CancellationToken cancellationToken);

    /// <summary>
    ///     Tells whether a role of the catalog already exists.
    /// </summary>
    /// <param name="name">The role to check.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><c>true</c> when the role exists, <c>false</c> otherwise.</returns>
    Task<bool> ExistsByNameAsync(ERoles name, CancellationToken cancellationToken);
}
