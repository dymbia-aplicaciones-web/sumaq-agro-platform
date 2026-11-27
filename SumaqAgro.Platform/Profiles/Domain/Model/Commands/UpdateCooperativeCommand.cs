using SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Profiles.Domain.Model.Commands;

/// <summary>
///     Command to replace the editable data of a cooperative.
/// </summary>
/// <param name="CooperativeId">The cooperative to update.</param>
/// <param name="Ruc">The tax identifier of the cooperative.</param>
/// <param name="Name">The registered name of the cooperative.</param>
/// <param name="Region">The region the cooperative operates in.</param>
/// <param name="ManagerUserId">The IAM account of the director.</param>
public record UpdateCooperativeCommand(
    long CooperativeId,
    Ruc Ruc,
    string Name,
    string Region,
    long ManagerUserId);
