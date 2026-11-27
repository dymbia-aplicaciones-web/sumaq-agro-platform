using SumaqAgro.Platform.Iam.Domain.Model.Aggregates;

namespace SumaqAgro.Platform.Iam.Domain.Repositories;

/// <summary>
///     Represents the password reset token repository in the SumaqAgro platform.
/// </summary>
public interface IPasswordResetTokenRepository
{
    /// <summary>
    ///     Adds a token to the repository.
    /// </summary>
    /// <param name="token">The token to add.</param>
    void Add(PasswordResetToken token);

    /// <summary>
    ///     Finds a token by the digest of its secret.
    /// </summary>
    /// <param name="digest">The hex digest of the secret.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The <see cref="PasswordResetToken" /> if found, otherwise null.</returns>
    Task<PasswordResetToken?> FindByDigestAsync(string digest, CancellationToken cancellationToken);
}
