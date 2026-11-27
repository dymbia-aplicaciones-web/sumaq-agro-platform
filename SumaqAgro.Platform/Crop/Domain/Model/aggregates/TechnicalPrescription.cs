using SumaqAgro.Platform.Shared.Domain.Model.Aggregates.Internal;
using SumaqAgro.Platform.Crop.Domain.Model.Events;
using SumaqAgro.Platform.Crop.Domain.Model.ValueObjects;
namespace SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
public class TechnicalPrescription : AggregateRoot
{
    private TechnicalPrescription() { }
    public TechnicalPrescription(long pestReportId, long plotId, long agronomistId, string product, string dosage, string instructions, DateOnly applicationDate,DateOnly today)
    {
        if(applicationDate < today) throw new ArgumentException("Application date cannot precede today.");
        if (pestReportId <= 0 || plotId <= 0 || agronomistId <= 0) throw new ArgumentException("Identifiers must be positive.");
        ArgumentException.ThrowIfNullOrWhiteSpace(product); ArgumentException.ThrowIfNullOrWhiteSpace(dosage); ArgumentException.ThrowIfNullOrWhiteSpace(instructions);
        PestReportId=pestReportId; PlotId=plotId; AgronomistId=agronomistId; Product=product.Trim(); Dosage=dosage.Trim(); Instructions=instructions.Trim(); ApplicationDate=applicationDate;
    }

    public long Id { get; private set; }
    public long PestReportId { get; private set; }
    public long PlotId { get; private set; }
    public long AgronomistId { get; private set; }
    public string Product { get; private set; } = "";
    public string Dosage { get; private set; } = "";
    public string Instructions { get; private set; } = "";
    public DateOnly ApplicationDate { get; private set; }

    public string Status { get; private set; } = "ISSUED";
    public DateTimeOffset? AppliedAt { get; private set; }

    public void RegisterApplication(DateTimeOffset now)
    {
        if (Status == "APPLIED") throw new InvalidOperationException("Prescription already applied.");
        AppliedAt = now;
        Status = "APPLIED";
    }
}
