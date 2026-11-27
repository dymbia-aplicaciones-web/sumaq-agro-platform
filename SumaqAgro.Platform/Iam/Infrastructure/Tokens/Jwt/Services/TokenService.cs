using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SumaqAgro.Platform.Iam.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Iam.Domain.Model.Aggregates;
using SumaqAgro.Platform.Iam.Infrastructure.Tokens.Jwt.Configuration;

namespace SumaqAgro.Platform.Iam.Infrastructure.Tokens.Jwt.Services;

/// <summary>
///     The token service.
/// </summary>
/// <remarks>
///     This class is used to generate and validate tokens.
/// </remarks>
/// <param name="tokenSettings">The token settings.</param>
/// <param name="logger">The logger.</param>
public class TokenService(IOptions<TokenSettings> tokenSettings, ILogger<TokenService> logger) : ITokenService
{
    private readonly TokenSettings _tokenSettings = tokenSettings.Value;

    /// <inheritdoc />
    public string GenerateToken(User user)
    {
        var key = Encoding.UTF8.GetBytes(_tokenSettings.Secret);
        var claims = new List<Claim>
        {
            new(ClaimTypes.Sid, user.Id.ToString()),
            new(ClaimTypes.Name, user.Email)
        };
        claims.AddRange(user.RoleNames.Select(roleName => new Claim(ClaimTypes.Role, roleName)));

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(_tokenSettings.ExpirationMinutes),
            SigningCredentials =
                new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        return new JsonWebTokenHandler().CreateToken(tokenDescriptor);
    }

    /// <inheritdoc />
    public async Task<long?> ValidateToken(string token)
    {
        if (string.IsNullOrEmpty(token)) return null;

        var tokenHandler = new JsonWebTokenHandler();
        var key = Encoding.UTF8.GetBytes(_tokenSettings.Secret);
        try
        {
            var tokenValidationResult = await tokenHandler.ValidateTokenAsync(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false,
                // Expiration without delay
                ClockSkew = TimeSpan.Zero
            });

            if (!tokenValidationResult.IsValid) return null;

            var jsonWebToken = (JsonWebToken)tokenValidationResult.SecurityToken;
            var subject = jsonWebToken.Claims.FirstOrDefault(claim => claim.Type == ClaimTypes.Sid)?.Value;
            return long.TryParse(subject, out var userId) ? userId : null;
        }
        catch (Exception exception)
        {
            logger.LogDebug(exception, "The bearer token could not be validated.");
            return null;
        }
    }
}
