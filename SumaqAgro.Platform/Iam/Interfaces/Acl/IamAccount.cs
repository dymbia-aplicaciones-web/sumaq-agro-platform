namespace SumaqAgro.Platform.Iam.Interfaces.Acl;

public record IamAccount(long Id, string Email, IReadOnlyCollection<string> Roles)
{
    public string Role => Roles.FirstOrDefault() ?? string.Empty;
    public bool HasRole(string roleName) => Roles.Contains(roleName);
}
