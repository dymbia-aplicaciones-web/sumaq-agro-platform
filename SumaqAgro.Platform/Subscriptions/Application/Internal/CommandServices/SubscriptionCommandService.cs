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

public class SubscriptionCommandService(ISubscriptionRepository subscriptions, IPlanRepository plans,
    IPaymentRepository payments, IPaymentGateway gateway, IUnitOfWork unitOfWork, TimeProvider clock)
    : ISubscriptionCommandService
{
    private static readonly TimeZoneInfo BillingZone = TimeZoneInfo.FindSystemTimeZoneById("America/Lima");

    public async Task<Result<Subscription>> Handle(CancelSubscriptionCommand command, CancellationToken ct)
    {
        await using var transaction = await subscriptions.BeginAccountUpdateAsync(command.UserId, ct);
        var subscription = await subscriptions.FindTrackedByUserIdAsync(command.UserId, ct);
        if (subscription is null) return Result<Subscription>.Failure(SubscriptionsErrors.SubscriptionNotFound, SubscriptionsError.SubscriptionNotFound);
        if (subscription.Status != ESubscriptionStatus.Cancelled)
        {
            subscription.CancelRenewal();
            await unitOfWork.CompleteAsync(ct);
        }
        await transaction.CommitAsync(ct);
        return Result<Subscription>.Success(subscription);
    }

    public async Task<Result<Payment>> Handle(PaymentCommand command, CancellationToken ct)
    {
        if (command.SimulatedOutcome is not (EPaymentStatus.Completed or EPaymentStatus.Rejected))
            return Result<Payment>.Failure(SubscriptionsErrors.InvalidPayment, SubscriptionsError.InvalidPayment);
        var plan = await plans.FindByCodeAsync(command.SelectedPlan, ct);
        if (plan is null) return Result<Payment>.Failure(SubscriptionsErrors.PlanNotFound, SubscriptionsError.PlanNotFound);
        await using var transaction = await subscriptions.BeginAccountUpdateAsync(command.UserId, ct);
        var subscription = await subscriptions.FindTrackedByUserIdAsync(command.UserId, ct);
        if (subscription is not null && subscription.PlanCode != command.SelectedPlan)
            return Result<Payment>.Failure(SubscriptionsErrors.PlanMismatch, SubscriptionsError.PlanMismatch);
        var now = clock.GetUtcNow();
        if (command.SimulatedOutcome == EPaymentStatus.Completed)
            subscription = await ActivateOrRenew(subscription, command.UserId, command.SelectedPlan, command.BillingCycle, now, ct);
        var payment = new Payment($"demo-{Guid.NewGuid()}", command.UserId, command.SelectedPlan,
            command.BillingCycle, plan.PriceFor(command.BillingCycle), command.SimulatedOutcome, now)
            { Subscription = subscription };
        await payments.AddAsync(payment, ct);
        await unitOfWork.CompleteAsync(ct);
        await transaction.CommitAsync(ct);
        return Result<Payment>.Success(payment);
    }

    // No transaction is held while the provider creates the checkout.
    public async Task<Result<PaymentCheckout>> Handle(StartPaymentCheckoutCommand command, CancellationToken ct)
    {
        var plan = await plans.FindByCodeAsync(command.SelectedPlan, ct);
        if (plan is null) return Result<PaymentCheckout>.Failure(SubscriptionsErrors.PlanNotFound, SubscriptionsError.PlanNotFound);
        var existing = await subscriptions.FindByUserIdAsync(command.UserId, ct);
        if (existing is not null && existing.PlanCode != command.SelectedPlan)
            return Result<PaymentCheckout>.Failure(SubscriptionsErrors.PlanMismatch, SubscriptionsError.PlanMismatch);
        var reference = $"mp-{Guid.NewGuid()}";
        var amount = plan.PriceFor(command.BillingCycle);
        var cycle = command.BillingCycle == EBillingCycle.Monthly ? "mensual" : "anual";
        CheckoutSession checkout;
        try
        {
            checkout = await gateway.CreateCheckout(new CheckoutRequest(reference,
                $"SumaqAgro - Plan {command.SelectedPlan.ToCode()} ({cycle})", amount, "PEN"), ct);
        }
        catch (PaymentGatewayUnavailableException)
        {
            return Result<PaymentCheckout>.Failure(SubscriptionsErrors.PaymentGatewayError, SubscriptionsError.PaymentGatewayError);
        }
        await payments.AddAsync(new Payment(reference, command.UserId, command.SelectedPlan,
            command.BillingCycle, amount, EPaymentStatus.Pending, clock.GetUtcNow()), ct);
        await unitOfWork.CompleteAsync(ct);
        return Result<PaymentCheckout>.Success(new PaymentCheckout(reference, amount, "PEN", checkout.CheckoutUrl, checkout.SandboxCheckoutUrl));
    }

    public async Task<Result<Payment>> Handle(ConfirmCheckoutCommand command, CancellationToken ct)
    {
        var payment = await payments.FindByReferenceAsync(command.Reference, ct);
        if (payment is null || payment.UserId != command.UserId) return NotFound();
        if (!payment.IsPending) return Result<Payment>.Success(payment);

        string? providerId;
        try { providerId = await gateway.FindApprovedPaymentId(command.Reference, ct); }
        catch (PaymentGatewayUnavailableException)
        {
            return Result<Payment>.Failure(SubscriptionsErrors.PaymentGatewayError, SubscriptionsError.PaymentGatewayError);
        }

        return providerId is null
            ? Result<Payment>.Success(payment)
            : await Handle(new ConfirmPaymentCommand(providerId, command.UserId), ct);
    }

    public async Task<Result<Payment>> Handle(ConfirmPaymentCommand command, CancellationToken ct)
    {
        ProviderPayment? provider;
        try { provider = await gateway.FindPayment(command.ProviderPaymentId, ct); }
        catch (PaymentGatewayUnavailableException)
        {
            return Result<Payment>.Failure(SubscriptionsErrors.PaymentGatewayError, SubscriptionsError.PaymentGatewayError);
        }
        if (provider?.Reference is null) return NotFound();
        var found = await payments.FindByReferenceAsync(provider.Reference, ct);
        if (found is null || (command.RequestedByUserId is not null && found.UserId != command.RequestedByUserId))
            return NotFound();

        // Serialize all mutations for the account, then re-read the locked payment. A second request
        // must observe the committed terminal status instead of renewing from a stale pending object.
        await using var transaction = await subscriptions.BeginAccountUpdateAsync(found.UserId, ct);
        var payment = await payments.FindByReferenceForUpdateAsync(provider.Reference, ct);
        if (payment is null || (command.RequestedByUserId is not null && payment.UserId != command.RequestedByUserId)) return NotFound();
        if (!payment.IsPending || provider.Status == EProviderPaymentStatus.Pending) return Result<Payment>.Success(payment);
        if (provider.Status == EProviderPaymentStatus.Rejected)
            payment.Reject(provider.ProviderPaymentId);
        else
        {
            if (provider.Amount != payment.Amount || provider.Currency != "PEN")
                return Result<Payment>.Failure(SubscriptionsErrors.ChargedAmountMismatch, SubscriptionsError.ChargedAmountMismatch);
            var subscription = await subscriptions.FindTrackedByUserIdAsync(payment.UserId, ct);
            if (subscription is not null && subscription.PlanCode != payment.PlanCode)
                return Result<Payment>.Failure(SubscriptionsErrors.PlanMismatch, SubscriptionsError.PlanMismatch);
            subscription = await ActivateOrRenew(subscription, payment.UserId, payment.PlanCode, payment.BillingCycle, clock.GetUtcNow(), ct);
            payment.Complete(subscription, provider.ProviderPaymentId);
        }
        await unitOfWork.CompleteAsync(ct);
        await transaction.CommitAsync(ct);
        return Result<Payment>.Success(payment);
    }

    private static Result<Payment> NotFound() => Result<Payment>.Failure(SubscriptionsErrors.PaymentNotFound, SubscriptionsError.PaymentNotFound);

    private async Task<Subscription> ActivateOrRenew(Subscription? existing, long userId, EPlanCode plan,
        EBillingCycle cycle, DateTimeOffset approvedAt, CancellationToken ct)
    {
        var day = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(approvedAt, BillingZone).DateTime);
        if (existing is not null) return existing.Renew(cycle, day);
        var subscription = new Subscription(userId, plan, cycle, day, day.AddMonths(cycle.ToMonths()));
        await subscriptions.AddAsync(subscription, ct);
        return subscription;
    }
}
