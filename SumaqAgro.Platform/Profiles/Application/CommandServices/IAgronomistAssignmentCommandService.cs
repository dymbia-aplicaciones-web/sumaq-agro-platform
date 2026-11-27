using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Shared.Application.Model;

namespace SumaqAgro.Platform.Profiles.Application.CommandServices;

/// <summary>
///     Represents the agronomist assignment command service in the SumaqAgro platform.
/// </summary>
public interface IAgronomistAssignmentCommandService
{
    /// <summary>
    ///     Handles the assign agronomist to plot command.
    /// </summary>
    /// <param name="command">The <see cref="AssignAgronomistToPlotCommand" /> command to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created <see cref="AgronomistAssignment" />.</returns>
    Task<Result<AgronomistAssignment>> Handle(AssignAgronomistToPlotCommand command,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the reassign agronomist to plot command.
    /// </summary>
    /// <param name="command">The <see cref="ReassignAgronomistToPlotCommand" /> command to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reassigned <see cref="AgronomistAssignment" />.</returns>
    Task<Result<AgronomistAssignment>> Handle(ReassignAgronomistToPlotCommand command,
        CancellationToken cancellationToken);
}
