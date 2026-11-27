namespace SumaqAgro.Platform.Iam.Application.Internal.OutboundServices;

public interface IInitialProfiles
{
    Task AcceptAgronomistInvitationsAsync(long userId, string email, CancellationToken cancellationToken);
    void Create(long userId, string firstName, string lastName);
}
