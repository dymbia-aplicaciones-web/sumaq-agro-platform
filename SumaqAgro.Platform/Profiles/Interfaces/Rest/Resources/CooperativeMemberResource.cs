namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

/// <summary>
///     Cooperative member resource for the REST API.
/// </summary>
/// <param name="Id">The identifier of the member.</param>
/// <param name="CooperativeId">The cooperative the member belongs to.</param>
/// <param name="Dni">The national identity document of the member.</param>
/// <param name="FirstName">The given names of the member.</param>
/// <param name="LastName">The family names of the member.</param>
/// <param name="Community">The community the member farms in.</param>
/// <param name="JoinedAt">The day the member joined the cooperative.</param>
/// <param name="UserId">The IAM account linked to the member, when it exists.</param>
public record CooperativeMemberResource(
    long Id,
    long CooperativeId,
    string Dni,
    string FirstName,
    string LastName,
    string Community,
    DateOnly JoinedAt,
    long? UserId);
