namespace SumaqAgro.Platform.Crop.Domain.Model.ValueObjects;
public record NdviIndex
{
    public NdviIndex(double value) { if(!double.IsFinite(value) || value < -1 || value > 1) throw new ArgumentException("Invalid NdviIndex."); Value=value; }
    public double Value { get; }
}
