namespace SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;
public record Dni
{
    public Dni(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        value = value.Trim();
        if (value.Length != 8 || !value.All(char.IsAsciiDigit)) throw new ArgumentException("Invalid Dni.");
        Value = value;
    }
    public string Value { get; }
    public const string Pattern = "^[0-9]{8}$";
}
