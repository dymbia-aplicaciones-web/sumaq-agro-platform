using SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Shared.Domain.Model.Events;

namespace SumaqAgro.Platform.Profiles.Domain.Model.Events;

/// <summary>
///     Raised when the editable data of a profile changes.
/// </summary>
/// <param name="ProfileId">The profile that changed.</param>
/// <param name="UserId">The IAM account that owns the profile.</param>
/// <param name="FullName">The name after the change.</param>
public record ProfileUpdatedEvent(ProfileId ProfileId, long UserId, string FullName) : IEvent;
