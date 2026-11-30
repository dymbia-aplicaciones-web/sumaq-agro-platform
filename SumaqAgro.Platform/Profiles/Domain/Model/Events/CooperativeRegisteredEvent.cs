using SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Shared.Domain.Model.Events;

namespace SumaqAgro.Platform.Profiles.Domain.Model.Events;

/// <summary>
///     Raised when a cooperative is registered.
/// </summary>
/// <param name="CooperativeId">The registered cooperative.</param>
/// <param name="Ruc">The tax identifier of the cooperative.</param>
/// <param name="ManagerUserId">The IAM account of the director.</param>
public record CooperativeRegisteredEvent(CooperativeId CooperativeId, string Ruc, long ManagerUserId) : IEvent;
