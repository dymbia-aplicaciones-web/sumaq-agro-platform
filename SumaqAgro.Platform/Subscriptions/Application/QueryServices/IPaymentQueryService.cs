using SumaqAgro.Platform.Subscriptions.Domain.Model.Entities;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Queries;

namespace SumaqAgro.Platform.Subscriptions.Application.QueryServices;

/// <summary>
///     Represents the payment query service in the SumaqAgro platform.
/// </summary>
public interface IPaymentQueryService
{
    /// <summary>
    ///     Handles the get payments by user id query.
    /// </summary>
    /// <param name="query">The query to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payment attempts of the account.</returns>
    Task<IEnumerable<Payment>> Handle(GetPaymentsByUserIdQuery query, CancellationToken cancellationToken);
}
