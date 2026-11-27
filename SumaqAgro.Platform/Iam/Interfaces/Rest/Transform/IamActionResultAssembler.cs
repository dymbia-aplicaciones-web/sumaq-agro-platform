using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using SumaqAgro.Platform.Iam.Domain.Model;
using SumaqAgro.Platform.Iam.Domain.Model.Aggregates;
using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Shared.Interfaces.Rest.ProblemDetails;
using SumaqAgro.Platform.Shared.Resources.Errors;

namespace SumaqAgro.Platform.Iam.Interfaces.Rest.Transform;

/// <summary>
///     Maps the results of the IAM application services to HTTP action results.
/// </summary>
public static class IamActionResultAssembler
{
    /// <summary>
    ///     Maps an <see cref="IamError" /> to the HTTP status code it should be reported with.
    /// </summary>
    /// <param name="error">The error reported by the application service.</param>
    /// <returns>The HTTP status code.</returns>
    private static int ToStatusCodeFromIamError(IamError error)
    {
        return error switch
        {
            IamError.UserNotFound => StatusCodes.Status404NotFound,
            IamError.RoleNotFound => StatusCodes.Status404NotFound,
            IamError.EmailAlreadyRegistered => StatusCodes.Status409Conflict,
            IamError.InvalidPassword => StatusCodes.Status400BadRequest,
            IamError.InvalidRegistrationData => StatusCodes.Status400BadRequest,
            IamError.InvalidCredentials => StatusCodes.Status401Unauthorized,
            IamError.InvalidPasswordResetToken => StatusCodes.Status400BadRequest,
            IamError.PasswordResetTokenExpired => StatusCodes.Status400BadRequest,
            IamError.OperationCancelled => StatusCodes.Status409Conflict,
            IamError.DatabaseError => StatusCodes.Status500InternalServerError,
            IamError.InternalServerError => StatusCodes.Status500InternalServerError,
            IamError.ExternalServiceError => StatusCodes.Status502BadGateway,
            _ => StatusCodes.Status400BadRequest
        };
    }

    /// <summary>
    ///     Maps the result of a sign-up command to an action result.
    /// </summary>
    /// <param name="controller">The controller writing the response.</param>
    /// <param name="result">The result of the command.</param>
    /// <param name="errorLocalizer">The localizer of the central error catalog.</param>
    /// <param name="problemDetailsFactory">The problem details factory.</param>
    /// <param name="successAction">The action that builds the successful response.</param>
    /// <returns>The action result.</returns>
    public static IActionResult ToActionResultFromSignUpResult(
        ControllerBase controller,
        Result<User> result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<User, IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction(result.Value!);

        var statusCode = ToStatusCodeFromIamError((IamError)result.Error!);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }

    /// <summary>
    ///     Maps the result of a sign-in command to an action result.
    /// </summary>
    /// <param name="controller">The controller writing the response.</param>
    /// <param name="result">The result of the command.</param>
    /// <param name="errorLocalizer">The localizer of the central error catalog.</param>
    /// <param name="problemDetailsFactory">The problem details factory.</param>
    /// <param name="successAction">The action that builds the successful response.</param>
    /// <returns>The action result.</returns>
    public static IActionResult ToActionResultFromSignInResult(
        ControllerBase controller,
        Result<(User user, string token)> result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<(User user, string token), IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction(result.Value);

        var statusCode = ToStatusCodeFromIamError((IamError)result.Error!);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }

    /// <summary>
    ///     Maps the result of a password recovery command to an action result.
    /// </summary>
    /// <param name="controller">The controller writing the response.</param>
    /// <param name="result">The result of the command.</param>
    /// <param name="errorLocalizer">The localizer of the central error catalog.</param>
    /// <param name="problemDetailsFactory">The problem details factory.</param>
    /// <param name="successAction">The action that builds the successful response.</param>
    /// <returns>The action result.</returns>
    public static IActionResult ToActionResultFromPasswordRecoveryResult(
        ControllerBase controller,
        Result result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction();

        var statusCode = ToStatusCodeFromIamError((IamError)result.Error!);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }

    /// <summary>
    ///     Maps the outcome of a get user by id query to an action result.
    /// </summary>
    /// <param name="controller">The controller writing the response.</param>
    /// <param name="user">The user returned by the query service, possibly null.</param>
    /// <param name="errorLocalizer">The localizer of the central error catalog.</param>
    /// <param name="problemDetailsFactory">The problem details factory.</param>
    /// <param name="successAction">The action that builds the successful response.</param>
    /// <returns>The action result.</returns>
    public static IActionResult ToActionResultFromGetUserByIdResult(
        ControllerBase controller,
        User? user,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<User, IActionResult> successAction)
    {
        if (user is null)
            return problemDetailsFactory.CreateProblemDetails(
                controller,
                ToStatusCodeFromIamError(IamError.UserNotFound),
                IamError.UserNotFound,
                errorLocalizer[$"{nameof(IamError)}.{IamError.UserNotFound}"]);

        return successAction(user);
    }
}
