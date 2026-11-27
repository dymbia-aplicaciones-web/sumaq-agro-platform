using System.Text.Json.Serialization;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Aggregates;
using SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Subscriptions.Domain.Model.Entities;

/// <summary>
///     Represents an attempt to pay a plan.
/// </summary>
/// <remarks>
///     The reference is the identifier the payment provider echoes back, so a notification can be
///     matched to the attempt that started it.
/// </remarks>
public class Payment
{
    /// <summary>
    ///     Parameterless constructor required by the persistence layer.
    /// </summary>
    public Payment() : this(string.Empty, 0, EPlanCode.Seed, EBillingCycle.Monthly, 0m, EPaymentStatus.Pending,
        default)
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="Payment" /> entity.
    /// </summary>
    /// <param name="reference">The reference the payment provider echoes back.</param>
    /// <param name="userId">The IAM account that pays.</param>
    /// <param name="planCode">The plan being paid.</param>
    /// <param name="billingCycle">The billing cycle being paid.</param>
    /// <param name="amount">The charged amount.</param>
    /// <param name="status">The outcome of the attempt.</param>
    /// <param name="attemptedAt">The instant the attempt started.</param>
    public Payment(string reference, long userId, EPlanCode planCode, EBillingCycle billingCycle, decimal amount,
        EPaymentStatus status, DateTimeOffset attemptedAt)
    {
        Reference = reference;
        UserId = userId;
        PlanCode = planCode;
        BillingCycle = billingCycle;
        Amount = amount;
        Status = status;
        AttemptedAt = attemptedAt;
    }

    /// <summary>
    ///     Gets the reference of the payment, used as its key.
    /// </summary>
    public string Reference { get; private set; }

    /// <summary>
    ///     Gets the IAM account that pays.
    /// </summary>
    [JsonIgnore]
    public long UserId { get; private set; }

    /// <summary>
    ///     Gets the subscription the payment activated or renewed, when it succeeded.
    /// </summary>
    public SubscriptionId? SubscriptionId { get; private set; }

    /// <summary>
    ///     Gets or sets the subscription navigation property.
    /// </summary>
    [JsonIgnore]
    public Subscription? Subscription { get; set; }

    /// <summary>
    ///     Gets the plan being paid.
    /// </summary>
    public EPlanCode PlanCode { get; private set; }

    /// <summary>
    ///     Gets the billing cycle being paid.
    /// </summary>
    public EBillingCycle BillingCycle { get; private set; }

    /// <summary>
    ///     Gets the charged amount.
    /// </summary>
    public decimal Amount { get; private set; }

    /// <summary>
    ///     Gets the currency of the charge.
    /// </summary>
    public string Currency => "PEN";

    /// <summary>
    ///     Gets the outcome of the attempt.
    /// </summary>
    public EPaymentStatus Status { get; private set; }

    /// <summary>
    ///     Gets the instant the attempt started.
    /// </summary>
    public DateTimeOffset AttemptedAt { get; private set; }

    /// <summary>
    ///     Gets the identifier the payment provider gave to the charge, when it exists.
    /// </summary>
    public string? ProviderPaymentId { get; private set; }

    /// <summary>
    ///     Gets a value indicating whether the attempt is still waiting for an outcome.
    /// </summary>
    public bool IsPending => Status == EPaymentStatus.Pending;

    /// <summary>
    ///     Marks the attempt as completed and links it to the subscription it paid for.
    /// </summary>
    /// <param name="subscription">The subscription activated or renewed.</param>
    /// <param name="providerPaymentId">The identifier the provider gave to the charge.</param>
    /// <returns>The completed payment.</returns>
    public Payment Complete(Subscription subscription, string? providerPaymentId = null)
    {
        EnsurePending();
        ArgumentNullException.ThrowIfNull(subscription);
        Status = EPaymentStatus.Completed;
        Subscription = subscription;
        ProviderPaymentId = providerPaymentId ?? ProviderPaymentId;
        return this;
    }

    /// <summary>
    ///     Marks the attempt as failed.
    /// </summary>
    /// <param name="providerPaymentId">The identifier the provider gave to the charge.</param>
    /// <returns>The failed payment.</returns>
    private void EnsurePending()
    {
        if (!IsPending) throw new InvalidOperationException("Only a pending payment can change its outcome.");
    }

    public Payment Reject(string? providerPaymentId = null)
    {
        EnsurePending();
        Status = EPaymentStatus.Rejected;
        ProviderPaymentId = providerPaymentId ?? ProviderPaymentId;
        return this;
    }
}
