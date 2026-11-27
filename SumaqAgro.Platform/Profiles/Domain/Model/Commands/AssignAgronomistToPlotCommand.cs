namespace SumaqAgro.Platform.Profiles.Domain.Model.Commands;

/// <summary>
///     Command to assign an agronomist of a cooperative to a field plot.
/// </summary>
/// <param name="CooperativeId">The cooperative the assignment belongs to.</param>
/// <param name="AgronomistUserId">The IAM account of the agronomist.</param>
/// <param name="PlotId">The field plot to cover.</param>
public record AssignAgronomistToPlotCommand(long CooperativeId, long AgronomistUserId, long PlotId);
