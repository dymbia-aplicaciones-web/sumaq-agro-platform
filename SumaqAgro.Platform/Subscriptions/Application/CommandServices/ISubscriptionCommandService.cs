using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Aggregates;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Commands;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Entities;
using SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Subscriptions.Application.CommandServices;

/// <summary>
///     Represents the subscription command service in the SumaqAgro platform.
/// </summary>
public interface ISubscriptionCommandService
{
    /// <summary>
    ///     Handles the cancel subscription command.
    /// </summary>
    /// <param name="command">The <see cref="CancelSubscriptionCommand" /> command to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cancelled <see cref="Subscription" />.</returns>
    Task<Result<Subscription>> Handle(CancelSubscriptionCommand command, CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the demo payment command, without reaching the payment provider.
    /// </summary>
    /// <param name="command">The <see cref="PaymentCommand" /> command to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recorded <see cref="Payment" />.</returns>
    Task<Result<Payment>> Handle(PaymentCommand command, CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the start payment checkout command.
    /// </summary>
    /// <param name="command">The <see cref="StartPaymentCheckoutCommand" /> command to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The <see cref="PaymentCheckout" /> the producer must open.</returns>
    Task<Result<PaymentCheckout>> Handle(StartPaymentCheckoutCommand command,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the confirm payment command, reading the outcome from the provider.
    /// </summary>
    /// <param name="command">The <see cref="ConfirmPaymentCommand" /> command to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The confirmed <see cref="Payment" />.</returns>
    Task<Result<Payment>> Handle(ConfirmPaymentCommand command, CancellationToken cancellationToken);

    Task<Result<Payment>> Handle(ConfirmCheckoutCommand command, CancellationToken cancellationToken);
}
