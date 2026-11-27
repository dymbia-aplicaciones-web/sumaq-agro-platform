namespace SumaqAgro.Platform.Profiles.Interfaces.Acl;

/// <summary>
///     Facade of the Profiles context, used by the other bounded contexts.
/// </summary>
public interface IProfilesContextFacade
{
    Task AcceptAgronomistInvitations(long userId, string email, CancellationToken cancellationToken);
    /// <summary>
    ///     Tells whether a member belongs to a cooperative.
    /// </summary>
    /// <param name="cooperativeId">The identifier of the cooperative.</param>
    /// <param name="memberId">The identifier of the member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><c>true</c> when the member belongs to the cooperative, <c>false</c> otherwise.</returns>
    Task<bool> MemberBelongsAsync(long cooperativeId, long memberId, CancellationToken cancellationToken);

    /// <summary>
    ///     Creates the initial profile of a brand new account.
    /// </summary>
    /// <param name="userId">The identifier of the account.</param>
    /// <param name="firstName">The given names of the account owner.</param>
    /// <param name="lastName">The family names of the account owner.</param>
    void CreateInitialProfile(long userId, string firstName, string lastName);

    /// <summary>
    ///     Fetches the full name stored in the profile of an account.
    /// </summary>
    /// <param name="userId">The identifier of the account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The full name if the profile exists, otherwise null.</returns>
    Task<string?> FetchFullNameByUserId(long userId, CancellationToken cancellationToken);
}
