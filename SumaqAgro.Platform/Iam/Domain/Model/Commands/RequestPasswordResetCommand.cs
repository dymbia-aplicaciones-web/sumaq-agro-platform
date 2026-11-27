namespace SumaqAgro.Platform.Iam.Domain.Model.Commands;

/// <summary>
///     Command to start the password recovery of an account.
/// </summary>
/// <param name="Email">The email of the account to recover.</param>
public record RequestPasswordResetCommand(string Email)
{
    /// <summary>
    ///     Returns the command name, so the email never reaches the logs.
    /// </summary>
    public override string ToString() => nameof(RequestPasswordResetCommand);
}
