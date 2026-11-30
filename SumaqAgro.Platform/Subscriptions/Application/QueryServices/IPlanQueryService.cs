using SumaqAgro.Platform.Subscriptions.Domain.Model.Entities;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Queries;

namespace SumaqAgro.Platform.Subscriptions.Application.QueryServices;

/// <summary>
///     Represents the plan query service in the SumaqAgro platform.
/// </summary>
public interface IPlanQueryService
{
    /// <summary>
    ///     Handles the get all plans query.
    /// </summary>
    /// <param name="query">The query to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Every plan of the catalog.</returns>
    Task<IEnumerable<Plan>> Handle(GetAllPlansQuery query, CancellationToken cancellationToken);
}
