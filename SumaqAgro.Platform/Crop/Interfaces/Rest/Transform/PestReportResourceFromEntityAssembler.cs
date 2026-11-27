using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Crop.Interfaces.Rest.Transform;
public static class PestReportResourceFromEntityAssembler
{
    public static PestReportResource ToResourceFromEntity(PestReport e) => new(e.Id,e.PlotId,e.ReporterId,e.Description,e.Severity,e.Status);
}
