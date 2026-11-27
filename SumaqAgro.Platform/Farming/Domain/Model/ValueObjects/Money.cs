namespace SumaqAgro.Platform.Farming.Domain.Model.ValueObjects;
public record Money
{
    public Money(decimal amount, string currency = "PEN")
    {
        if (amount < 0 || currency.Length != 3 || currency.Any(c => c is < 'A' or > 'Z')) throw new ArgumentException("Invalid amount or currency.");
        Amount = Math.Round(amount, 2, MidpointRounding.AwayFromZero); Currency = currency;
    }
    public decimal Amount { get; }
    public string Currency { get; }
    public Money Multiply(decimal factor) => new(Amount * factor, Currency);
    public Money Divide(decimal divisor) => new(Amount / divisor, Currency);
}
