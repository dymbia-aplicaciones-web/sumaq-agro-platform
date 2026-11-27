namespace SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;

/// <summary>
///     Represents the phone number of a profile.
/// </summary>
public sealed record PhoneNumber
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="PhoneNumber" /> value object.
    /// </summary>
    /// <param name="value">The phone number, at most 15 characters.</param>
    /// <exception cref="ArgumentException">Thrown when the phone number is longer than 15 characters.</exception>
    public PhoneNumber(string value)
    {
        var normalized = value.Trim();
        if (normalized.Length > 15)
            throw new ArgumentException("Expected at most 15 characters.", nameof(value));
        Value = normalized;
    }

    /// <summary>
    ///     Gets the normalized phone number.
    /// </summary>
    public string Value { get; }

    public override string ToString() => Value;
}
