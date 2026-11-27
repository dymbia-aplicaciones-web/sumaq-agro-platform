using SumaqAgro.Platform.Crop.Domain.Model.Commands;
using SumaqAgro.Platform.Crop.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Crop.Interfaces.Rest.Transform;
public static class RecordPestReportCommandFromResourceAssembler
{
    public static RecordPestReportCommand ToCommandFromResource(RecordPestReportResource r) => new(r.PlotId,r.ReporterId,r.Description,r.Severity);
}
