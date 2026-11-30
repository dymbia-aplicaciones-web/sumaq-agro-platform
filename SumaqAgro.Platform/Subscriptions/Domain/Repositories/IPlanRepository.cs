using SumaqAgro.Platform.Shared.Domain.Repositories;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Entities;
using SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Subscriptions.Domain.Repositories;

/// <summary>
///     Represents the plan repository in the SumaqAgro platform.
/// </summary>
public interface IPlanRepository : IBaseRepository<Plan>
{
    /// <summary>
    ///     Finds a plan of the catalog by its code.
    /// </summary>
    /// <param name="code">The plan to find.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The <see cref="Plan" /> if found, otherwise null.</returns>
    Task<Plan?> FindByCodeAsync(EPlanCode code, CancellationToken cancellationToken);

    /// <summary>
    ///     Tells whether a plan of the catalog already exists.
    /// </summary>
    /// <param name="code">The plan to check.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><c>true</c> when the plan exists, <c>false</c> otherwise.</returns>
    Task<bool> ExistsByCodeAsync(EPlanCode code, CancellationToken cancellationToken);
}
