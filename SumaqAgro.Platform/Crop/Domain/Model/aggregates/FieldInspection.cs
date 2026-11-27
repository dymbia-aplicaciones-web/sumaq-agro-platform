using SumaqAgro.Platform.Shared.Domain.Model.Aggregates.Internal;
using SumaqAgro.Platform.Crop.Domain.Model.Events;
using SumaqAgro.Platform.Crop.Domain.Model.ValueObjects;
namespace SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
public class FieldInspection : AggregateRoot
{
    private FieldInspection() { }
    public FieldInspection(long pestReportId, long plotId, long agronomistId, DateTimeOffset scheduledAt,DateTimeOffset currentTime)
    {
        if(scheduledAt <= currentTime) throw new ArgumentException("Inspection must be scheduled in the future.");
        if (pestReportId <= 0 || plotId <= 0 || agronomistId <= 0) throw new ArgumentException("Identifiers must be positive.");
        PestReportId=pestReportId; PlotId=plotId; AgronomistId=agronomistId; ScheduledAt=scheduledAt.ToUniversalTime();
    }

    public long Id { get; private set; }
    public long PestReportId { get; private set; }
    public long PlotId { get; private set; }
    public long AgronomistId { get; private set; }
    public DateTimeOffset ScheduledAt { get; private set; }

    public string Status { get; private set; } = "SCHEDULED";
    public string? Findings { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }

    public void Complete(string findings, DateTimeOffset now)
    {
        if (Status != "SCHEDULED" || Id <= 0 || now < ScheduledAt) throw new InvalidOperationException("Inspection cannot be completed now.");
        if (findings?.Trim().Length is not >= 10) throw new ArgumentException("Findings require at least 10 characters.");
        AddDomainEvent(new FieldInspectionCompletedEvent(Id,PestReportId,PlotId,now));
        Findings = findings.Trim();
        CompletedAt = now;
        Status = "COMPLETED";
    }
}
