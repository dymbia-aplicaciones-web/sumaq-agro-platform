namespace SumaqAgro.Platform.Iam.Infrastructure.Tokens.Jwt.Configuration;

/// <summary>
///     Stores the token settings.
/// </summary>
/// <remarks>
///     Bound from the <c>TokenSettings</c> section of the application configuration.
/// </remarks>
public class TokenSettings
{
    /// <summary>
    ///     Gets or sets the Base64-encoded signing key, matching Spring's authorization.jwt.secret.
    /// </summary>
    public required string Secret { get; set; }

    /// <summary>
    ///     Gets or sets the lifetime of an issued token, in minutes.
    /// </summary>
    public int ExpirationMinutes { get; set; } = 30;
}
