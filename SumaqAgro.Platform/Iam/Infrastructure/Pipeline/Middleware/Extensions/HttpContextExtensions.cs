using SumaqAgro.Platform.Iam.Domain.Model.Aggregates;

namespace SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Extensions;

/// <summary>
///     Extension methods to read the authenticated user placed in the request context by
///     <c>RequestAuthorizationMiddleware</c>.
/// </summary>
/// <remarks>
///     ASP.NET Core equivalent of the Spring <c>@AuthenticationPrincipal</c> argument: the controllers
///     never parse the bearer token themselves, they read the user the middleware already resolved.
/// </remarks>
public static class HttpContextExtensions
{
    /// <summary>
    ///     The key under which <c>RequestAuthorizationMiddleware</c> stores the authenticated user.
    /// </summary>
    public const string AuthenticatedUserKey = "User";

    /// <summary>
    ///     Gets the authenticated user of the current request.
    /// </summary>
    /// <param name="context">The HTTP context of the current request.</param>
    /// <returns>The authenticated <see cref="User" />, or null when the request is anonymous.</returns>
    public static User? GetAuthenticatedUser(this HttpContext context) =>
        context.Items[AuthenticatedUserKey] as User;
}
