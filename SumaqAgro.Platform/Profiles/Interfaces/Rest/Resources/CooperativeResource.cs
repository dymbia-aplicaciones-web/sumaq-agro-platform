namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

public record CooperativeResource(
    long Id,
    string Ruc,
    string BusinessName,
    string Region,
    long ManagerUserId,
    string? InstitutionalEmail,
    string? LegalRepresentative,
    string? HeadquartersAddress,
    string? SwitchboardPhone);
