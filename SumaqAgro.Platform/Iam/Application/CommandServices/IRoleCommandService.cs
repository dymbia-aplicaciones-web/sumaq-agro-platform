using SumaqAgro.Platform.Iam.Domain.Model.Commands;
using SumaqAgro.Platform.Shared.Application.Model;

namespace SumaqAgro.Platform.Iam.Application.CommandServices;

/// <summary>
///     Represents the role command service in the SumaqAgro platform.
/// </summary>
public interface IRoleCommandService
{
    /// <summary>
    ///     Handles the seed roles command, adding the missing roles of the catalog.
    /// </summary>
    /// <param name="command">The <see cref="SeedRolesCommand" /> command to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A successful result once the catalog is complete.</returns>
    Task<Result> Handle(SeedRolesCommand command, CancellationToken cancellationToken);
}
