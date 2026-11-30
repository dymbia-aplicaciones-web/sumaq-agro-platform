namespace SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;
public record PhoneNumber
{
    public PhoneNumber(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        value = value.Trim();
        if (value.Length > 15) throw new ArgumentException("Invalid phone number.");
        Value = value;
    }
    public string Value { get; }

}
