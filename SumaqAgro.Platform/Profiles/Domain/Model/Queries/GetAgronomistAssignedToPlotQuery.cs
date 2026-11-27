namespace SumaqAgro.Platform.Profiles.Domain.Model.Queries;

/// <summary>
///     Query to get the active agronomist assignment of a field plot.
/// </summary>
/// <param name="PlotId">The identifier of the field plot.</param>
public record GetAgronomistAssignedToPlotQuery(long PlotId);
