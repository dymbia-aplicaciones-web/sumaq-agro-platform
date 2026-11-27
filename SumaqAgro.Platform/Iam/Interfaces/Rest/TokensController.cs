using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using SumaqAgro.Platform.Iam.Application.CommandServices;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using SumaqAgro.Platform.Iam.Interfaces.Rest.Resources;
using SumaqAgro.Platform.Iam.Interfaces.Rest.Transform;
using SumaqAgro.Platform.Profiles.Interfaces.Acl;
using SumaqAgro.Platform.Shared.Interfaces.Rest.ProblemDetails;
using SumaqAgro.Platform.Shared.Resources.Errors;

namespace SumaqAgro.Platform.Iam.Interfaces.Rest;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Authentication")]
public class TokensController(
    IUserCommandService userCommandService,
    IProfilesContextFacade profilesContextFacade,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    /// <summary>
    ///     Authenticates the supplied credentials and returns an access token.
    /// </summary>
    /// <param name="signInResource">The sign-in request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The authenticated user and its access token.</returns>
    [HttpPost]
    [AllowAnonymous]
    [EndpointSummary("Create authentication token")]
    [EndpointDescription("Authenticates user credentials and issues a JWT bearer token")]
    [ProducesResponseType(typeof(AuthenticatedUserResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GenerateToken([FromBody] SignInResource signInResource,
        CancellationToken cancellationToken)
    {
        var signInCommand = SignInCommandFromResourceAssembler.ToCommandFromResource(signInResource);
        var result = await userCommandService.Handle(signInCommand, cancellationToken);

        if (result.IsFailure)
            return IamActionResultAssembler.ToActionResultFromSignInResult(
                this, result, errorLocalizer, problemDetailsFactory, _ => Ok());

        var fullName = await profilesContextFacade.FetchFullNameByUserId(result.Value.user.Id.Value,
            cancellationToken);

        return IamActionResultAssembler.ToActionResultFromSignInResult(
            this,
            result,
            errorLocalizer,
            problemDetailsFactory,
            userAndToken => Ok(AuthenticatedUserResourceFromEntityAssembler.ToResourceFromEntity(
                userAndToken.user, userAndToken.token, fullName))
        );
    }
}
