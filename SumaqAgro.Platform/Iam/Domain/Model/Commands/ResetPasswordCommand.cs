namespace SumaqAgro.Platform.Iam.Domain.Model.Commands;

/// <summary>
///     Command to set a new password with a recovery token.
/// </summary>
/// <param name="Token">The single use recovery token sent by email.</param>
/// <param name="NewPassword">The new raw password.</param>
public record ResetPasswordCommand(string Token, string NewPassword)
{
    /// <summary>
    ///     Returns the command name, so the token and the password never reach the logs.
    /// </summary>
    public override string ToString() => nameof(ResetPasswordCommand);
}
