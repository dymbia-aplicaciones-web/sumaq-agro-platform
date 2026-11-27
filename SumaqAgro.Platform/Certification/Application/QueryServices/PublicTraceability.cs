namespace SumaqAgro.Platform.Certification.Application.QueryServices;

public sealed record PublicTraceability(string CertificateNumber, string Status, bool Authentic, string? BatchCode, string? CropType, string? QualityCategory, decimal? QualityScore, string? PlotName, string? Region, string? SeedVariety);
