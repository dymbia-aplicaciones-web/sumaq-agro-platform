using System.ComponentModel.DataAnnotations;
using SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

/// <summary>
///     Add cooperative member resource for the REST API.
/// </summary>
/// <param name="Dni">The national identity document of the member.</param>
/// <param name="FirstName">The given names of the member.</param>
/// <param name="LastName">The family names of the member.</param>
/// <param name="Community">The community the member farms in.</param>
/// <param name="JoinedAt">The day the member joined, defaulting to today.</param>
/// <param name="UserId">The IAM account linked to the member, when it exists.</param>
public record AddCooperativeMemberResource(
    [property: Required, RegularExpression(Dni.Pattern)] string Dni,
    [property: Required, StringLength(100)] string FirstName,
    [property: Required, StringLength(100)] string LastName,
    [property: Required, StringLength(100)] string Community,
    DateOnly? JoinedAt,
    [property: Range(1, long.MaxValue)] long? UserId = null);
