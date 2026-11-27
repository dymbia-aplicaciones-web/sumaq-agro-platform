using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using SumaqAgro.Platform.Profiles.Application.CommandServices;
using SumaqAgro.Platform.Profiles.Domain.Model;
using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Domain.Model.Entities;
using SumaqAgro.Platform.Profiles.Domain.Model.Errors;
using SumaqAgro.Platform.Profiles.Domain.Repositories;
using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Shared.Domain.Repositories;

namespace SumaqAgro.Platform.Profiles.Application.Internal.CommandServices;

/// <summary>
///     Cooperative command service.
/// </summary>
/// <param name="cooperativeRepository">The cooperative repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public class CooperativeCommandService(ICooperativeRepository cooperativeRepository, IUnitOfWork unitOfWork)
    : ICooperativeCommandService
{
    private const int DuplicateKeyErrorNumber = 1062;

    /// <inheritdoc />
    public async Task<Result<Cooperative>> Handle(RegisterCooperativeCommand command,
        CancellationToken cancellationToken)
    {
        var cooperative = new Cooperative(command);
        await cooperativeRepository.AddAsync(cooperative, cancellationToken);

        try
        {
            await unitOfWork.CompleteAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsDuplicateKey(exception))
        {
            return Result<Cooperative>.Failure(ProfilesErrors.DuplicateRuc, ProfilesError.DuplicateRuc);
        }

        return Result<Cooperative>.Success(cooperative);
    }

    /// <inheritdoc />
    public async Task<Result<Cooperative>> Handle(UpdateCooperativeCommand command,
        CancellationToken cancellationToken)
    {
        var cooperative = await cooperativeRepository.FindByIdAsync(command.CooperativeId, cancellationToken);
        if (cooperative is null)
            return Result<Cooperative>.Failure(ProfilesErrors.CooperativeNotFound, ProfilesError.CooperativeNotFound);

        cooperative.Update(command);

        try
        {
            await unitOfWork.CompleteAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsDuplicateKey(exception))
        {
            return Result<Cooperative>.Failure(ProfilesErrors.DuplicateRuc, ProfilesError.DuplicateRuc);
        }

        return Result<Cooperative>.Success(cooperative);
    }

    /// <inheritdoc />
    public async Task<Result<CooperativeMember>> Handle(AddCooperativeMemberCommand command,
        CancellationToken cancellationToken)
    {
        var cooperative = await cooperativeRepository.FindByIdAsync(command.CooperativeId, cancellationToken);
        if (cooperative is null)
            return Result<CooperativeMember>.Failure(ProfilesErrors.CooperativeNotFound,
                ProfilesError.CooperativeNotFound);

        var member = cooperative.AddMember(new CooperativeMember(command));

        try
        {
            await unitOfWork.CompleteAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsDuplicateKey(exception))
        {
            return Result<CooperativeMember>.Failure(ProfilesErrors.DuplicateDni, ProfilesError.DuplicateDni);
        }

        return Result<CooperativeMember>.Success(member);
    }

    /// <inheritdoc />
    public async Task<Result<CooperativeMember>> Handle(LinkCooperativeMemberAccountCommand command,
        CancellationToken cancellationToken)
    {
        var member = await cooperativeRepository.FindMemberAsync(command.CooperativeId, command.MemberId,
            cancellationToken);
        if (member is null)
            return Result<CooperativeMember>.Failure(ProfilesErrors.CooperativeMemberNotFound,
                ProfilesError.CooperativeMemberNotFound);

        member.LinkAccount(command.UserId);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<CooperativeMember>.Success(member);
    }

    /// <inheritdoc />
    public async Task<Result<AgronomistInvitation>> Handle(InviteAgronomistCommand command,
        CancellationToken cancellationToken)
    {
        var cooperative = await cooperativeRepository.FindByIdAsync(command.CooperativeId, cancellationToken);
        if (cooperative is null)
            return Result<AgronomistInvitation>.Failure(ProfilesErrors.CooperativeNotFound,
                ProfilesError.CooperativeNotFound);

        var invitation = cooperative.Invite(new AgronomistInvitation(command));
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<AgronomistInvitation>.Success(invitation);
    }

    /// <inheritdoc />
    public async Task<Result> Handle(AcceptAgronomistInvitationsCommand command, CancellationToken cancellationToken)
    {
        var email = command.Email.Trim().ToLowerInvariant();
        var invitations = await cooperativeRepository.FindPendingInvitationsByEmailAsync(email, cancellationToken);

        var accepted = false;
        foreach (var invitation in invitations)
        {
            invitation.Accept();
            accepted = true;
        }

        if (accepted) await unitOfWork.CompleteAsync(cancellationToken);

        return Result.Success();
    }

    private static bool IsDuplicateKey(DbUpdateException exception) =>
        exception.InnerException is MySqlException { Number: DuplicateKeyErrorNumber };
}
