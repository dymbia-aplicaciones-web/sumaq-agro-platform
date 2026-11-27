using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SumaqAgro.Platform.Iam.Domain.Model.Aggregates;
using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;

/// <summary>
///     Decorates controllers and actions that require authorization.
/// </summary>
/// <remarks>
///     Checks that <c>RequestAuthorizationMiddleware</c> placed a user in
///     <c>HttpContext.Items["User"]</c>. Returns 401 when no user is signed in, and 403 when the
///     signed-in user holds none of the roles required by the attribute.
/// </remarks>
/// <param name="roles">
///     The roles allowed to reach the endpoint. When empty, any signed-in user is allowed.
/// </param>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AuthorizeAttribute(params ERoles[] roles) : Attribute, IAuthorizationFilter
{
    /// <summary>
    ///     Runs the authorization check for the current request.
    /// </summary>
    /// <param name="context">The authorization filter context.</param>
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var allowAnonymous = context.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any();
        if (allowAnonymous) return;

        // Verify a user is signed in by checking the item set by RequestAuthorizationMiddleware
        var user = (User?)context.HttpContext.Items["User"];
        if (user == null)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        if (roles.Length > 0 && !roles.Any(user.HasRole))
            context.Result = new StatusCodeResult(StatusCodes.Status403Forbidden);
    }
}
