namespace SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;
public record EmailAddress
{
    public EmailAddress(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        value = value.Trim().ToLowerInvariant();
        if (value.Length > 150 || !System.Text.RegularExpressions.Regex.IsMatch(value, @"^[A-Za-z0-9+_.-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$")) throw new ArgumentException("Invalid email.");
        Address = value;
    }
    public string Address { get; }

}
