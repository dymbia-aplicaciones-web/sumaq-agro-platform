using SumaqAgro.Platform.Shared.Domain.Model.Aggregates.Internal;
using SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Subscriptions.Domain.Model.Aggregates;

/// <summary>
///     Represents the Subscription aggregate root within the Subscriptions bounded context.
/// </summary>
/// <remarks>
///     Holds the plan an account is subscribed to and the period the subscription covers.
/// </remarks>
public partial class Subscription : AggregateRoot
{
    /// <summary>
    ///     Parameterless constructor required by the persistence layer.
    /// </summary>
    private Subscription() { }

    /// <summary>
    ///     Initializes a new instance of the <see cref="Subscription" /> aggregate.
    /// </summary>
    /// <param name="userId">The IAM account that owns the subscription.</param>
    /// <param name="planCode">The subscribed plan.</param>
    /// <param name="billingCycle">The billing cycle paid.</param>
    /// <param name="startDate">The first day covered.</param>
    /// <param name="endDate">The last day covered.</param>
    public Subscription(long userId, EPlanCode planCode, EBillingCycle billingCycle, DateOnly startDate,
        DateOnly endDate)
    {
        if (userId <= 0) throw new ArgumentException("User id must be positive.");
        _ = new SubscriptionPeriod(startDate, endDate);
        UserId = userId;
        PlanCode = planCode;
        BillingCycle = billingCycle;
        StartDate = startDate;
        EndDate = endDate;
    }

    /// <summary>
    ///     Gets the unique identifier of the subscription.
    /// </summary>
    public SubscriptionId Id { get; }

    /// <summary>
    ///     Gets the IAM account that owns the subscription.
    /// </summary>
    public long UserId { get; private set; }

    /// <summary>
    ///     Gets the subscribed plan.
    /// </summary>
    public EPlanCode PlanCode { get; private set; }

    /// <summary>
    ///     Gets the billing cycle last paid.
    /// </summary>
    public EBillingCycle BillingCycle { get; private set; }

    /// <summary>
    ///     Gets the first day covered by the subscription.
    /// </summary>
    public DateOnly StartDate { get; private set; }

    /// <summary>
    ///     Gets the last day covered by the subscription.
    /// </summary>
    public DateOnly EndDate { get; private set; }

    /// <summary>
    ///     Gets the state of the subscription.
    /// </summary>
    public ESubscriptionStatus Status { get; private set; } = ESubscriptionStatus.Active;

    /// <summary>
    ///     Gets the period the subscription covers.
    /// </summary>
    public SubscriptionPeriod Period => new(StartDate, EndDate);

    /// <summary>
    ///     Stops the renewal of the subscription.
    /// </summary>
    /// <returns>The cancelled subscription.</returns>
    public Subscription CancelRenewal()
    {
        Status = ESubscriptionStatus.Cancelled;
        return this;
    }

    /// <summary>
    ///     Extends the subscription with another paid cycle.
    /// </summary>
    /// <param name="billingCycle">The billing cycle paid.</param>
    /// <param name="paidOn">The day the cycle was paid.</param>
    /// <returns>The renewed subscription.</returns>
    public Subscription Renew(EBillingCycle billingCycle, DateOnly paidOn)
    {
        var renewed = Period.Renew(paidOn, billingCycle.ToMonths());
        StartDate = renewed.StartDate;
        EndDate = renewed.EndDate;
        BillingCycle = billingCycle;
        Status = ESubscriptionStatus.Active;
        return this;
    }
}
