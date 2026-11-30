using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Profiles.Application.CommandServices;
using SumaqAgro.Platform.Profiles.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Profiles.Domain.Model;
using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Domain.Model.Errors;
using SumaqAgro.Platform.Profiles.Domain.Repositories;
using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Shared.Domain.Repositories;
namespace SumaqAgro.Platform.Profiles.Application.Internal.CommandServices;
public class AgronomistAssignmentCommandService(IAgronomistAssignmentRepository assignments, ICooperativeRepository cooperatives,
    IExternalFarmingService farming, IExternalIamService iam, IAdvisorPlotQuota quota, IUnitOfWork unitOfWork, TimeProvider clock)
    : IAgronomistAssignmentCommandService
{
    private static Result<AgronomistAssignment> Fail(ProfilesError e) => Result<AgronomistAssignment>.Failure(e, e.ToString());
    public async Task<Result<AgronomistAssignment>> Handle(AssignAgronomistToPlotCommand command, CancellationToken ct)
    {
        var c = await cooperatives.FindByIdAsync(command.CooperativeId, ct);
        if (c is null) return Fail(ProfilesError.CooperativeNotFound);
        var owner = await farming.FetchProducerUserIdByPlotId(command.PlotId, ct);
        if (owner is null) return Fail(ProfilesError.FieldPlotNotFound);
        if (!c.HasActiveMember(owner.Value)) return Fail(ProfilesError.PlotOwnerNotMember);
        if (!await iam.IsAgronomist(command.AgronomistUserId, ct)) return Fail(ProfilesError.InvalidAgronomist);
        if (!c.HasAgronomistInTeam(command.AgronomistUserId)) return Fail(ProfilesError.AgronomistNotInTeam);
        if (await assignments.FindActiveByPlotIdAsync(command.PlotId, ct) is not null) return Fail(ProfilesError.PlotAlreadyAssigned);
        await using var accountLock = await quota.LockAccountAsync(command.AgronomistUserId, ct);
        if (await CheckQuota(command.AgronomistUserId, ct) is { } error) return Fail(error);
        var assignment = new AgronomistAssignment(command, owner.Value);
        await assignments.AddAsync(assignment, ct);
        try { await unitOfWork.CompleteAsync(ct); }
        catch (DbUpdateException ex) when (ex.InnerException is MySql.Data.MySqlClient.MySqlException { Number: 1062 }) { return Fail(ProfilesError.PlotAlreadyAssigned); }
        await accountLock.CommitAsync(ct);
        return Result<AgronomistAssignment>.Success(assignment);
    }
    public async Task<Result<AgronomistAssignment>> Handle(ReassignAgronomistToPlotCommand command, CancellationToken ct)
    {
        var assignment = await assignments.FindByIdAsync(command.AgronomistAssignmentId, ct);
        if (assignment is null) return Fail(ProfilesError.AgronomistAssignmentNotFound);
        if (!await iam.IsAgronomist(command.AgronomistUserId, ct)) return Fail(ProfilesError.InvalidAgronomist);
        var c = await cooperatives.FindByIdAsync(assignment.CooperativeId, ct);
        if (c is null || !c.HasAgronomistInTeam(command.AgronomistUserId)) return Fail(ProfilesError.AgronomistNotInTeam);
        await using var accountLock = await quota.LockAccountAsync(command.AgronomistUserId, ct);
        if (assignment.AgronomistUserId != command.AgronomistUserId && await CheckQuota(command.AgronomistUserId, ct) is { } error) return Fail(error);
        assignment.Reassign(command.AgronomistUserId, clock.GetUtcNow().UtcDateTime);
        await unitOfWork.CompleteAsync(ct);
        await accountLock.CommitAsync(ct);
        return Result<AgronomistAssignment>.Success(assignment);
    }
    private async Task<ProfilesError?> CheckQuota(long id, CancellationToken ct)
    {
        var limit = await quota.GetCurrentPlotLimitAsync(id, ct);
        if (limit is null) return ProfilesError.AdvisorPlanRequired;
        return await assignments.CountActiveByAgronomistUserIdAsync(id, ct) >= limit ? ProfilesError.AdvisorPlotQuotaExceeded : null;
    }
}
