namespace SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;

/// <summary>
///     Represents the email address of a person in the Profiles bounded context.
/// </summary>
public sealed record EmailAddress
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="EmailAddress" /> value object.
    /// </summary>
    /// <param name="value">The email address, normalized to lower case.</param>
    public EmailAddress(string value)
    {
        Value = value.Trim().ToLowerInvariant();
    }

    /// <summary>
    ///     Gets the normalized email address.
    /// </summary>
    public string Value { get; }

    public override string ToString() => Value;
}
