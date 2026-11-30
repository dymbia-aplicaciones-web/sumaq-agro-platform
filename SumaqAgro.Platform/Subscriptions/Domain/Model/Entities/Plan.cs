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
public record Plan
{
    public Plan(EPlanCode code, decimal monthlyPrice, decimal annualPrice, int registeredPlotLimit,
        int producerLimit, int supervisedPlotLimit)
    {
        if (monthlyPrice <= 0 || annualPrice <= 0) throw new ArgumentException("Plan prices must be positive.");
        if (registeredPlotLimit < 0 || producerLimit < 0 || supervisedPlotLimit < 0)
            throw new ArgumentException("Plan limits cannot be negative.");
        Code = code;
        MonthlyPrice = monthlyPrice;
        AnnualPrice = annualPrice;
        RegisteredPlotLimit = registeredPlotLimit;
        ProducerLimit = producerLimit;
        SupervisedPlotLimit = supervisedPlotLimit;
    }

    public EPlanCode Code { get; private init; }
    public decimal MonthlyPrice { get; private init; }
    public decimal AnnualPrice { get; private init; }
    public int RegisteredPlotLimit { get; private init; }
    public int ProducerLimit { get; private init; }
    public int SupervisedPlotLimit { get; private init; }
    /// <summary>
    ///     Returns the price of a billing cycle.
    /// </summary>
    /// <param name="billingCycle">The billing cycle to price.</param>
    /// <returns>The price of the cycle.</returns>
    public decimal PriceFor(EBillingCycle billingCycle) =>
        billingCycle == EBillingCycle.Monthly ? MonthlyPrice : AnnualPrice;
}
