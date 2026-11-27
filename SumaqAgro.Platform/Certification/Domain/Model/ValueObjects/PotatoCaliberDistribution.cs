namespace SumaqAgro.Platform.Certification.Domain.Model.ValueObjects;
public sealed record PotatoCaliberDistribution
{
    public decimal First { get; }
    public decimal Second { get; }
    public decimal Third { get; }
    public decimal Damage { get; }
    public bool HasValidTotal => First + Second + Third == 100;
    public PotatoCaliberDistribution(decimal first,decimal second,decimal third,decimal damage)
    {
        First=new Percentage(first).Value; Second=new Percentage(second).Value;
        Third=new Percentage(third).Value; Damage=new Percentage(damage).Value;
        if(!HasValidTotal) throw new ArgumentException("Potato caliber shares must add up to 100.");
    }
}
