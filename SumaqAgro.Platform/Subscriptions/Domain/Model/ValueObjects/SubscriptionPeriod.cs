namespace SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;

/// <summary>
///     Period a subscription covers.
/// </summary>
/// <param name="StartDate">The first day covered.</param>
/// <param name="EndDate">The last day covered.</param>
public record SubscriptionPeriod(DateOnly StartDate, DateOnly EndDate)
{
    /// <summary>
    ///     Tells whether the period covers a day.
    /// </summary>
    /// <param name="day">The day to check.</param>
    /// <returns><c>true</c> when the day is inside the period, <c>false</c> otherwise.</returns>
    public bool Covers(DateOnly day) => day >= StartDate && day <= EndDate;

    /// <summary>
    ///     Returns the period that results from paying another cycle.
    /// </summary>
    /// <param name="paidOn">The day the cycle was paid.</param>
    /// <param name="months">The number of months the cycle covers.</param>
    /// <returns>The renewed period.</returns>
    public SubscriptionPeriod Renew(DateOnly paidOn, int months) =>
        paidOn > EndDate
            ? new SubscriptionPeriod(paidOn, paidOn.AddMonths(months))
            : this with { EndDate = EndDate.AddMonths(months) };
}
