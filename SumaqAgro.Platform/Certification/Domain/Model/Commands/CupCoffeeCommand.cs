using SumaqAgro.Platform.Certification.Domain.Model.ValueObjects;
namespace SumaqAgro.Platform.Certification.Domain.Model.Commands;

public sealed record CupCoffeeCommand(long Id, CoffeeCuppingScores Scores, bool FermentDefect);
