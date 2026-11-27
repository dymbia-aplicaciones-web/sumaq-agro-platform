namespace SumaqAgro.Platform.Profiles.Domain.Model.Commands;

public record UpdateCooperativeCommand(long CooperativeId, ValueObjects.Ruc Ruc, string Name, string Region, string InstitutionalEmail, string LegalRepresentative, string HeadquartersAddress, string SwitchboardPhone);
