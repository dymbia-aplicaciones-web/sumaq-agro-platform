namespace SumaqAgro.Platform.Iam.Interfaces.Acl;

/// <summary>
///     Facade of the IAM context, used by the other bounded contexts.
/// </summary>
public interface IIamContextFacade
{
    /// <summary>
    ///     Fetches the account that owns an email address.
    /// </summary>
    /// <param name="email">The email address of the account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account if found, otherwise null.</returns>
    Task<IamAccount?> FetchAccountByEmail(string email, CancellationToken cancellationToken);

    /// <summary>
    ///     Fetches an account by its identifier.
    /// </summary>
    /// <param name="userId">The identifier of the account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account if found, otherwise null.</returns>
    Task<IamAccount?> FetchAccountByUserId(long userId, CancellationToken cancellationToken);

    /// <summary>
    ///     Tells whether an account exists.
    /// </summary>
    /// <param name="userId">The identifier of the account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><c>true</c> when the account exists, <c>false</c> otherwise.</returns>
    Task<bool> ExistsUser(long userId, CancellationToken cancellationToken);
}

/// <summary>
///     Read model of an IAM account exposed to the other bounded contexts.
/// </summary>
/// <param name="Id">The identifier of the account.</param>
/// <param name="Email">The email address of the account.</param>
/// <param name="Roles">The role names granted to the account.</param>
public record IamAccount(long Id, string Email, IReadOnlyCollection<string> Roles)
{
    /// <summary>
    ///     Gets the first role granted to the account, or an empty string when it holds none.
    /// </summary>
    public string Role => Roles.FirstOrDefault() ?? string.Empty;

    /// <summary>
    ///     Tells whether the account holds a role.
    /// </summary>
    /// <param name="roleName">The role name, for example <c>ROLE_FARMER</c>.</param>
    /// <returns><c>true</c> when the role is granted, <c>false</c> otherwise.</returns>
    public bool HasRole(string roleName) => Roles.Contains(roleName);
}
