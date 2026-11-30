using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Commands;

namespace SumaqAgro.Platform.Subscriptions.Application.CommandServices;

/// <summary>
///     Represents the plan command service in the SumaqAgro platform.
/// </summary>
public interface IPlanCommandService
{
    /// <summary>
    ///     Handles the seed plans command, adding the missing plans of the catalog.
    /// </summary>
    /// <param name="command">The <see cref="SeedPlansCommand" /> command to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A successful result once the catalog is complete.</returns>
    Task<Result> Handle(SeedPlansCommand command, CancellationToken cancellationToken);
}
