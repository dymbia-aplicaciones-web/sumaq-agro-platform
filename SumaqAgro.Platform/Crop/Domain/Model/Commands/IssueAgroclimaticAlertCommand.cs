namespace SumaqAgro.Platform.Crop.Domain.Model.Commands;
public record IssueAgroclimaticAlertCommand(string Title,string Description,string Severity,string Region,DateTimeOffset IssuedAt,string Source);
