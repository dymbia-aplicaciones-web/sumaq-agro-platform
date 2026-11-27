namespace SumaqAgro.Platform.Certification.Domain.Model.Commands;

public sealed record ExtractRepresentativeSampleCommand(long Id, string Identifier, decimal Weight);
