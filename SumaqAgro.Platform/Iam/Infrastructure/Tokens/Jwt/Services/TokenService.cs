using System.Security.Claims;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SumaqAgro.Platform.Iam.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Iam.Domain.Model.Aggregates;
using SumaqAgro.Platform.Iam.Infrastructure.Tokens.Jwt.Configuration;

namespace SumaqAgro.Platform.Iam.Infrastructure.Tokens.Jwt.Services;

public class TokenService(IOptions<TokenSettings> tokenSettings, ILogger<TokenService> logger) : ITokenService
{
    private readonly TokenSettings _settings = tokenSettings.Value;

    public string GenerateToken(User user)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(user.Email);
        if (_settings.ExpirationMinutes <= 0) throw new InvalidOperationException("JWT expiration must be positive.");
        var key = SigningKey();
        var algorithm = key.KeySize >= 512 ? SecurityAlgorithms.HmacSha512 :
            key.KeySize >= 384 ? SecurityAlgorithms.HmacSha384 : SecurityAlgorithms.HmacSha256;
        var now = DateTime.UtcNow;
        return new JsonWebTokenHandler { SetDefaultTimesOnTokenCreation = false }.CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([new Claim(JwtRegisteredClaimNames.Sub, user.Email)]),
            IssuedAt = now,
            Expires = now.AddMinutes(_settings.ExpirationMinutes),
            SigningCredentials = new SigningCredentials(key, algorithm)
        });
    }

    public async Task<string?> ValidateToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token)) return null;
        var key = SigningKey();
        var result = await new JsonWebTokenHandler().ValidateTokenAsync(token, new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            RequireExpirationTime = true,
            ClockSkew = TimeSpan.Zero,
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256, SecurityAlgorithms.HmacSha384, SecurityAlgorithms.HmacSha512]
        });
        if (!result.IsValid)
        {
            logger.LogDebug("The bearer token could not be validated.");
            return null;
        }
        var email = ((JsonWebToken)result.SecurityToken).Subject;
        return string.IsNullOrWhiteSpace(email) ? null : email;
    }

    private SymmetricSecurityKey SigningKey()
    {
        byte[] bytes;
        try { bytes = Convert.FromBase64String(_settings.Secret); }
        catch (FormatException exception)
        {
            throw new InvalidOperationException("TokenSettings:Secret must be a Base64 signing key.", exception);
        }
        if (bytes.Length < 32) throw new InvalidOperationException("The JWT signing key must contain at least 32 bytes.");
        return new SymmetricSecurityKey(bytes);
    }
}
