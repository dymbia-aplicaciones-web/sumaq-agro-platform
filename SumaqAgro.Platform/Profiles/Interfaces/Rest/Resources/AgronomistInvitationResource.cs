namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

public record AgronomistInvitationResource(
    long Id,
    long CooperativeId,
    string Email,
    string Status,
    DateTime SentAt,
    long? AgronomistUserId);
