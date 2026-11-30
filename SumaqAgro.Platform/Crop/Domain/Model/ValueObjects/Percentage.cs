namespace SumaqAgro.Platform.Crop.Domain.Model.ValueObjects;
public record Percentage
{
    public Percentage(double value) { if(!double.IsFinite(value) || value < 0 || value > 100) throw new ArgumentException("Invalid Percentage."); Value=value; }
    public double Value { get; }
}
