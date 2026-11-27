using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Iam.Domain.Model.Entities;

/// <summary>
///     Single use token that authorizes replacing the password of a <see cref="User" />.
/// </summary>
/// <remarks>
///     Only the digest of the secret is stored, so a database dump cannot be used to reset passwords.
/// </remarks>
public class PasswordResetToken
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="PasswordResetToken" /> aggregate.
    /// </summary>
    /// <param name="digest">The hex digest of the secret sent by email.</param>
    /// <param name="userId">The owner of the account to recover.</param>
    /// <param name="expiresAt">The UTC instant after which the token is no longer valid.</param>
    public PasswordResetToken(string digest, UserId userId, DateTime expiresAt)
    {
        if (userId.Value <= 0) throw new ArgumentOutOfRangeException(nameof(userId));
        if (digest.Length != 64 || !System.Text.RegularExpressions.Regex.IsMatch(digest, "^[0-9a-f]{64}$"))
            throw new ArgumentException("A SHA-256 hex digest is required.", nameof(digest));
        Digest = digest;
        UserId = userId;
        ExpiresAt = expiresAt;
    }

    /// <summary>
    ///     Parameterless constructor required by the persistence layer.
    /// </summary>
    private PasswordResetToken()
    {
        Digest = string.Empty;
    }

    /// <summary>
    ///     Gets the hex digest of the secret, used as the key of the token.
    /// </summary>
    public string Digest { get; private set; }

    /// <summary>
    ///     Gets the owner of the account to recover.
    /// </summary>
    public UserId UserId { get; private set; }

    /// <summary>
    ///     Gets the UTC instant after which the token is no longer valid.
    /// </summary>
    public DateTime ExpiresAt { get; private set; }

    /// <summary>
    ///     Gets a value indicating whether the token was already used.
    /// </summary>
    public bool Used { get; private set; }

    /// <summary>
    ///     Tells whether the token is expired at the given instant.
    /// </summary>
    /// <param name="now">The current UTC instant.</param>
    /// <returns><c>true</c> when the token expired, <c>false</c> otherwise.</returns>
    public bool IsExpired(DateTime now) => now >= ExpiresAt;

    /// <summary>
    ///     Marks the token as used when it is still valid.
    /// </summary>
    /// <param name="now">The current UTC instant.</param>
    /// <returns><c>true</c> when the token was consumed, <c>false</c> when it was already used or expired.</returns>
    public bool TryConsume(DateTime now)
    {
        if (Used || IsExpired(now)) return false;
        Used = true;
        return true;
    }
}
