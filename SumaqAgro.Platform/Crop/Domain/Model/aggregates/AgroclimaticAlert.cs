using SumaqAgro.Platform.Shared.Domain.Model.Aggregates.Internal;
using SumaqAgro.Platform.Crop.Domain.Model.Events;
using SumaqAgro.Platform.Crop.Domain.Model.ValueObjects;
namespace SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
public class AgroclimaticAlert : AggregateRoot
{
    private AgroclimaticAlert() { }
    public AgroclimaticAlert(string title, string description, string severity, string region, DateTimeOffset issuedAt, string source)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title); ArgumentException.ThrowIfNullOrWhiteSpace(description); ArgumentException.ThrowIfNullOrWhiteSpace(region); ArgumentException.ThrowIfNullOrWhiteSpace(source);
        if (!Enum.GetNames<AgroclimaticAlertSeverity>().Contains(severity)) throw new ArgumentException("Invalid severity.");
        Title=title.Trim(); Description=description; Severity=severity; Region=region.Trim(); IssuedAt=issuedAt.ToUniversalTime(); Source=source.Trim();
        AddDomainEvent(new AgroclimaticAlertIssuedEvent(Title,Description,Severity,Region,issuedAt,Source));
    }

    public long Id { get; private set; }
    public string Title { get; private set; } = "";
    public string Description { get; private set; } = "";
    public string Severity { get; private set; } = "";
    public string Region { get; private set; } = "";
    public DateTimeOffset IssuedAt { get; private set; }
    public string Source { get; private set; } = "";
}
