namespace SumaqAgro.Platform.Profiles.Domain.Model.Queries;

/// <summary>
///     Query to get the agronomist assignments of a field plot.
/// </summary>
/// <param name="PlotId">The identifier of the field plot.</param>
public record GetAgronomistAssignmentsByPlotIdQuery(long PlotId);
