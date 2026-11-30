using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Components;

namespace SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Extensions;

/// <summary>
///     Extension methods to register <see cref="RequestAuthorizationMiddleware" /> in the ASP.NET Core pipeline.
/// </summary>
public static class RequestAuthorizationMiddlewareExtensions
{
    /// <summary>
    ///     Registers <see cref="RequestAuthorizationMiddleware" /> in the ASP.NET Core pipeline.
    /// </summary>
    /// <param name="builder">The application builder.</param>
    /// <returns>The application builder.</returns>
    public static IApplicationBuilder UseRequestAuthorization(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<RequestAuthorizationMiddleware>();
    }
}
