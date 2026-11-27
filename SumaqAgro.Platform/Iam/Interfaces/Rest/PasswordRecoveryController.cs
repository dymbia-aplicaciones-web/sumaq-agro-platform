using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using SumaqAgro.Platform.Iam.Application.CommandServices;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using SumaqAgro.Platform.Iam.Interfaces.Rest.Resources;
using SumaqAgro.Platform.Iam.Interfaces.Rest.Transform;
using SumaqAgro.Platform.Shared.Interfaces.Rest.ProblemDetails;
using SumaqAgro.Platform.Shared.Resources.Errors;

namespace SumaqAgro.Platform.Iam.Interfaces.Rest;

[Authorize]
[ApiController]
[Route("api/v1/authentication/password-recovery")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Authentication")]
public class PasswordRecoveryController(
    IPasswordRecoveryService passwordRecoveryService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    /// <summary>
    ///     Starts the password recovery of an account.
    /// </summary>
    /// <remarks>
    ///     Always answers 202, so the endpoint never reveals whether the email is registered.
    /// </remarks>
    /// <param name="resource">The recovery request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [HttpPost("request")]
    [AllowAnonymous]
    [EndpointSummary("Request password reset")]
    [EndpointDescription("Sends a single use recovery token to the email of the account, when it exists")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RequestReset([FromBody] RequestPasswordResetResource resource,
        CancellationToken cancellationToken)
    {
        var command = RequestPasswordResetCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await passwordRecoveryService.Handle(command, cancellationToken);

        return IamActionResultAssembler.ToActionResultFromPasswordRecoveryResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            Accepted
        );
    }

    /// <summary>
    ///     Sets a new password with a recovery token.
    /// </summary>
    /// <param name="resource">The reset request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [HttpPost("reset")]
    [AllowAnonymous]
    [EndpointSummary("Reset password")]
    [EndpointDescription("Replaces the password of the account that owns the recovery token")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordResource resource,
        CancellationToken cancellationToken)
    {
        var command = ResetPasswordCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await passwordRecoveryService.Handle(command, cancellationToken);

        return IamActionResultAssembler.ToActionResultFromPasswordRecoveryResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            NoContent
        );
    }
}
