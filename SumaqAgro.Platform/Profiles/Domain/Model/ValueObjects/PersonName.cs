namespace SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;
public record PersonName
{
    public PersonName(string firstName, string lastName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
        ArgumentException.ThrowIfNullOrWhiteSpace(lastName);
        FirstName = firstName.Trim(); LastName = lastName.Trim();
        if (FirstName.Length > 100 || LastName.Length > 100) throw new ArgumentException("Names must contain at most 100 characters.");
    }
    public string FirstName { get; }
    public string LastName { get; }
    public string FullName => $"{FirstName} {LastName}";
}
