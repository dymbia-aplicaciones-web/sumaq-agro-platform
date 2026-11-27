namespace SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;

/// <summary>
///     Represents the name of a person.
/// </summary>
/// <param name="FirstName">The given names.</param>
/// <param name="LastName">The family names.</param>
public record PersonName(string FirstName, string LastName)
{
    /// <summary>
    ///     Gets the full name, with the given and family names separated by a space.
    /// </summary>
    public string FullName => $"{FirstName} {LastName}".Trim();

    public override string ToString() => FullName;
}
