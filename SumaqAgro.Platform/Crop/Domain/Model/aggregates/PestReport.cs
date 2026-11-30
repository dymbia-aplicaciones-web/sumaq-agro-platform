using SumaqAgro.Platform.Shared.Domain.Model.Aggregates.Internal;
using SumaqAgro.Platform.Crop.Domain.Model.Events;
using SumaqAgro.Platform.Crop.Domain.Model.ValueObjects;
namespace SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
public class PestReport : AggregateRoot
{
    private PestReport() { }
    public PestReport(long plotId, long reporterId, string description, string severity)
    {
        if (plotId <= 0 || reporterId <= 0 || description?.Trim().Length is not >= 10 || !Enum.GetNames<PestReportSeverity>().Contains(severity)) throw new ArgumentException("Invalid pest report.");
        PlotId=plotId; ReporterId=reporterId; Description=description.Trim(); Severity=severity;
    }

    public long Id { get; private set; }
    public long PlotId { get; private set; }
    public long ReporterId { get; private set; }
    public string Description { get; private set; } = "";
    public string Severity { get; private set; } = "";

    public string Status { get; private set; } = "PENDING";

    public void OnRecorded() => AddDomainEvent(new PestReportRecordedEvent(Id,PlotId,ReporterId));
    public void MarkInspected() { if(Status != "PENDING") throw new InvalidOperationException("Only pending reports can be inspected."); Status="INSPECTED"; }
    public void Resolve() { if(Status != "INSPECTED") throw new InvalidOperationException("Only inspected reports can be resolved."); Status="RESOLVED"; }
}
