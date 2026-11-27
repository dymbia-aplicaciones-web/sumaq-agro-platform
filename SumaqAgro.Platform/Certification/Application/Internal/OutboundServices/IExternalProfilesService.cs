namespace SumaqAgro.Platform.Certification.Application.Internal.OutboundServices;

public interface IExternalProfilesService
{
    Task<bool> MemberBelongsToCooperative(long cooperativeId, long memberId, CancellationToken ct);
    Task<bool> ManagesCooperative(long userId, long cooperativeId, CancellationToken ct);
    Task<long?> FetchUserIdOfActiveMember(long cooperativeId, long memberId, CancellationToken ct);
    Task<IReadOnlyCollection<long>> FetchActiveMemberIds(long userId, long cooperativeId, CancellationToken ct);
}
