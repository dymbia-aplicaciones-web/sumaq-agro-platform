namespace SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;

/// <summary>
///     Billing cycles a subscription can be paid in.
/// </summary>
public enum EBillingCycle
{
    Monthly,
    Annual
}

/// <summary>
///     Conversions between <see cref="EBillingCycle" /> and the names used by the REST contract.
/// </summary>
public static class BillingCycleExtensions
{
    /// <summary>
    ///     Returns the REST contract name of the cycle, for example <c>MONTHLY</c>.
    /// </summary>
    /// <param name="billingCycle">The cycle to convert.</param>
    /// <returns>The cycle name used by the REST contract.</returns>
    public static string ToCycleName(this EBillingCycle billingCycle) =>
        billingCycle.ToString().ToUpperInvariant();

    /// <summary>
    ///     Returns the number of months the cycle covers.
    /// </summary>
    /// <param name="billingCycle">The cycle to measure.</param>
    /// <returns>One month for a monthly cycle, twelve for an annual one.</returns>
    public static int ToMonths(this EBillingCycle billingCycle) =>
        billingCycle == EBillingCycle.Monthly ? 1 : 12;

    /// <summary>
    ///     Parses a REST contract cycle name.
    /// </summary>
    /// <param name="cycleName">The cycle name, for example <c>ANNUAL</c>.</param>
    /// <returns>The matching cycle, or <c>null</c> when the name is not supported.</returns>
    public static EBillingCycle? ToBillingCycle(string? cycleName) =>
        Enum.TryParse<EBillingCycle>(cycleName, true, out var cycle) ? cycle : null;
}
