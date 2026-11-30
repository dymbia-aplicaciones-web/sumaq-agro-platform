using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Profiles.Domain.Model.Entities;
using SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Profiles.Domain.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace SumaqAgro.Platform.Profiles.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
///     Represents the cooperative repository in the SumaqAgro platform.
/// </summary>
/// <param name="context">The <see cref="AppDbContext" /> to use.</param>
public class CooperativeRepository(AppDbContext context)
    : BaseRepository<Cooperative>(context), ICooperativeRepository
{
    public Task<bool> ExistsByRucAsync(string ruc, long? exceptId, CancellationToken ct) =>
        Context.Set<Cooperative>().AnyAsync(c => c.Ruc == ruc && (exceptId == null || c.Id != new CooperativeId(exceptId.Value)), ct);
    public new Task<Cooperative?> FindByIdAsync(long id, CancellationToken cancellationToken = default) =>
        Context.Set<Cooperative>().Include(c => c.Members).Include(c => c.Invitations).AsSplitQuery().SingleOrDefaultAsync(c => c.Id == new CooperativeId(id), cancellationToken);
    public new Task<Cooperative?> FindByIdAsNoTrackingAsync(long id, CancellationToken cancellationToken = default) =>
        Context.Set<Cooperative>().AsNoTracking().Include(c => c.Members).Include(c => c.Invitations).AsSplitQuery().SingleOrDefaultAsync(c => c.Id == new CooperativeId(id), cancellationToken);

    /// <inheritdoc />
    public async Task<bool> ExistsByIdAsync(long cooperativeId, CancellationToken cancellationToken) =>
        await Context.Set<Cooperative>()
            .AnyAsync(cooperative => cooperative.Id == new CooperativeId(cooperativeId), cancellationToken);

    /// <inheritdoc />
    public async Task<IEnumerable<Cooperative>> FindByManagerUserIdAsync(long managerUserId,
        CancellationToken cancellationToken) =>
        await Context.Set<Cooperative>()
            .AsNoTracking()
            .Where(cooperative => cooperative.ManagerUserId == managerUserId)
            .OrderBy(cooperative => cooperative.Id)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IEnumerable<CooperativeMember>> FindMembersByCooperativeIdAsync(long cooperativeId,
        CancellationToken cancellationToken) =>
        await Context.Set<CooperativeMember>()
            .AsNoTracking()
            .Where(member => member.CooperativeId == new CooperativeId(cooperativeId))
            .OrderBy(member => member.Id)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IEnumerable<CooperativeMember>> FindMembersByUserIdAsync(long userId,
        CancellationToken cancellationToken) =>
        await Context.Set<CooperativeMember>()
            .AsNoTracking()
            .Where(member => member.UserId == userId)
            .OrderBy(member => member.Id)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<CooperativeMember?> FindMemberAsync(long cooperativeId, long memberId,
        CancellationToken cancellationToken) =>
        await Context.Set<CooperativeMember>()
            .SingleOrDefaultAsync(
                member => member.CooperativeId == new CooperativeId(cooperativeId) && member.Id == new CooperativeMemberId(memberId),
                cancellationToken);

    /// <inheritdoc />
    public async Task<CooperativeMember?> FindMemberByDniAsync(long cooperativeId, string dni,
        CancellationToken cancellationToken) =>
        await Context.Set<CooperativeMember>()
            .SingleOrDefaultAsync(member => member.CooperativeId == new CooperativeId(cooperativeId) && member.Dni == dni,
                cancellationToken);

    /// <inheritdoc />
    public async Task<bool> MemberBelongsAsync(long cooperativeId, long memberId,
        CancellationToken cancellationToken) =>
        await Context.Set<CooperativeMember>()
            .AnyAsync(member => member.CooperativeId == new CooperativeId(cooperativeId) && member.Id == new CooperativeMemberId(memberId),
                cancellationToken);

    /// <inheritdoc />
    public async Task<IEnumerable<AgronomistInvitation>> FindInvitationsByCooperativeIdAsync(long cooperativeId,
        CancellationToken cancellationToken) =>
        await Context.Set<AgronomistInvitation>()
            .AsNoTracking()
            .Where(invitation => invitation.CooperativeId == new CooperativeId(cooperativeId))
            .OrderBy(invitation => invitation.Id)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IEnumerable<AgronomistInvitation>> FindPendingInvitationsByEmailAsync(string email,
        CancellationToken cancellationToken) =>
        await Context.Set<AgronomistInvitation>()
            .Where(invitation => invitation.Email == email && invitation.Status == EInvitationStatus.Pending)
            .ToListAsync(cancellationToken);
}
