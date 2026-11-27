namespace SumaqAgro.Platform.Profiles.Domain.Model.Commands;

public record AcceptAgronomistInvitationsCommand(long AgronomistUserId, string Email);
