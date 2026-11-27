namespace SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;

/// <summary>
///     Plans of the SumaqAgro catalog.
/// </summary>
public enum EPlanCode
{
    Seed,
    CooperativePro,
    TechnicalAdvisor
}

/// <summary>
///     Conversions between <see cref="EPlanCode" /> and the plan codes used by the REST contract.
/// </summary>
public static class PlanCodeExtensions
{
    /// <summary>
    ///     Returns the REST contract code of the plan, for example <c>COOPERATIVE_PRO</c>.
    /// </summary>
    /// <param name="planCode">The plan to convert.</param>
    /// <returns>The plan code used by the REST contract.</returns>
    public static string ToCode(this EPlanCode planCode) => planCode switch
    {
        EPlanCode.Seed => "SEED",
        EPlanCode.CooperativePro => "COOPERATIVE_PRO",
        EPlanCode.TechnicalAdvisor => "TECHNICAL_ADVISOR",
        _ => throw new ArgumentOutOfRangeException(nameof(planCode), planCode, "Unsupported plan.")
    };

    /// <summary>
    ///     Parses a REST contract plan code.
    /// </summary>
    /// <param name="code">The plan code, for example <c>SEED</c>.</param>
    /// <returns>The matching plan, or <c>null</c> when the code is not supported.</returns>
    public static EPlanCode? ToPlanCode(string? code) => code switch
    {
        "SEED" => EPlanCode.Seed,
        "COOPERATIVE_PRO" => EPlanCode.CooperativePro,
        "TECHNICAL_ADVISOR" => EPlanCode.TechnicalAdvisor,
        _ => null
    };

    /// <summary>
    ///     Returns the role allowed to subscribe to the plan.
    /// </summary>
    /// <param name="planCode">The plan to check.</param>
    /// <returns>The role name allowed to select the plan.</returns>
    public static string ToAllowedRoleName(this EPlanCode planCode) => planCode switch
    {
        EPlanCode.Seed => "ROLE_FARMER",
        EPlanCode.CooperativePro => "ROLE_COOPERATIVE_DIRECTOR",
        EPlanCode.TechnicalAdvisor => "ROLE_AGRONOMIST",
        _ => throw new ArgumentOutOfRangeException(nameof(planCode), planCode, "Unsupported plan.")
    };
}
