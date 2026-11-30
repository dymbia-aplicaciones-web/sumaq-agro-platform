namespace SumaqAgro.Platform.Iam.Interfaces.Acl;

/// <summary>
///     Facade of the IAM context, used by the other bounded contexts.
/// </summary>
public interface IIamContextFacade
{
    Task<long> FetchUserIdByEmail(string email, CancellationToken cancellationToken);
    Task<string> FetchEmailByUserId(long userId, CancellationToken cancellationToken);
    Task<bool> UserHasRole(long userId, string roleName, CancellationToken cancellationToken);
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
