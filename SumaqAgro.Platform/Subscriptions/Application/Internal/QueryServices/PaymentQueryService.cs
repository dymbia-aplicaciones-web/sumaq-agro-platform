using SumaqAgro.Platform.Subscriptions.Application.QueryServices;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Entities;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Queries;
using SumaqAgro.Platform.Subscriptions.Domain.Repositories;

namespace SumaqAgro.Platform.Subscriptions.Application.Internal.QueryServices;

/// <summary>
///     Payment query service.
/// </summary>
/// <param name="paymentRepository">The payment repository.</param>
public class PaymentQueryService(IPaymentRepository paymentRepository) : IPaymentQueryService
{
    /// <inheritdoc />
    public async Task<IEnumerable<Payment>> Handle(GetPaymentsByUserIdQuery query,
        CancellationToken cancellationToken) =>
        await paymentRepository.FindByUserIdAsync(query.UserId, cancellationToken);
}
