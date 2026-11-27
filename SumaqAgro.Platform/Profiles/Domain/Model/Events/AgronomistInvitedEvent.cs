using SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Shared.Domain.Model.Events;

namespace SumaqAgro.Platform.Profiles.Domain.Model.Events;

/// <summary>
///     Raised when a cooperative invites an agronomist to create an account.
/// </summary>
/// <param name="CooperativeId">The cooperative that sent the invitation.</param>
/// <param name="Email">The email address of the invited agronomist.</param>
public record AgronomistInvitedEvent(CooperativeId CooperativeId, string Email) : IEvent;
