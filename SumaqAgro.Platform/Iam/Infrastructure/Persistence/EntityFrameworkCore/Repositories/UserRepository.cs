using SumaqAgro.Platform.Shared.Application.Internal.OutboundServices;
using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Iam.Domain.Model.Aggregates;
using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Iam.Domain.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace SumaqAgro.Platform.Iam.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
///     Represents the user repository in the SumaqAgro platform.
/// </summary>
/// <param name="context">The <see cref="AppDbContext" /> to use.</param>
public class UserRepository(AppDbContext context, IAfterCommitActions actions) : BaseRepository<User>(context), IUserRepository
{
    /// <inheritdoc />
    public async Task<User?> FindByEmailAsync(EmailAddress email, CancellationToken cancellationToken) =>
        await Context.Set<User>()
            .Include(user => user.Roles)
            .AsNoTracking()
            .AsSplitQuery()
            .SingleOrDefaultAsync(user => user.Email == email.Value, cancellationToken);

    /// <inheritdoc />
    public async Task<bool> ExistsByEmailAsync(EmailAddress email, CancellationToken cancellationToken) =>
        await Context.Set<User>().AnyAsync(user => user.Email == email.Value, cancellationToken);

    /// <inheritdoc />
    public async Task<IUserRegistrationTransaction> BeginRegistrationAsync(CancellationToken cancellationToken) =>
        new UserRegistrationTransaction(await Context.Database.BeginTransactionAsync(cancellationToken), actions);

    /// <inheritdoc />
    public void Detach(User user) => Context.Entry(user).State = EntityState.Detached;

    /// <inheritdoc />
    public new async Task<User?> FindByIdAsync(long id, CancellationToken cancellationToken = default) =>
        await Context.Set<User>()
            .Include(user => user.Roles)
            .FirstOrDefaultAsync(user => user.Id == new UserId(id), cancellationToken);

    /// <inheritdoc />
    public new async Task<User?> FindByIdAsNoTrackingAsync(long id, CancellationToken cancellationToken = default) =>
        await Context.Set<User>()
            .AsNoTracking()
            .AsSplitQuery()
            .Include(user => user.Roles)
            .FirstOrDefaultAsync(user => user.Id == new UserId(id), cancellationToken);

    /// <inheritdoc />
    public new async Task<IEnumerable<User>> ListAsNoTrackingAsync(CancellationToken cancellationToken = default) =>
        await Context.Set<User>()
            .AsNoTracking()
            .AsSplitQuery()
            .Include(user => user.Roles)
            .ToListAsync(cancellationToken);

}
