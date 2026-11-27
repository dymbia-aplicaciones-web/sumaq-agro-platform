using Microsoft.AspNetCore.Mvc;
using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Extensions;

namespace SharedIam.Verification;

[ApiController]
[Route("verification/authorization")]
public class AuthorizationProbeController : ControllerBase
{
    [HttpGet("account")]
    public IActionResult Account() => Ok(new { id = HttpContext.GetAuthenticatedUser()!.Id.Value });

    [HttpGet("director")]
    [Authorize(ERoles.CooperativeDirector)]
    public IActionResult Director() => Ok();

    [HttpGet("public")]
    [Microsoft.AspNetCore.Authorization.AllowAnonymous]
    public IActionResult Public() => Ok();
}
