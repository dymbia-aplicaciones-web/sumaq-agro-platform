namespace SumaqAgro.Platform.Crop.Domain.Model.ValueObjects;
public record NdwiIndex
{
    public NdwiIndex(double value) { if(!double.IsFinite(value) || value < -1 || value > 1) throw new ArgumentException("Invalid NdwiIndex."); Value=value; }
    public double Value { get; }
}
