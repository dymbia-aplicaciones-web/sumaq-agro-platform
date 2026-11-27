using System.ComponentModel.DataAnnotations;
using SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

/// <summary>
///     Register cooperative resource for the REST API.
/// </summary>
/// <param name="Ruc">The tax identifier of the cooperative.</param>
/// <param name="BusinessName">The registered name of the cooperative.</param>
/// <param name="Region">The region the cooperative operates in.</param>
/// <param name="ManagerUserId">The IAM account of the director.</param>
public record RegisterCooperativeResource(
    [property: Required, RegularExpression(Ruc.Pattern)] string Ruc,
    [property: Required, StringLength(255)] string BusinessName,
    [property: Required, StringLength(255)] string Region,
    [property: Range(1, long.MaxValue)] long ManagerUserId);
