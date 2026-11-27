namespace SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;
public record Ruc
{
    public Ruc(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        value = value.Trim();
        if (value.Length != 11 || !value.All(char.IsAsciiDigit)) throw new ArgumentException("Invalid Ruc.");
        Value = value;
    }
    public string Value { get; }
    public const string Pattern = "^[0-9]{11}$";
}
