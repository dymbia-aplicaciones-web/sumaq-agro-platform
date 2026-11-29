using SumaqAgro.Platform.Profiles.Application.CommandServices;
using SumaqAgro.Platform.Profiles.Application.QueryServices;
using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Domain.Model.Queries;
using SumaqAgro.Platform.Profiles.Interfaces.Acl;
namespace SumaqAgro.Platform.Profiles.Application.Acl;
public class ProfilesContextFacade(IProfileCommandService profileCommands, IProfileQueryService profiles,
    ICooperativeCommandService cooperativeCommands, ICooperativeQueryService cooperatives,
    IAgronomistAssignmentQueryService assignments) : IProfilesContextFacade
{
    public async Task<long> CreateProfile(long userId, string firstName, string lastName, CancellationToken ct)
    {
        var result = await profileCommands.Handle(new CreateProfileCommand(userId, firstName, lastName), ct);
        return result.IsSuccess ? result.Value!.Id.Value : 0;
    }
    public void CreateInitialProfile(long userId, string firstName, string lastName)
    {
        if (CreateProfile(userId, firstName, lastName, default).GetAwaiter().GetResult() == 0)
            throw new InvalidOperationException("Initial profile creation failed.");
    }
    public async Task AcceptAgronomistInvitations(long userId, string email, CancellationToken ct)
    {
        if (userId <= 0 || string.IsNullOrWhiteSpace(email)) return;
        var result = await cooperativeCommands.Handle(new AcceptAgronomistInvitationsCommand(userId, email), ct);
        if (result.IsFailure) throw new InvalidOperationException(result.Message);
    }
    public async Task<string?> FetchFullNameByUserId(long userId, CancellationToken ct) => (await profiles.Handle(new GetProfileByUserIdQuery(userId), ct))?.Name.FullName;
    public async Task<string?> FetchPhoneNumberByUserId(long userId, CancellationToken ct) => userId <= 0 ? null : (await profiles.Handle(new GetProfileByUserIdQuery(userId), ct))?.PhoneNumber;
    public async Task<long?> FetchAgronomistUserIdByPlotId(long plotId, CancellationToken ct) => (await assignments.Handle(new GetAgronomistAssignedToPlotQuery(plotId), ct))?.AgronomistUserId;
    public async Task<bool> CanViewProducerPlot(long viewerId, long producerId, long plotId, CancellationToken ct)
    {
        var assignment = await assignments.Handle(new GetAgronomistAssignedToPlotQuery(plotId), ct);
        if (assignment is { Active: true } && assignment.ProducerUserId == producerId &&
            assignment.AgronomistUserId == viewerId) return true;

        var memberships = await cooperatives.Handle(new GetCooperativeMembersByUserIdQuery(producerId), ct);
        foreach (var membership in memberships.Where(member => member.Active))
        {
            if (await ManagesCooperative(viewerId, membership.CooperativeId.Value, ct)) return true;
        }

        return false;
    }

    public async Task<bool> IsMemberOfCooperative(long cooperativeId, string dni, CancellationToken ct) =>
        cooperativeId > 0 && !string.IsNullOrWhiteSpace(dni) && (await cooperatives.Handle(new GetCooperativeByIdQuery(cooperativeId), ct))?.Members.Any(m => m.Active && m.Dni == dni.Trim()) == true;
    public async Task<bool> ManagesCooperative(long userId, long cooperativeId, CancellationToken ct) =>
        userId > 0 && cooperativeId > 0 && (await cooperatives.Handle(new GetCooperativeByIdQuery(cooperativeId), ct))?.ManagerUserId == userId;
    public async Task<bool> ManagesCooperativeMember(long directorId, long cooperativeId, long memberId, CancellationToken ct) =>
        await ManagesCooperative(directorId, cooperativeId, ct) && (await cooperatives.Handle(new GetCooperativeMembersByCooperativeIdQuery(cooperativeId), ct)).Any(m => m.Id.Value == memberId);
    public async Task<bool> IsActiveMemberOfCooperative(long cooperativeId, long memberId, CancellationToken ct) =>
        (await cooperatives.Handle(new GetCooperativeMembersByCooperativeIdQuery(cooperativeId), ct)).Any(m => m.Id.Value == memberId && m.Active);
    public Task<bool> MemberBelongsAsync(long cooperativeId, long memberId, CancellationToken ct) => IsActiveMemberOfCooperative(cooperativeId, memberId, ct);
    public async Task<long> FetchUserIdOfActiveCooperativeMember(long cooperativeId, long memberId, CancellationToken ct) =>
        (await cooperatives.Handle(new GetCooperativeMembersByCooperativeIdQuery(cooperativeId), ct)).FirstOrDefault(m => m.Id.Value == memberId && m.Active)?.UserId ?? 0;
    public async Task<IReadOnlyCollection<long>> FetchActiveMemberIdsByUserIdAndCooperativeId(long userId, long cooperativeId, CancellationToken ct) =>
        (await cooperatives.Handle(new GetCooperativeMembersByUserIdQuery(userId), ct)).Where(m => m.CooperativeId.Value == cooperativeId && m.Active).Select(m => m.Id.Value).ToArray();
}
