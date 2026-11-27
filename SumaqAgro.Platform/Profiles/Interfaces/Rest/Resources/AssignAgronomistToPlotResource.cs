using System.ComponentModel.DataAnnotations;

namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

/// <summary>
///     Assign agronomist to plot resource for the REST API.
/// </summary>
/// <param name="CooperativeId">The cooperative the assignment belongs to.</param>
/// <param name="AgronomistUserId">The IAM account of the agronomist.</param>
/// <param name="PlotId">The field plot to cover.</param>
public record AssignAgronomistToPlotResource(
    [property: Range(1, long.MaxValue)] long CooperativeId,
    [property: Range(1, long.MaxValue)] long AgronomistUserId,
    [property: Range(1, long.MaxValue)] long PlotId);
