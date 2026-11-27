namespace SumaqAgro.Platform.Certification.Domain.Model.ValueObjects;

public sealed record Percentage
{
    public decimal Value { get; }
    public Percentage(decimal value)
    {
        if (value is < 0 or > 100) throw new ArgumentException("Percentage must be between 0 and 100.");
        Value = value;
    }
}
