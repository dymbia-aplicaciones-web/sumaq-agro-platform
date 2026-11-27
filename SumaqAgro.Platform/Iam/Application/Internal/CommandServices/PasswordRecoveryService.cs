using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Iam.Application.CommandServices;
using SumaqAgro.Platform.Iam.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Iam.Domain.Model;
using SumaqAgro.Platform.Iam.Domain.Model.Aggregates;
using SumaqAgro.Platform.Iam.Domain.Model.Commands;
using SumaqAgro.Platform.Iam.Domain.Model.Errors;
using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Iam.Domain.Repositories;
using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Shared.Domain.Repositories;

namespace SumaqAgro.Platform.Iam.Application.Internal.CommandServices;

/// <summary>
///     Password recovery command service.
/// </summary>
/// <param name="userRepository">The user repository.</param>
/// <param name="passwordResetTokenRepository">The password reset token repository.</param>
/// <param name="passwordResetEmail">The password reset email sender.</param>
/// <param name="hashingService">The hashing service.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="timeProvider">The time provider.</param>
/// <param name="logger">The logger.</param>
public class PasswordRecoveryService(
    IUserRepository userRepository,
    IPasswordResetTokenRepository passwordResetTokenRepository,
    IPasswordResetEmail passwordResetEmail,
    IHashingService hashingService,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider,
    ILogger<PasswordRecoveryService> logger)
    : IPasswordRecoveryService
{
    private const int TokenLifetimeInMinutes = 15;

    /// <inheritdoc />
    public async Task<Result> Handle(RequestPasswordResetCommand command, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByEmailAsync(new EmailAddress(command.Email), cancellationToken);

        // The answer never reveals whether the email is registered
        if (user is null) return Result.Success();

        var secret = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        var expiresAt = timeProvider.GetUtcNow().UtcDateTime.AddMinutes(TokenLifetimeInMinutes);
        passwordResetTokenRepository.Add(new PasswordResetToken(Digest(secret), user.Id, expiresAt));
        await unitOfWork.CompleteAsync(cancellationToken);

        try
        {
            await passwordResetEmail.SendAsync(user.Email, secret, cancellationToken);
        }
        catch (HttpRequestException)
        {
            logger.LogWarning("The password recovery email provider could not deliver a message.");
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning("The password recovery email provider timed out.");
        }

        return Result.Success();
    }

    /// <inheritdoc />
    public async Task<Result> Handle(ResetPasswordCommand command, CancellationToken cancellationToken)
    {
        if (Encoding.UTF8.GetByteCount(command.NewPassword) > 72)
            return Result.Failure(IamErrors.InvalidPasswordResetToken, IamError.InvalidPasswordResetToken);

        var token = await passwordResetTokenRepository.FindByDigestAsync(Digest(command.Token), cancellationToken);
        if (token is null)
            return Result.Failure(IamErrors.InvalidPasswordResetToken, IamError.InvalidPasswordResetToken);

        var now = timeProvider.GetUtcNow().UtcDateTime;
        if (token.IsExpired(now))
            return Result.Failure(IamErrors.PasswordResetTokenExpired, IamError.PasswordResetTokenExpired);

        if (!token.TryConsume(now))
            return Result.Failure(IamErrors.InvalidPasswordResetToken, IamError.InvalidPasswordResetToken);

        var user = await userRepository.FindByIdAsync(token.UserId.Value, cancellationToken);
        if (user is null)
            return Result.Failure(IamErrors.UserNotFound, IamError.UserNotFound);

        user.UpdatePasswordHash(hashingService.Hash(command.NewPassword));

        try
        {
            await unitOfWork.CompleteAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            // The token was consumed concurrently
            return Result.Failure(IamErrors.InvalidPasswordResetToken, IamError.InvalidPasswordResetToken);
        }

        return Result.Success();
    }

    private static string Digest(string token) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
