using SumaqAgro.Platform.Iam.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Iam.Application.QueryServices;
using SumaqAgro.Platform.Iam.Domain.Model.Queries;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;

namespace SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Components;

/// <summary>
///     Custom middleware used to authorize requests.
/// </summary>
/// <remarks>
///     Validates that a bearer token is included in the request header and that the token is valid.
///     When the token is valid it sets the user in <c>HttpContext.Items["User"]</c>.
/// </remarks>
/// <param name="next">The next element of the request pipeline.</param>
/// <param name="logger">The logger.</param>
public class RequestAuthorizationMiddleware(
    RequestDelegate next,
    ILogger<RequestAuthorizationMiddleware> logger)
{
    /// <summary>
    ///     Invoked by the ASP.NET Core runtime to authorize the request.
    /// </summary>
    /// <param name="context">The HTTP context of the current request.</param>
    /// <param name="userQueryService">The user query service.</param>
    /// <param name="tokenService">The token service.</param>
    public async Task InvokeAsync(
        HttpContext context,
        IUserQueryService userQueryService,
        ITokenService tokenService)
    {
        // Skip authorization when the endpoint is decorated with the [AllowAnonymous] attribute
        var allowAnonymous = context.GetEndpoint()?.Metadata
            .Any(metadata => metadata.GetType() == typeof(AllowAnonymousAttribute)) ?? false;
        if (allowAnonymous)
        {
            logger.LogDebug("Anonymous endpoint, skipping authorization.");
            await next(context);
            return;
        }

        // Get the token from the request header
        var token = context.Request.Headers.Authorization.FirstOrDefault()?.Split(" ").Last();

        if (!string.IsNullOrEmpty(token))
        {
            var userId = await tokenService.ValidateToken(token);

            if (userId != null)
            {
                var getUserByIdQuery = new GetUserByIdQuery(userId.Value);
                var user = await userQueryService.Handle(getUserByIdQuery, context.RequestAborted);
                if (user != null)
                {
                    logger.LogDebug("Successful authorization, updating the request context.");
                    context.Items["User"] = user;
                }
            }
        }

        await next(context);
    }
}
