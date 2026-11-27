using SumaqAgro.Platform.Iam.Domain.Model.Aggregates;
using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Shared.Domain.Repositories;

namespace SumaqAgro.Platform.Iam.Domain.Repositories;

/// <summary>
///     Represents the user repository in the SumaqAgro platform.
/// </summary>
public interface IUserRepository : IBaseRepository<User>
{
    /// <summary>
    ///     Finds a user by its email address.
    /// </summary>
    /// <param name="email">The email address to find.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The <see cref="User" /> if found, otherwise null.</returns>
    Task<User?> FindByEmailAsync(EmailAddress email, CancellationToken cancellationToken);

    /// <summary>
    ///     Tells whether an email address is already registered.
    /// </summary>
    /// <param name="email">The email address to check.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><c>true</c> when the email is registered, <c>false</c> otherwise.</returns>
    Task<bool> ExistsByEmailAsync(EmailAddress email, CancellationToken cancellationToken);

    /// <summary>
    ///     Opens the transaction that wraps the registration of a user and its initial profile.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The registration transaction.</returns>
    Task<IUserRegistrationTransaction> BeginRegistrationAsync(CancellationToken cancellationToken);

    /// <summary>
    ///     Stops tracking a user, so a failed insert does not keep it in the change tracker.
    /// </summary>
    /// <param name="user">The user to detach.</param>
    void Detach(User user);
}

/// <summary>
///     Transaction that wraps the registration of a user and its initial profile.
/// </summary>
public interface IUserRegistrationTransaction : IAsyncDisposable
{
    /// <summary>
    ///     Commits the registration.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task CommitAsync(CancellationToken cancellationToken);
}
