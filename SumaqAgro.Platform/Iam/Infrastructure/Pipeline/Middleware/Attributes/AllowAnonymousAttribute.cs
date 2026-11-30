using Microsoft.AspNetCore.Authorization;

namespace SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;

/// <summary>
///     Decorates controllers and actions that do not require authorization.
/// </summary>
/// <remarks>
///     <c>RequestAuthorizationMiddleware</c> skips the bearer token inspection and
///     <see cref="AuthorizeAttribute" /> skips the authorization check when this attribute is present.
/// </remarks>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AllowAnonymousAttribute : Attribute, IAllowAnonymous
{
}
