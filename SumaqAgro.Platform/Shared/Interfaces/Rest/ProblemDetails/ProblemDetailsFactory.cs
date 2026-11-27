using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using SumaqAgro.Platform.Shared.Domain.Model.Errors;
using SumaqAgro.Platform.Shared.Resources;
using SumaqAgro.Platform.Shared.Resources.Errors;
using MvcProblemDetailsFactory = Microsoft.AspNetCore.Mvc.Infrastructure.ProblemDetailsFactory;

namespace SumaqAgro.Platform.Shared.Interfaces.Rest.ProblemDetails;

/// <summary>
///     Builds RFC 9457 Problem Details responses with localized titles and details.
/// </summary>
/// <remarks>
///     Wraps the ASP.NET Core <see cref="MvcProblemDetailsFactory" />. Registered as a singleton
///     and injected into every controller together with <c>IStringLocalizer&lt;ErrorMessages&gt;</c>.
/// </remarks>
public class ProblemDetailsFactory(
    IStringLocalizer<ErrorMessages> errorLocalizer,
    IStringLocalizer<CommonMessages> commonLocalizer,
    MvcProblemDetailsFactory aspNetCoreProblemDetailsFactory)
{
    /// <summary>
    ///     Creates a problem details result for a specific bounded context error.
    /// </summary>
    /// <param name="controller">The controller writing the response.</param>
    /// <param name="statusCode">The HTTP status code to return.</param>
    /// <param name="errorEnum">The bounded context error enum member, used as the localized title key.</param>
    /// <param name="detailMessage">The already localized detail message.</param>
    /// <returns>An <see cref="IActionResult" /> carrying the problem details.</returns>
    public IActionResult CreateProblemDetails(
        ControllerBase controller,
        int statusCode,
        Enum? errorEnum,
        string detailMessage)
    {
        // The central catalog keys the titles as "<Context>Error.<Member>", matching the enum type and member
        var title = errorEnum != null
            ? errorLocalizer[$"{errorEnum.GetType().Name}.{errorEnum}"]
            : commonLocalizer["GenericError"];

        if (errorEnum is not null)
        {
            var localizedDetail = errorLocalizer[$"{errorEnum.GetType().Name}.{errorEnum}.Detail"];
            if (!localizedDetail.ResourceNotFound) detailMessage = localizedDetail.Value;
        }
        var problemDetails = aspNetCoreProblemDetailsFactory.CreateProblemDetails(
            controller.HttpContext,
            statusCode,
            title,
            detail: detailMessage);

        problemDetails.Title = title;
        problemDetails.Detail = detailMessage;
        problemDetails.Instance = controller.HttpContext.Request.Path;
        if (errorEnum != null) problemDetails.Extensions["code"] = errorEnum.ToString();

        return controller.StatusCode(statusCode, problemDetails);
    }

    /// <summary>
    ///     Creates a problem details result from localization keys, with no specific context error.
    /// </summary>
    /// <param name="controller">The controller writing the response.</param>
    /// <param name="statusCode">The HTTP status code to return.</param>
    /// <param name="titleKey">The key of the localized title in the common message catalog.</param>
    /// <param name="detailKey">The key of the localized detail in the error message catalog.</param>
    /// <param name="detailArgs">Optional format arguments for the detail message.</param>
    /// <returns>An <see cref="IActionResult" /> carrying the problem details.</returns>
    public IActionResult CreateProblemDetails(
        ControllerBase controller,
        int statusCode,
        string titleKey,
        string detailKey,
        params object[] detailArgs)
    {
        var problemDetails = aspNetCoreProblemDetailsFactory.CreateProblemDetails(
            controller.HttpContext,
            statusCode,
            commonLocalizer[titleKey],
            detail: errorLocalizer[detailKey, detailArgs],
            instance: controller.HttpContext.Request.Path);

        return controller.StatusCode(statusCode, problemDetails);
    }

    /// <summary>
    ///     Creates a problem details result straight from a domain <see cref="Error" />.
    /// </summary>
    /// <remarks>
    ///     Transitional overload kept while the remaining bounded contexts are migrated to the
    ///     per-context <c>&lt;Context&gt;ActionResultAssembler</c> pattern of the guide.
    /// </remarks>
    public ObjectResult CreateProblemDetails(HttpContext context, Error error)
    {
        var status = error.Code == "BUSINESS_RULE_VIOLATION"
            ? StatusCodes.Status422UnprocessableEntity
            : error.Type switch
            {
                EErrorType.Validation => StatusCodes.Status400BadRequest,
                EErrorType.NotFound => StatusCodes.Status404NotFound,
                EErrorType.Conflict => StatusCodes.Status409Conflict,
                EErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                EErrorType.Forbidden => StatusCodes.Status403Forbidden,
                EErrorType.Unexpected => StatusCodes.Status500InternalServerError,
                _ => StatusCodes.Status400BadRequest
            };

        var localized = errorLocalizer[error.Code];
        var detail = localized.ResourceNotFound ? errorLocalizer[error.Message].Value : localized.Value;
        var problem = aspNetCoreProblemDetailsFactory.CreateProblemDetails(context, status,
            detail: status == StatusCodes.Status500InternalServerError ? null : detail,
            instance: context.Request.Path);
        problem.Extensions["code"] = error.Code;

        return new ObjectResult(problem)
        {
            StatusCode = status,
            ContentTypes = { "application/problem+json" }
        };
    }
}
