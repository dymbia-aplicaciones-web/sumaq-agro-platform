using SumaqAgro.Platform.Shared.Domain.Repositories;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Entities;

namespace SumaqAgro.Platform.Subscriptions.Domain.Repositories;

/// <summary>
///     Represents the payment repository in the SumaqAgro platform.
/// </summary>
public interface IPaymentRepository : IBaseRepository<Payment>
{
    Task<Payment?> FindByReferenceForUpdateAsync(string reference, CancellationToken cancellationToken);
    /// <summary>
    ///     Lists the payment attempts of an account, most recent first.
    /// </summary>
    /// <param name="userId">The IAM account that paid.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payment attempts of the account.</returns>
    Task<IEnumerable<Payment>> FindByUserIdAsync(long userId, CancellationToken cancellationToken);

    /// <summary>
    ///     Finds a payment attempt by the reference echoed back by the provider.
    /// </summary>
    /// <param name="reference">The reference of the attempt.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The <see cref="Payment" /> if found, otherwise null.</returns>
    Task<Payment?> FindByReferenceAsync(string reference, CancellationToken cancellationToken);
}
