using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using SumaqAgro.Platform.Profiles.Domain.Model;
using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Shared.Interfaces.Rest.ProblemDetails;
using SumaqAgro.Platform.Shared.Resources.Errors;

namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;

/// <summary>
///     Maps the results of the Profiles application services to HTTP action results.
/// </summary>
public static class ProfilesActionResultAssembler
{
    /// <summary>
    ///     Maps a <see cref="ProfilesError" /> to the HTTP status code it should be reported with.
    /// </summary>
    /// <param name="error">The error reported by the application service.</param>
    /// <returns>The HTTP status code.</returns>
    private static int ToStatusCodeFromProfilesError(ProfilesError error)
    {
        return error switch
        {
            ProfilesError.CooperativeProRequired or ProfilesError.MemberQuotaExceeded or ProfilesError.MemberAccountNotFound or ProfilesError.AgronomistNotInTeam or ProfilesError.PlotOwnerNotMember or ProfilesError.AdvisorPlanRequired => StatusCodes.Status422UnprocessableEntity,
            ProfilesError.DuplicateProfile or ProfilesError.MemberAlreadyLinked => StatusCodes.Status409Conflict,
            ProfilesError.FieldPlotNotFound => StatusCodes.Status404NotFound,
            ProfilesError.ProfileNotFound => StatusCodes.Status404NotFound,
            ProfilesError.CooperativeNotFound => StatusCodes.Status404NotFound,
            ProfilesError.AgronomistAssignmentNotFound => StatusCodes.Status404NotFound,
            ProfilesError.CooperativeMemberNotFound => StatusCodes.Status404NotFound,
            ProfilesError.AgronomistInvitationNotFound => StatusCodes.Status404NotFound,
            ProfilesError.DuplicateDni => StatusCodes.Status400BadRequest,
            ProfilesError.DuplicateRuc => StatusCodes.Status409Conflict,
            ProfilesError.MemberAlreadyInCooperative => StatusCodes.Status409Conflict,
            ProfilesError.PlotAlreadyAssigned => StatusCodes.Status409Conflict,
            ProfilesError.AdvisorPlotQuotaExceeded => StatusCodes.Status422UnprocessableEntity,
            ProfilesError.NotCooperativeDirector => StatusCodes.Status403Forbidden,
            ProfilesError.InvalidRequestParameters => StatusCodes.Status400BadRequest,
            ProfilesError.OperationCancelled => StatusCodes.Status409Conflict,
            ProfilesError.DatabaseError => StatusCodes.Status500InternalServerError,
            ProfilesError.InternalServerError => StatusCodes.Status500InternalServerError,
            _ => StatusCodes.Status400BadRequest
        };
    }

    /// <summary>
    ///     Maps the result of a command returning an aggregate to an action result.
    /// </summary>
    /// <typeparam name="TEntity">The type returned on success.</typeparam>
    /// <param name="controller">The controller writing the response.</param>
    /// <param name="result">The result of the command.</param>
    /// <param name="errorLocalizer">The localizer of the central error catalog.</param>
    /// <param name="problemDetailsFactory">The problem details factory.</param>
    /// <param name="successAction">The action that builds the successful response.</param>
    /// <returns>The action result.</returns>
    public static IActionResult ToActionResultFromResult<TEntity>(
        ControllerBase controller,
        Result<TEntity> result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<TEntity, IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction(result.Value!);

        if (result.Error is not ProfilesError code) return problemDetailsFactory.CreateProblemDetails(controller.HttpContext, result.DomainError);
        var statusCode = ToStatusCodeFromProfilesError(code);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }

    /// <summary>
    ///     Maps the outcome of a query returning a single aggregate to an action result.
    /// </summary>
    /// <typeparam name="TEntity">The type returned by the query service.</typeparam>
    /// <param name="controller">The controller writing the response.</param>
    /// <param name="entity">The entity returned by the query service, possibly null.</param>
    /// <param name="notFound">The error to report when the entity is null.</param>
    /// <param name="errorLocalizer">The localizer of the central error catalog.</param>
    /// <param name="problemDetailsFactory">The problem details factory.</param>
    /// <param name="successAction">The action that builds the successful response.</param>
    /// <returns>The action result.</returns>
    public static IActionResult ToActionResultFromEntity<TEntity>(
        ControllerBase controller,
        TEntity? entity,
        ProfilesError notFound,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<TEntity, IActionResult> successAction)
        where TEntity : class
    {
        if (entity is null)
            return problemDetailsFactory.CreateProblemDetails(
                controller,
                ToStatusCodeFromProfilesError(notFound),
                notFound,
                errorLocalizer[$"{nameof(ProfilesError)}.{notFound}"]);

        return successAction(entity);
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
        ProfilesError error,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory) =>
        problemDetailsFactory.CreateProblemDetails(
            controller,
            ToStatusCodeFromProfilesError(error),
            error,
            errorLocalizer[$"{nameof(ProfilesError)}.{error}"]);
}
