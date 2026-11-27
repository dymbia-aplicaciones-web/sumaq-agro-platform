using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Shared.Domain.Repositories;
using SumaqAgro.Platform.Subscriptions.Application.CommandServices;
using SumaqAgro.Platform.Subscriptions.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Subscriptions.Domain.Model;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Aggregates;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Commands;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Entities;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Errors;
using SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Subscriptions.Domain.Repositories;

namespace SumaqAgro.Platform.Subscriptions.Application.Internal.CommandServices;

/// <summary>
///     Subscription command service.
/// </summary>
/// <param name="subscriptionRepository">The subscription repository.</param>
/// <param name="planRepository">The plan repository.</param>
/// <param name="paymentRepository">The payment repository.</param>
/// <param name="paymentGateway">The payment provider port.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="timeProvider">The time provider.</param>
public class SubscriptionCommandService(
    ISubscriptionRepository subscriptionRepository,
    IPlanRepository planRepository,
    IPaymentRepository paymentRepository,
    IPaymentGateway paymentGateway,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : ISubscriptionCommandService
{
    private const string Currency = "PEN";
    private static readonly TimeZoneInfo BillingZone = TimeZoneInfo.FindSystemTimeZoneById("America/Lima");

    /// <inheritdoc />
    public async Task<Result<Subscription>> Handle(CancelSubscriptionCommand command,
        CancellationToken cancellationToken)
    {
        await using var transaction =
            await subscriptionRepository.BeginAccountUpdateAsync(command.UserId, cancellationToken);

        var subscription = await subscriptionRepository.FindTrackedByUserIdAsync(command.UserId,
            cancellationToken);
        if (subscription is null)
            return Result<Subscription>.Failure(SubscriptionsErrors.SubscriptionNotFound,
                SubscriptionsError.SubscriptionNotFound);

        if (subscription.Status == ESubscriptionStatus.Cancelled)
            return Result<Subscription>.Success(subscription);

        subscription.CancelRenewal();
        await unitOfWork.CompleteAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return Result<Subscription>.Success(subscription);
    }

    /// <inheritdoc />
    public async Task<Result<Payment>> Handle(PaymentCommand command, CancellationToken cancellationToken)
    {
        if (command.SimulatedOutcome == EPaymentStatus.Pending)
            return Result<Payment>.Failure(SubscriptionsErrors.CheckoutFailed, SubscriptionsError.CheckoutFailed);

        if (command.RoleName != command.SelectedPlan.ToAllowedRoleName())
            return Result<Payment>.Failure(SubscriptionsErrors.PlanNotAvailable,
                SubscriptionsError.PlanNotAvailable);

        var plan = await planRepository.FindByCodeAsync(command.SelectedPlan, cancellationToken);
        if (plan is null)
            return Result<Payment>.Failure(SubscriptionsErrors.PlanNotFound, SubscriptionsError.PlanNotFound);

        await using var transaction =
            await subscriptionRepository.BeginAccountUpdateAsync(command.UserId, cancellationToken);

        var subscription = await subscriptionRepository.FindTrackedByUserIdAsync(command.UserId,
            cancellationToken);
        if (subscription is not null && subscription.PlanCode != command.SelectedPlan)
            return Result<Payment>.Failure(SubscriptionsErrors.PlanMismatch,
                SubscriptionsError.PlanNotAvailable);

        var now = timeProvider.GetUtcNow();
        var payment = new Payment($"demo-{Guid.NewGuid()}", command.UserId, command.SelectedPlan,
            command.BillingCycle, plan.PriceFor(command.BillingCycle), command.SimulatedOutcome, now);

        if (command.SimulatedOutcome == EPaymentStatus.Completed)
        {
            subscription = ActivateOrRenew(subscription, command.UserId, command.SelectedPlan,
                command.BillingCycle, now);
            payment.Complete(subscription);
        }

        await paymentRepository.AddAsync(payment, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return Result<Payment>.Success(payment);
    }

    /// <inheritdoc />
    public async Task<Result<PaymentCheckout>> Handle(StartPaymentCheckoutCommand command,
        CancellationToken cancellationToken)
    {
        var plan = await planRepository.FindByCodeAsync(command.SelectedPlan, cancellationToken);
        if (plan is null)
            return Result<PaymentCheckout>.Failure(SubscriptionsErrors.PlanNotFound,
                SubscriptionsError.PlanNotFound);

        var existing = await subscriptionRepository.FindByUserIdAsync(command.UserId, cancellationToken);
        if (existing is not null && existing.PlanCode != command.SelectedPlan)
            return Result<PaymentCheckout>.Failure(SubscriptionsErrors.PlanMismatch,
                SubscriptionsError.PlanNotAvailable);

        var amount = plan.PriceFor(command.BillingCycle);
        var reference = $"sumaqagro-{Guid.NewGuid():N}";
        var title = $"SumaqAgro {command.SelectedPlan.ToCode()} ({command.BillingCycle.ToCycleName()})";

        CheckoutSession checkout;
        try
        {
            checkout = await paymentGateway.CreateCheckout(
                new CheckoutRequest(reference, title, amount, Currency), cancellationToken);
        }
        catch (PaymentGatewayUnavailableException)
        {
            return Result<PaymentCheckout>.Failure(SubscriptionsErrors.PaymentGatewayError,
                SubscriptionsError.PaymentGatewayError);
        }

        var payment = new Payment(reference, command.UserId, command.SelectedPlan, command.BillingCycle, amount,
            EPaymentStatus.Pending, timeProvider.GetUtcNow());

        await paymentRepository.AddAsync(payment, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Result<PaymentCheckout>.Success(new PaymentCheckout(reference, amount, Currency,
            checkout.CheckoutUrl, checkout.SandboxCheckoutUrl));
    }

    /// <inheritdoc />
    public async Task<Result<Payment>> Handle(ConfirmPaymentCommand command, CancellationToken cancellationToken)
    {
        ProviderPayment? providerPayment;
        try
        {
            providerPayment = await paymentGateway.FindPayment(command.ProviderPaymentId, cancellationToken);
        }
        catch (PaymentGatewayUnavailableException)
        {
            return Result<Payment>.Failure(SubscriptionsErrors.PaymentGatewayError,
                SubscriptionsError.PaymentGatewayError);
        }

        if (providerPayment?.Reference is null)
            return Result<Payment>.Failure(SubscriptionsErrors.PaymentNotFound,
                SubscriptionsError.PaymentNotFound);

        var payment = await paymentRepository.FindByReferenceAsync(providerPayment.Reference, cancellationToken);
        if (payment is null ||
            (command.RequestedByUserId is not null && payment.UserId != command.RequestedByUserId))
            return Result<Payment>.Failure(SubscriptionsErrors.PaymentNotFound,
                SubscriptionsError.PaymentNotFound);

        if (!payment.IsPending) return Result<Payment>.Success(payment);

        switch (providerPayment.Status)
        {
            case EProviderPaymentStatus.Pending:
                return Result<Payment>.Success(payment);

            case EProviderPaymentStatus.Rejected:
                payment.Fail(providerPayment.ProviderPaymentId);
                await unitOfWork.CompleteAsync(cancellationToken);
                return Result<Payment>.Success(payment);

            default:
                return await ApproveAsync(payment, providerPayment, cancellationToken);
        }
    }

    private async Task<Result<Payment>> ApproveAsync(Payment payment, ProviderPayment providerPayment,
        CancellationToken cancellationToken)
    {
        if (providerPayment.Amount != payment.Amount ||
            !string.Equals(providerPayment.Currency, payment.Currency, StringComparison.OrdinalIgnoreCase))
            return Result<Payment>.Failure(SubscriptionsErrors.ChargedAmountMismatch,
                SubscriptionsError.CheckoutFailed);

        await using var transaction =
            await subscriptionRepository.BeginAccountUpdateAsync(payment.UserId, cancellationToken);

        var subscription = await subscriptionRepository.FindTrackedByUserIdAsync(payment.UserId,
            cancellationToken);
        if (subscription is not null && subscription.PlanCode != payment.PlanCode)
            return Result<Payment>.Failure(SubscriptionsErrors.PlanMismatch,
                SubscriptionsError.PlanNotAvailable);

        subscription = ActivateOrRenew(subscription, payment.UserId, payment.PlanCode, payment.BillingCycle,
            timeProvider.GetUtcNow());

        payment.Complete(subscription, providerPayment.ProviderPaymentId);
        await unitOfWork.CompleteAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return Result<Payment>.Success(payment);
    }

    private Subscription ActivateOrRenew(Subscription? existing, long userId, EPlanCode planCode,
        EBillingCycle billingCycle, DateTimeOffset paidAt)
    {
        var paidOn = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(paidAt, BillingZone).DateTime);

        if (existing is not null) return existing.Renew(billingCycle, paidOn);

        var subscription = new Subscription(userId, planCode, billingCycle, paidOn,
            paidOn.AddMonths(billingCycle.ToMonths()));
        subscriptionRepository.AddAsync(subscription).GetAwaiter().GetResult();
        return subscription;
    }
}
