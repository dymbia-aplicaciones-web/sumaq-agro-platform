using SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Profiles.Domain.Model.Commands;

/// <summary>
///     Command to register a cooperative.
/// </summary>
/// <param name="Ruc">The tax identifier of the cooperative.</param>
/// <param name="Name">The registered name of the cooperative.</param>
/// <param name="Region">The region the cooperative operates in.</param>
/// <param name="ManagerUserId">The IAM account of the director.</param>
public record RegisterCooperativeCommand(Ruc Ruc, string Name, string Region, long ManagerUserId);
