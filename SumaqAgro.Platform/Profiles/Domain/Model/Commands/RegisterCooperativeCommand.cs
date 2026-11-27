namespace SumaqAgro.Platform.Profiles.Domain.Model.Commands;

public record RegisterCooperativeCommand(ValueObjects.Ruc Ruc, string Name, string Region, long ManagerUserId, string? InstitutionalEmail = null, string? LegalRepresentative = null, string? HeadquartersAddress = null, string? SwitchboardPhone = null);
