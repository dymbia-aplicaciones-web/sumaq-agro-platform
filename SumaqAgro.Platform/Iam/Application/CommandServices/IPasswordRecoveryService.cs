using SumaqAgro.Platform.Iam.Domain.Model.Commands;
using SumaqAgro.Platform.Shared.Application.Model;

namespace SumaqAgro.Platform.Iam.Application.CommandServices;

/// <summary>
///     Represents the password recovery command service in the SumaqAgro platform.
/// </summary>
public interface IPasswordRecoveryService
{
    /// <summary>
    ///     Handles the request password reset command.
    /// </summary>
    /// <remarks>
    ///     Always succeeds, so the endpoint never reveals whether the email is registered.
    /// </remarks>
    /// <param name="command">The <see cref="RequestPasswordResetCommand" /> command to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A successful result.</returns>
    Task<Result> Handle(RequestPasswordResetCommand command, CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the reset password command.
    /// </summary>
    /// <param name="command">The <see cref="ResetPasswordCommand" /> command to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A successful result when the password was replaced.</returns>
    Task<Result> Handle(ResetPasswordCommand command, CancellationToken cancellationToken);
}
