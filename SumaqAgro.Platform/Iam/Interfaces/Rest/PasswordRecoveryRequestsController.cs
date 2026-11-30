using Microsoft.AspNetCore.Mvc;
using SumaqAgro.Platform.Iam.Application.CommandServices;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using SumaqAgro.Platform.Iam.Interfaces.Rest.Resources;
using SumaqAgro.Platform.Iam.Interfaces.Rest.Transform;

namespace SumaqAgro.Platform.Iam.Interfaces.Rest;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
[Tags("Password Recovery")]
public class PasswordRecoveryRequestsController(
    IPasswordRecoveryService passwordRecoveryService,
    ILogger<PasswordRecoveryRequestsController> logger) : ControllerBase
{
    [HttpPost]
    [AllowAnonymous]
    [EndpointSummary("Request a password reset")]
    [EndpointDescription("Always accepts a valid request without revealing whether the account exists")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RequestReset(RequestPasswordResetResource resource, CancellationToken cancellationToken)
    {
        try
        {
            await passwordRecoveryService.Handle(
                RequestPasswordResetCommandFromResourceAssembler.ToCommandFromResource(resource), cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception)
        {
            // Match Spring: neither provider nor database failures disclose whether the account exists.
            logger.LogWarning("Password recovery request could not be processed.");
        }
        return Accepted();
    }
}
