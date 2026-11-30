using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using SumaqAgro.Platform.Profiles.Application.CommandServices;
using SumaqAgro.Platform.Profiles.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Profiles.Domain.Model;
using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Domain.Model.Entities;
using SumaqAgro.Platform.Profiles.Domain.Model.Errors;
using SumaqAgro.Platform.Profiles.Domain.Repositories;
using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Shared.Domain.Repositories;
namespace SumaqAgro.Platform.Profiles.Application.Internal.CommandServices;
public class CooperativeCommandService(ICooperativeRepository repository, IUnitOfWork unitOfWork,
    IExternalIamService iam, ICooperativeMemberQuota quota) : ICooperativeCommandService
{
    private static Result<T> Fail<T>(ProfilesError error) => Result<T>.Failure(Errors(error), error);
    private static SumaqAgro.Platform.Shared.Domain.Model.Errors.Error Errors(ProfilesError e) => e switch
    {
        ProfilesError.CooperativeNotFound => ProfilesErrors.CooperativeNotFound,
        ProfilesError.DuplicateRuc => ProfilesErrors.DuplicateRuc,
        ProfilesError.DuplicateDni => ProfilesErrors.DuplicateDni,
        ProfilesError.InvalidData => ProfilesErrors.InvalidData,
        ProfilesError.CooperativeProRequired => ProfilesErrors.CooperativeProRequired,
        ProfilesError.MemberQuotaExceeded => ProfilesErrors.MemberQuotaExceeded,
        ProfilesError.MemberAccountNotFound => ProfilesErrors.MemberAccountNotFound,
        ProfilesError.CooperativeMemberNotFound => ProfilesErrors.CooperativeMemberNotFound,
        ProfilesError.MemberAlreadyLinked => ProfilesErrors.MemberAlreadyLinked,
        _ => ProfilesErrors.InvalidData
    };

    public async Task<Result<Cooperative>> Handle(RegisterCooperativeCommand command, CancellationToken ct)
    {
        if (await repository.ExistsByRucAsync(command.Ruc.Value, null, ct)) return Fail<Cooperative>(ProfilesError.DuplicateRuc);
        Cooperative cooperative;
        try { cooperative = new Cooperative(command); }
        catch (ArgumentException) { return Fail<Cooperative>(ProfilesError.InvalidData); }
        await repository.AddAsync(cooperative, ct);
        return await Save(cooperative, ct);
    }
    public async Task<Result<Cooperative>> Handle(UpdateCooperativeCommand command, CancellationToken ct)
    {
        var cooperative = await repository.FindByIdAsync(command.CooperativeId, ct);
        if (cooperative is null) return Fail<Cooperative>(ProfilesError.CooperativeNotFound);
        if (await repository.ExistsByRucAsync(command.Ruc.Value, command.CooperativeId, ct)) return Fail<Cooperative>(ProfilesError.DuplicateRuc);
        try { cooperative.Update(command); }
        catch (ArgumentException) { return Fail<Cooperative>(ProfilesError.InvalidData); }
        return await Save(cooperative, ct);
    }
    public async Task<Result<CooperativeMember>> Handle(AddCooperativeMemberCommand command, CancellationToken ct)
    {
        await using var accountLock = await quota.LockAccount(command.DirectorUserId, ct);
        var limit = await quota.FetchLimit(command.DirectorUserId, ct);
        if (limit is null) return Fail<CooperativeMember>(ProfilesError.CooperativeProRequired);
        var cooperative = await repository.FindByIdAsync(command.CooperativeId, ct);
        if (cooperative is null || cooperative.ManagerUserId != command.DirectorUserId) return Fail<CooperativeMember>(ProfilesError.CooperativeNotFound);
        if (cooperative.Members.Count >= limit) return Fail<CooperativeMember>(ProfilesError.MemberQuotaExceeded);
        if (command.UserId != null && command.Email != null) return Fail<CooperativeMember>(ProfilesError.InvalidData);
        var userId = command.Email is not null ? await iam.FindFarmerUserIdByEmail(command.Email, ct) : command.UserId;
        if ((command.Email is not null && userId is null) || (userId != null && !await iam.IsFarmer(userId.Value, ct))) return Fail<CooperativeMember>(ProfilesError.MemberAccountNotFound);
        try
        {
            var member = cooperative.AddMember(new CooperativeMember(command with { UserId = userId, Email = null }));
            var result = await Save(member, ct);
            if (result.IsSuccess) await accountLock.CommitAsync(ct);
            return result;
        }
        catch (ArgumentException) { return Fail<CooperativeMember>(ProfilesError.DuplicateDni); }
    }
    public async Task<Result<CooperativeMember>> Handle(LinkCooperativeMemberAccountCommand command, CancellationToken ct)
    {
        var cooperative = await repository.FindByIdAsync(command.CooperativeId, ct);
        if (cooperative is null || cooperative.ManagerUserId != command.DirectorUserId) return Fail<CooperativeMember>(ProfilesError.CooperativeNotFound);
        var userId = await iam.FindFarmerUserIdByEmail(command.Email, ct);
        if (userId is null) return Fail<CooperativeMember>(ProfilesError.MemberAccountNotFound);
        var member = cooperative.Members.SingleOrDefault(m => m.Id.Value == command.MemberId);
        if (member is null) return Fail<CooperativeMember>(ProfilesError.CooperativeMemberNotFound);
        if (!member.Active || member.UserId is not null) return Fail<CooperativeMember>(ProfilesError.MemberAlreadyLinked);
        if (cooperative.Members.Any(m => m.UserId == userId)) return Fail<CooperativeMember>(ProfilesError.InvalidData);
        member.LinkAccount(userId.Value);
        return await Save(member, ct);
    }
    public async Task<Result<AgronomistInvitation>> Handle(InviteAgronomistCommand command, CancellationToken ct)
    {
        var cooperative = await repository.FindByIdAsync(command.CooperativeId, ct);
        if (cooperative is null || cooperative.ManagerUserId != command.DirectorUserId) return Fail<AgronomistInvitation>(ProfilesError.CooperativeNotFound);
        try
        {
            var invitation = new AgronomistInvitation(command);
            var agronomist = await iam.FindAgronomistUserIdByEmail(command.Email, ct);
            if (agronomist is not null) invitation.Accept(agronomist.Value);
            cooperative.Invite(invitation);
            return await Save(invitation, ct);
        }
        catch (ArgumentException) { return Fail<AgronomistInvitation>(ProfilesError.InvalidData); }
    }
    public async Task<Result> Handle(AcceptAgronomistInvitationsCommand command, CancellationToken ct)
    {
        var invitations = await repository.FindPendingInvitationsByEmailAsync(new Domain.Model.ValueObjects.EmailAddress(command.Email).Address, ct);
        foreach (var invitation in invitations) invitation.Accept(command.AgronomistUserId);
        await unitOfWork.CompleteAsync(ct);
        return Result.Success();
    }
    private async Task<Result<T>> Save<T>(T value, CancellationToken ct)
    {
        try { await unitOfWork.CompleteAsync(ct); return Result<T>.Success(value); }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlException { Number: 1062 }) { return Fail<T>(typeof(T) == typeof(Cooperative) ? ProfilesError.DuplicateRuc : ProfilesError.DuplicateDni); }
        catch (ArgumentException) { return Fail<T>(ProfilesError.InvalidData); }
    }
}
