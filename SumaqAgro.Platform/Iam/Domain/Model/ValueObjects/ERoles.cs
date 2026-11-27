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
