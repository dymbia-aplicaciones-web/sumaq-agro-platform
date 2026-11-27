using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Iam.Domain.Model.Commands;

/// <summary>
///     Command to register a new account and its initial profile.
/// </summary>
/// <param name="Email">The email used to sign in.</param>
/// <param name="Password">The raw password.</param>
/// <param name="Role">The single role requested during registration.</param>
/// <param name="FirstName">The given names of the account owner.</param>
/// <param name="LastName">The family names of the account owner.</param>
public record SignUpCommand(string Email, string Password, ERoles Role, string FirstName, string LastName)
{
    /// <summary>
    ///     Returns the command name, so the credentials never reach the logs.
    /// </summary>
    public override string ToString() => nameof(SignUpCommand);
}
