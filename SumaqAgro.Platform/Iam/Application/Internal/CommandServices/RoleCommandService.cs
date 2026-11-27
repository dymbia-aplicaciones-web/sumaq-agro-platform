using SumaqAgro.Platform.Iam.Application.CommandServices;
using SumaqAgro.Platform.Iam.Domain.Model.Commands;
using SumaqAgro.Platform.Iam.Domain.Model.Entities;
using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Iam.Domain.Repositories;
using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Shared.Domain.Repositories;

namespace SumaqAgro.Platform.Iam.Application.Internal.CommandServices;

/// <summary>
///     Role command service.
/// </summary>
/// <param name="roleRepository">The role repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public class RoleCommandService(IRoleRepository roleRepository, IUnitOfWork unitOfWork) : IRoleCommandService
{
    /// <inheritdoc />
    public async Task<Result> Handle(SeedRolesCommand command, CancellationToken cancellationToken)
    {
        var added = false;

        foreach (var name in Enum.GetValues<ERoles>())
        {
            if (await roleRepository.ExistsByNameAsync(name, cancellationToken)) continue;
            await roleRepository.AddAsync(new Role(name), cancellationToken);
            added = true;
        }

        if (added) await unitOfWork.CompleteAsync(cancellationToken);

        return Result.Success();
    }
}
