using SumaqAgro.Platform.Shared.Domain.Model.Events;
namespace SumaqAgro.Platform.Crop.Domain.Model.Events;
public record AgroclimaticAlertIssuedEvent(string Title,string Description,string Severity,string Region,DateTimeOffset IssuedAt,string Source) : IEvent;
