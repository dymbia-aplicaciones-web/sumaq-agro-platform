using SumaqAgro.Platform.Profiles.Interfaces.Acl;

namespace SumaqAgro.Platform.Iam.Application.Internal.OutboundServices;

public sealed class InitialProfiles(IProfilesContextFacade profiles) : IInitialProfiles
{
    public Task AcceptAgronomistInvitationsAsync(long userId, string email, CancellationToken cancellationToken) =>
        profiles.AcceptAgronomistInvitations(userId, email, cancellationToken);

    public void Create(long userId, string firstName, string lastName) =>
        profiles.CreateInitialProfile(userId, firstName, lastName);
}
