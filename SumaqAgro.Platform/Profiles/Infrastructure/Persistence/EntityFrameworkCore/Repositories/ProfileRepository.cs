using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Profiles.Domain.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace SumaqAgro.Platform.Profiles.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
///     Represents the profile repository in the SumaqAgro platform.
/// </summary>
/// <param name="context">The <see cref="AppDbContext" /> to use.</param>
public class ProfileRepository(AppDbContext context) : BaseRepository<Profile>(context), IProfileRepository
{
    /// <inheritdoc />
    public async Task<Profile?> FindByUserIdAsync(long userId, CancellationToken cancellationToken) =>
        await Context.Set<Profile>().SingleOrDefaultAsync(profile => profile.UserId == userId, cancellationToken);

    /// <inheritdoc />
    public async Task<IEnumerable<Profile>> ListByUserIdAsync(long? userId, CancellationToken cancellationToken) =>
        await Context.Set<Profile>()
            .AsNoTracking()
            .Where(profile => userId == null || profile.UserId == userId)
            .OrderBy(profile => profile.Id)
            .ToListAsync(cancellationToken);
}
