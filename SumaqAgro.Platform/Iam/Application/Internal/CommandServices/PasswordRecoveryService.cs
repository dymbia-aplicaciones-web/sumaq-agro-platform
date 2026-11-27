using System.Text;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Iam.Application.CommandServices;
using SumaqAgro.Platform.Iam.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Iam.Domain.Model;
using SumaqAgro.Platform.Iam.Domain.Model.Commands;
using SumaqAgro.Platform.Iam.Domain.Model.Entities;
using SumaqAgro.Platform.Iam.Domain.Model.Errors;
using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Iam.Domain.Repositories;
using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Shared.Domain.Repositories;

namespace SumaqAgro.Platform.Iam.Application.Internal.CommandServices;

public class PasswordRecoveryService(
    IUserRepository userRepository,
    IPasswordResetTokenRepository passwordResetTokenRepository,
    IPasswordResetEmail passwordResetEmail,
    IPasswordResetTokenCodec tokenCodec,
    IHashingService hashingService,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IPasswordRecoveryService
{
    public async Task<Result> Handle(RequestPasswordResetCommand command, CancellationToken cancellationToken)
    {
        // Spring does not issue or store a token when recovery email is disabled.
        if (!passwordResetEmail.IsEnabled) return Result.Success();
        var user = await userRepository.FindByEmailAsync(new EmailAddress(command.Email), cancellationToken);
        if (user is null) return Result.Success();

        var secret = tokenCodec.Generate();
        var expiresAt = timeProvider.GetUtcNow().UtcDateTime.AddMinutes(30);
        passwordResetTokenRepository.Add(new PasswordResetToken(tokenCodec.Hash(secret), user.Id, expiresAt));
        await unitOfWork.CompleteAsync(cancellationToken);
        await passwordResetEmail.SendAsync(user.Email, secret, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> Handle(ResetPasswordCommand command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(command.NewPassword) || command.NewPassword.Length < 8 ||
            Encoding.UTF8.GetByteCount(command.NewPassword) > 72)
            return Result.Failure(IamErrors.InvalidPassword, IamError.InvalidPassword);
        if (command.Token is null || command.Token.Length != 43 || !Regex.IsMatch(command.Token, "^[A-Za-z0-9_-]{43}$"))
            return InvalidToken();

        var token = await passwordResetTokenRepository.FindByDigestAsync(tokenCodec.Hash(command.Token), cancellationToken);
        var now = timeProvider.GetUtcNow().UtcDateTime;
        if (token is null || token.Used || token.IsExpired(now)) return InvalidToken();
        var user = await userRepository.FindByIdAsync(token.UserId.Value, cancellationToken);
        if (user is null) return InvalidToken();

        var passwordHash = hashingService.HashPassword(command.NewPassword);
        if (!token.TryConsume(timeProvider.GetUtcNow().UtcDateTime)) return InvalidToken();
        user.UpdatePasswordHash(passwordHash);
        try
        {
            // EF commits the password and the token concurrency check in the same SaveChanges transaction.
            await unitOfWork.CompleteAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return InvalidToken();
        }
        return Result.Success();
    }

    private static Result InvalidToken() =>
        Result.Failure(IamErrors.InvalidPasswordResetToken, IamError.InvalidPasswordResetToken);
}
