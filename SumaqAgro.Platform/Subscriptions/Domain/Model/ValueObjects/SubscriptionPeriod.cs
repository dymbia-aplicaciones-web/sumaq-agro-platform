namespace SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;
public record SubscriptionPeriod
{
    public SubscriptionPeriod(DateOnly startDate, DateOnly endDate)
    {
        if (endDate < startDate) throw new ArgumentException("End date cannot precede start date.");
        StartDate = startDate;
        EndDate = endDate;
    }
    public DateOnly StartDate { get; }
    public DateOnly EndDate { get; }
    public bool Covers(DateOnly day) => day >= StartDate && day <= EndDate;
    public SubscriptionPeriod Renew(DateOnly paidOn, int months) => paidOn > EndDate
        ? new SubscriptionPeriod(paidOn, paidOn.AddMonths(months))
        : new SubscriptionPeriod(StartDate, EndDate.AddMonths(months));
}
