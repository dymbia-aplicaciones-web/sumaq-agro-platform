namespace SumaqAgro.Platform.Crop.Domain.Model.Commands;
public record PublishRegionalBulletinCommand(long AgronomistId,string Region,string Title,string? Content);
