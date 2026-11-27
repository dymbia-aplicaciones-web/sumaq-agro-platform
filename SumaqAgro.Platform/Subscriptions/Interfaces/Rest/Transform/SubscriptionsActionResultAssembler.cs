using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Shared.Interfaces.Rest.ProblemDetails;
using SumaqAgro.Platform.Shared.Resources.Errors;
using SumaqAgro.Platform.Subscriptions.Domain.Model;

namespace SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Transform;

/// <summary>
///     Maps the results of the Subscriptions application services to HTTP action results.
/// </summary>
public static class SubscriptionsActionResultAssembler
{
    /// <summary>
    ///     Maps a <see cref="SubscriptionsError" /> to the HTTP status code it should be reported with.
    /// </summary>
    /// <param name="error">The error reported by the application service.</param>
    /// <returns>The HTTP status code.</returns>
    private static int ToStatusCodeFromSubscriptionsError(SubscriptionsError error)
    {
        return error switch
        {
            SubscriptionsError.SubscriptionNotFound => StatusCodes.Status404NotFound,
            SubscriptionsError.PlanNotFound => StatusCodes.Status404NotFound,
            SubscriptionsError.PaymentNotFound => StatusCodes.Status404NotFound,
            SubscriptionsError.SubscriptionAlreadyCancelled => StatusCodes.Status409Conflict,
            SubscriptionsError.PlanNotAvailable => StatusCodes.Status403Forbidden,
            SubscriptionsError.PaymentGatewayError => StatusCodes.Status500InternalServerError,
            SubscriptionsError.PlanMismatch or SubscriptionsError.ChargedAmountMismatch => StatusCodes.Status409Conflict,
            SubscriptionsError.InvalidPayment => StatusCodes.Status400BadRequest,
            SubscriptionsError.CheckoutFailed => StatusCodes.Status409Conflict,
            SubscriptionsError.OperationCancelled => StatusCodes.Status409Conflict,
            SubscriptionsError.DatabaseError => StatusCodes.Status500InternalServerError,
            SubscriptionsError.InternalServerError => StatusCodes.Status500InternalServerError,
            _ => StatusCodes.Status400BadRequest
        };
    }

    /// <summary>
    ///     Maps the result of a command to an action result.
    /// </summary>
    /// <typeparam name="TValue">The type returned on success.</typeparam>
    /// <param name="controller">The controller writing the response.</param>
    /// <param name="result">The result of the command.</param>
    /// <param name="errorLocalizer">The localizer of the central error catalog.</param>
    /// <param name="problemDetailsFactory">The problem details factory.</param>
    /// <param name="successAction">The action that builds the successful response.</param>
    /// <returns>The action result.</returns>
    public static IActionResult ToActionResultFromResult<TValue>(
        ControllerBase controller,
        Result<TValue> result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<TValue, IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction(result.Value!);

        if (result.Error is not SubscriptionsError code)
            return problemDetailsFactory.CreateProblemDetails(controller.HttpContext, result.DomainError);
        var statusCode = ToStatusCodeFromSubscriptionsError(code);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }

    /// <summary>
    ///     Builds a problem details result for an error raised by the controller itself.
    /// </summary>
    /// <param name="controller">The controller writing the response.</param>
    /// <param name="error">The error to report.</param>
    /// <param name="errorLocalizer">The localizer of the central error catalog.</param>
    /// <param name="problemDetailsFactory">The problem details factory.</param>
    /// <returns>The action result.</returns>
    public static IActionResult ToActionResultFromError(
        ControllerBase controller,
        SubscriptionsError error,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory) =>
        problemDetailsFactory.CreateProblemDetails(
            controller,
            ToStatusCodeFromSubscriptionsError(error),
            error,
            errorLocalizer[$"{nameof(SubscriptionsError)}.{error}"]);
}
