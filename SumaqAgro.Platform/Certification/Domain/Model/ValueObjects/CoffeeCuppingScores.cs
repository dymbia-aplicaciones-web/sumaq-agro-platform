namespace SumaqAgro.Platform.Certification.Domain.Model.ValueObjects;

public sealed record CoffeeCuppingScores
{
    public Percentage Aroma { get; }
    public Percentage Flavor { get; }
    public Percentage Acidity { get; }
    public Percentage Body { get; }
    public Percentage TotalScore { get; }
    public CoffeeCuppingScores(decimal aroma, decimal flavor, decimal acidity, decimal body, decimal totalScore)
    {
        Aroma = new(aroma); Flavor = new(flavor); Acidity = new(acidity); Body = new(body); TotalScore = new(totalScore);
    }
}
