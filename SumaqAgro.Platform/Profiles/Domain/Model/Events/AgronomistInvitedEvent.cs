namespace SumaqAgro.Platform.Profiles.Domain.Model.Events;

public record AgronomistInvitedEvent(long CooperativeId, string Email, string InvitationToken, bool AccountExists) : SumaqAgro.Platform.Shared.Domain.Model.Events.IEvent;
