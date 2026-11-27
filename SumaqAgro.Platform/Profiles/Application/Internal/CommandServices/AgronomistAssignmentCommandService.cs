using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using SumaqAgro.Platform.Profiles.Application.CommandServices;
using SumaqAgro.Platform.Profiles.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Profiles.Domain.Model;
using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Domain.Model.Errors;
using SumaqAgro.Platform.Profiles.Domain.Repositories;
using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Shared.Domain.Model.Errors;
using SumaqAgro.Platform.Shared.Domain.Repositories;

namespace SumaqAgro.Platform.Profiles.Application.Internal.CommandServices;

/// <summary>
///     Agronomist assignment command service.
/// </summary>
/// <param name="agronomistAssignmentRepository">The agronomist assignment repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="advisorPlotQuota">The advisor plot quota outbound service.</param>
/// <param name="timeProvider">The time provider.</param>
public class AgronomistAssignmentCommandService(
    IAgronomistAssignmentRepository agronomistAssignmentRepository,
    IUnitOfWork unitOfWork,
    IAdvisorPlotQuota advisorPlotQuota,
    TimeProvider timeProvider)
    : IAgronomistAssignmentCommandService
{
    private const int DuplicateKeyErrorNumber = 1062;

    /// <inheritdoc />
    public async Task<Result<AgronomistAssignment>> Handle(AssignAgronomistToPlotCommand command,
        CancellationToken cancellationToken)
    {
        await using var quotaLock = await advisorPlotQuota.LockAccountAsync(command.AgronomistUserId,
            cancellationToken);

        if (await CheckQuotaAsync(command.AgronomistUserId, cancellationToken) is { } quotaError)
            return Result<AgronomistAssignment>.Failure(quotaError.Error, quotaError.Code);

        var assignment = new AgronomistAssignment(command);
        await agronomistAssignmentRepository.AddAsync(assignment, cancellationToken);

        try
        {
            await unitOfWork.CompleteAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsDuplicateKey(exception))
        {
            return Result<AgronomistAssignment>.Failure(ProfilesErrors.PlotAlreadyAssigned,
                ProfilesError.PlotAlreadyAssigned);
        }

        await quotaLock.CommitAsync(cancellationToken);
        return Result<AgronomistAssignment>.Success(assignment);
    }

    /// <inheritdoc />
    public async Task<Result<AgronomistAssignment>> Handle(ReassignAgronomistToPlotCommand command,
        CancellationToken cancellationToken)
    {
        await using var quotaLock = await advisorPlotQuota.LockAccountAsync(command.AgronomistUserId,
            cancellationToken);

        var assignment = await agronomistAssignmentRepository.FindByIdAsync(command.AgronomistAssignmentId,
            cancellationToken);
        if (assignment is null)
            return Result<AgronomistAssignment>.Failure(ProfilesErrors.AgronomistAssignmentNotFound,
                ProfilesError.AgronomistAssignmentNotFound);

        if (!assignment.Active)
            return Result<AgronomistAssignment>.Failure(ProfilesErrors.AssignmentInactive,
                ProfilesError.AgronomistAssignmentNotFound);

        if (assignment.AgronomistUserId == command.AgronomistUserId)
            return Result<AgronomistAssignment>.Success(assignment);

        if (await CheckQuotaAsync(command.AgronomistUserId, cancellationToken) is { } quotaError)
            return Result<AgronomistAssignment>.Failure(quotaError.Error, quotaError.Code);

        assignment.Reassign(command.AgronomistUserId, timeProvider.GetUtcNow().UtcDateTime);

        try
        {
            await unitOfWork.CompleteAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result<AgronomistAssignment>.Failure(ProfilesErrors.AssignmentChanged,
                ProfilesError.PlotAlreadyAssigned);
        }

        await quotaLock.CommitAsync(cancellationToken);
        return Result<AgronomistAssignment>.Success(assignment);
    }

    private async Task<(Error Error, ProfilesError Code)?> CheckQuotaAsync(long agronomistUserId,
        CancellationToken cancellationToken)
    {
        var limit = await advisorPlotQuota.GetCurrentPlotLimitAsync(agronomistUserId, cancellationToken);
        if (limit is null)
            return (ProfilesErrors.AdvisorPlanRequired, ProfilesError.AdvisorPlotQuotaExceeded);

        var active = await agronomistAssignmentRepository.CountActiveByAgronomistUserIdAsync(agronomistUserId,
            cancellationToken);

        return active >= limit.Value
            ? (ProfilesErrors.AdvisorPlotQuotaExceeded, ProfilesError.AdvisorPlotQuotaExceeded)
            : null;
    }

    private static bool IsDuplicateKey(DbUpdateException exception) =>
        exception.InnerException is MySqlException { Number: DuplicateKeyErrorNumber };
}
