using SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Subscriptions.Domain.Model.Entities;

/// <summary>
///     Represents a plan of the SumaqAgro subscription catalog.
/// </summary>
/// <param name="Code">The plan of the catalog.</param>
/// <param name="MonthlyPrice">The price of one month.</param>
/// <param name="AnnualPrice">The price of one year.</param>
/// <param name="RegisteredPlotLimit">The plots a producer may register.</param>
/// <param name="ProducerLimit">The producers a cooperative may manage.</param>
/// <param name="SupervisedPlotLimit">The plots an agronomist may supervise.</param>
public record Plan(
    EPlanCode Code,
    decimal MonthlyPrice,
    decimal AnnualPrice,
    int RegisteredPlotLimit,
    int ProducerLimit,
    int SupervisedPlotLimit)
{
    /// <summary>
    ///     Returns the price of a billing cycle.
    /// </summary>
    /// <param name="billingCycle">The billing cycle to price.</param>
    /// <returns>The price of the cycle.</returns>
    public decimal PriceFor(EBillingCycle billingCycle) =>
        billingCycle == EBillingCycle.Monthly ? MonthlyPrice : AnnualPrice;
}
