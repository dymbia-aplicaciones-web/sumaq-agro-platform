using System.Net.Http.Headers;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using SumaqAgro.Platform.Iam.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Iam.Application.QueryServices;
using SumaqAgro.Platform.Iam.Domain.Model.Queries;
using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Components;

public class RequestAuthorizationMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, IUserQueryService userQueryService, ITokenService tokenService)
    {
        if (context.GetEndpoint()?.Metadata.GetMetadata<IAllowAnonymous>() is not null)
        {
            await next(context);
            return;
        }

        if (AuthenticationHeaderValue.TryParse(context.Request.Headers.Authorization.FirstOrDefault(), out var header) &&
            string.Equals(header.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase) &&
            !string.IsNullOrWhiteSpace(header.Parameter))
        {
            var email = await tokenService.ValidateToken(header.Parameter);
            if (email is not null)
            {
                var user = await userQueryService.Handle(new GetUserByEmailQuery(new EmailAddress(email)), context.RequestAborted);
                if (user is not null)
                {
                    context.Items["User"] = user;
                    var claims = new List<Claim>
                    {
                        new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                        new(ClaimTypes.Name, user.Email),
                        new(ClaimTypes.Email, user.Email)
                    };
                    claims.AddRange(user.RoleNames.Select(role => new Claim(ClaimTypes.Role, role)));
                    context.User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Bearer"));
                }
            }
        }
        await next(context);
    }
}
