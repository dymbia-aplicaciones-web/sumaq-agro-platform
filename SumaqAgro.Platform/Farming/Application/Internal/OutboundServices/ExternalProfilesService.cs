using SumaqAgro.Platform.Profiles.Interfaces.Acl;
namespace SumaqAgro.Platform.Farming.Application.Internal.OutboundServices;
public class ExternalProfilesService(IProfilesContextFacade profiles) : IExternalProfilesService
{
    public Task<bool> ManagesMember(long directorId, long cooperativeId, long memberId, CancellationToken ct) => profiles.ManagesCooperativeMember(directorId, cooperativeId, memberId, ct);
}
