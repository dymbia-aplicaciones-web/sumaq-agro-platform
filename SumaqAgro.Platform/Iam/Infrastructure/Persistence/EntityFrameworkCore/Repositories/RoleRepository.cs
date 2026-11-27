using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Iam.Domain.Model.Entities;
using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Iam.Domain.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace SumaqAgro.Platform.Iam.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
///     Represents the role repository in the SumaqAgro platform.
/// </summary>
/// <param name="context">The <see cref="AppDbContext" /> to use.</param>
public class RoleRepository(AppDbContext context) : BaseRepository<Role>(context), IRoleRepository
{
    /// <inheritdoc />
    public async Task<Role?> FindByNameAsync(ERoles name, CancellationToken cancellationToken) =>
        await Context.Set<Role>().FirstOrDefaultAsync(role => role.Name == name, cancellationToken);

    /// <inheritdoc />
    public async Task<bool> ExistsByNameAsync(ERoles name, CancellationToken cancellationToken) =>
        await Context.Set<Role>().AnyAsync(role => role.Name == name, cancellationToken);
}
