namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

/// <summary>
///     Cooperative resource for the REST API.
/// </summary>
/// <param name="Id">The identifier of the cooperative.</param>
/// <param name="Ruc">The tax identifier of the cooperative.</param>
/// <param name="BusinessName">The registered name of the cooperative.</param>
/// <param name="Region">The region the cooperative operates in.</param>
/// <param name="ManagerUserId">The IAM account of the director.</param>
public record CooperativeResource(long Id, string Ruc, string BusinessName, string Region, long ManagerUserId);
