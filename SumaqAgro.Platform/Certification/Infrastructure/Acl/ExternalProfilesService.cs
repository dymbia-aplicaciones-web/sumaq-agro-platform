using SumaqAgro.Platform.Certification.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Profiles.Interfaces.Acl;
namespace SumaqAgro.Platform.Certification.Infrastructure.Acl;

public sealed class ExternalProfilesService(IProfilesContextFacade profiles) : IExternalProfilesService
{
    public Task<bool> MemberBelongsToCooperative(long cooperativeId, long memberId, CancellationToken ct) => profiles.IsActiveMemberOfCooperative(cooperativeId, memberId, ct);
    public Task<bool> ManagesCooperative(long userId, long cooperativeId, CancellationToken ct) => profiles.ManagesCooperative(userId, cooperativeId, ct);
    public async Task<long?> FetchUserIdOfActiveMember(long cooperativeId, long memberId, CancellationToken ct) => await profiles.FetchUserIdOfActiveCooperativeMember(cooperativeId, memberId, ct) is var id && id > 0 ? id : null;
    public Task<IReadOnlyCollection<long>> FetchActiveMemberIds(long userId, long cooperativeId, CancellationToken ct) => profiles.FetchActiveMemberIdsByUserIdAndCooperativeId(userId, cooperativeId, ct);
}
