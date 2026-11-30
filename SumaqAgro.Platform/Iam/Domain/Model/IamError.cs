namespace SumaqAgro.Platform.Iam.Domain.Model;

/// <summary>
///     Enumerates the errors the IAM bounded context can report to the REST layer.
/// </summary>
/// <remarks>
///     <c>IamActionResultAssembler</c> maps each member to an HTTP status code and uses its name
///     as the localization key of the problem details title.
/// </remarks>
public enum IamError
{
    None,
    UserNotFound,
    EmailAlreadyRegistered,
    InvalidCredentials,
    InvalidPassword,
    InvalidRegistrationData,
    RoleNotFound,
    InvalidPasswordResetToken,
    PasswordResetTokenExpired,
    OperationCancelled,
    DatabaseError,
    InternalServerError,
    ExternalServiceError
}
