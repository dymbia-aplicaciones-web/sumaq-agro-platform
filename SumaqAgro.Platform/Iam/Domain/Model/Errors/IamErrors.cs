using SumaqAgro.Platform.Shared.Domain.Model.Errors;

namespace SumaqAgro.Platform.Iam.Domain.Model.Errors;

/// <summary>
///     Catalog of domain errors of the IAM bounded context.
/// </summary>
public static class IamErrors
{
    public static readonly Error InvalidPassword = Error.Validation("Iam.InvalidPassword",
        "Use at least 8 characters and at most 72 UTF-8 bytes.");
    public static readonly Error InvalidRegistrationData = Error.Validation("Iam.InvalidRegistrationData",
        "The registration data is invalid.");
    public static readonly Error InvalidCredentials =
        Error.Unauthorized("Iam.InvalidCredentials", "Invalid email or password.");

    public static readonly Error EmailAlreadyRegistered =
        Error.Conflict("Iam.EmailAlreadyRegistered", "The specified email is already registered.");

    public static readonly Error UserNotFound =
        Error.NotFound("Iam.UserNotFound", "The specified user was not found.");

    public static readonly Error RoleNotFound =
        Error.NotFound("Iam.RoleNotFound", "The specified role was not found.");

    public static readonly Error InvalidPasswordResetToken =
        Error.Validation("Iam.InvalidPasswordResetToken", "The password reset link is invalid or has expired.");

    public static readonly Error PasswordResetTokenExpired =
        Error.Validation("Iam.PasswordResetTokenExpired", "The password reset token has expired.");

    public static readonly Error UserCreationFailed =
        Error.Failure("Iam.UserCreationFailed", "An error occurred while creating the user.");

    public static Error EmailAlreadyRegisteredWithEmail(string email) =>
        Error.Conflict("Iam.EmailAlreadyRegistered", $"The email '{email}' is already registered.");
}
