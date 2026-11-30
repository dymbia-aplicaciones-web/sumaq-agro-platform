using SumaqAgro.Platform.Iam.Domain.Model.Aggregates;

namespace SumaqAgro.Platform.Iam.Application.Internal.OutboundServices;

/// <summary>
///     The token service interface.
/// </summary>
/// <remarks>
///     This interface is used to generate and validate JWT tokens.
/// </remarks>
public interface ITokenService
{
    /// <summary>
    ///     Generates a JWT token.
    /// </summary>
    /// <param name="user">The user to generate the token for.</param>
    /// <returns>The generated token.</returns>
    string GenerateToken(User user);

    /// <summary>
    ///     Validates a JWT token.
    /// </summary>
    /// <param name="token">The token to validate.</param>
    /// <returns>The email subject if the token is valid, null otherwise.</returns>
    Task<string?> ValidateToken(string token);
}
