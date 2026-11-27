namespace SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;

/// <summary>
///     Supported access roles in the SumaqAgro platform.
/// </summary>
/// <remarks>
///     The REST contract exchanges the Spring names (<c>ROLE_FARMER</c>, <c>ROLE_COOPERATIVE_DIRECTOR</c>,
///     <c>ROLE_AGRONOMIST</c>); use <see cref="RolesExtensions" /> to convert between both representations.
/// </remarks>
public enum ERoles
{
    Farmer,
    CooperativeDirector,
    Agronomist
}

/// <summary>
///     Conversions between <see cref="ERoles" /> and the role names used by the REST contract.
/// </summary>
public static class RolesExtensions
{
    /// <summary>
    ///     Returns the REST contract name of the role, for example <c>ROLE_COOPERATIVE_DIRECTOR</c>.
    /// </summary>
    /// <param name="role">The role to convert.</param>
    /// <returns>The role name used by the REST contract.</returns>
    public static string ToRoleName(this ERoles role) => role switch
    {
        ERoles.Farmer => "ROLE_FARMER",
        ERoles.CooperativeDirector => "ROLE_COOPERATIVE_DIRECTOR",
        ERoles.Agronomist => "ROLE_AGRONOMIST",
        _ => throw new ArgumentOutOfRangeException(nameof(role), role, "Unsupported role.")
    };

    /// <summary>
    ///     Parses a REST contract role name into an <see cref="ERoles" /> member.
    /// </summary>
    /// <param name="roleName">The role name, for example <c>ROLE_FARMER</c>.</param>
    /// <returns>The matching role, or <c>null</c> when the name is not supported.</returns>
    public static ERoles? ToRole(string? roleName) => roleName switch
    {
        "ROLE_FARMER" => ERoles.Farmer,
        "ROLE_COOPERATIVE_DIRECTOR" => ERoles.CooperativeDirector,
        "ROLE_AGRONOMIST" => ERoles.Agronomist,
        _ => null
    };
}
