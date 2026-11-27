namespace SumaqAgro.Platform.Farming.Domain.Model.ValueObjects;
public record SoilBaseline
{
    public SoilBaseline(decimal ph, string texture, decimal organicMatterPercentage, DateOnly recordedAt)
    {
        if (ph is < 0 or > 14 || organicMatterPercentage is < 0 or > 100 || recordedAt > DateOnly.FromDateTime(DateTime.Today)) throw new ArgumentException("Invalid soil analysis.");
        if (texture is not ("SANDY" or "LOAMY" or "CLAY" or "SILTY" or "SANDY_LOAM" or "CLAY_LOAM")) throw new ArgumentException("Unsupported soil texture.");
        Ph = Math.Round(ph, 2, MidpointRounding.AwayFromZero); Texture = texture;
        OrganicMatterPercentage = Math.Round(organicMatterPercentage, 2, MidpointRounding.AwayFromZero); RecordedAt = recordedAt;
    }
    public decimal Ph { get; private init; }
    public string Texture { get; private init; }
    public decimal OrganicMatterPercentage { get; private init; }
    public DateOnly RecordedAt { get; private init; }
}
