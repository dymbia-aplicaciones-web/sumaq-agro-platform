using SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Shared.Domain.Model.Events;

namespace SumaqAgro.Platform.Profiles.Domain.Model.Events;

/// <summary>
///     Raised when a producer is added to a cooperative.
/// </summary>
/// <param name="CooperativeId">The cooperative that gained the member.</param>
/// <param name="Dni">The national identity document of the member.</param>
/// <param name="UserId">The IAM account linked to the member, when it exists.</param>
public record CooperativeMemberAddedEvent(CooperativeId CooperativeId, string Dni, long? UserId) : IEvent;
