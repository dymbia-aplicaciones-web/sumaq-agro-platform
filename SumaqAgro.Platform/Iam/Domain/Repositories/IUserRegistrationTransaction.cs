namespace SumaqAgro.Platform.Iam.Domain.Repositories;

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
