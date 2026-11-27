using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Extensions;
using SumaqAgro.Platform.Profiles.Application.CommandServices;
using SumaqAgro.Platform.Profiles.Application.QueryServices;
using SumaqAgro.Platform.Profiles.Domain.Model;
using SumaqAgro.Platform.Profiles.Domain.Model.Queries;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;
using SumaqAgro.Platform.Shared.Interfaces.Rest.ProblemDetails;
using SumaqAgro.Platform.Shared.Resources.Errors;

namespace SumaqAgro.Platform.Profiles.Interfaces.Rest;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Profiles")]
public class ProfilesController(
    IProfileCommandService profileCommandService,
    IProfileQueryService profileQueryService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    /// <summary>
    ///     Gets the profile of the given account, or the profile of the caller when no account is given.
    /// </summary>
    /// <remarks>
    ///     The whole directory of users is never listed: only one profile, the caller own profile by default.
    ///     The phone number is only shown to the owner.
    /// </remarks>
    /// <param name="userId">The IAM account whose profile is requested.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list with the matching profile, or an empty list.</returns>
    [HttpGet]
    [EndpointSummary("Get profiles")]
    [EndpointDescription("Returns the profile of the given user, or the profile of the caller")]
    [ProducesResponseType(typeof(IEnumerable<ProfileResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProfiles([FromQuery] long? userId, CancellationToken cancellationToken)
    {
        var callerUserId = HttpContext.GetAuthenticatedUser()?.Id.Value;
        var requested = userId ?? callerUserId;
        if (requested is null) return Ok(Array.Empty<ProfileResource>());

        var profile = await profileQueryService.Handle(new GetProfileByUserIdQuery(requested.Value),
            cancellationToken);

        return Ok(profile is null
            ? []
            : new[] { ProfileResourceFromEntityAssembler.ToResourceFromEntity(profile, callerUserId) });
    }

    /// <summary>
    ///     Gets a profile by its identifier.
    /// </summary>
    /// <param name="profileId">The identifier of the profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profile resource.</returns>
    [HttpGet("{profileId:long}")]
    [EndpointSummary("Get a profile by its id")]
    [EndpointDescription("Get a profile by its id")]
    [ProducesResponseType(typeof(ProfileResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProfileById([FromRoute] long profileId, CancellationToken cancellationToken)
    {
        var callerUserId = HttpContext.GetAuthenticatedUser()?.Id.Value;
        var profile = await profileQueryService.Handle(new GetProfileByIdQuery(profileId), cancellationToken);

        return ProfilesActionResultAssembler.ToActionResultFromEntity(
            this,
            profile,
            ProfilesError.ProfileNotFound,
            _errorLocalizer,
            _problemDetailsFactory,
            found => Ok(ProfileResourceFromEntityAssembler.ToResourceFromEntity(found, callerUserId))
        );
    }

    /// <summary>
    ///     Replaces the editable data of a profile.
    /// </summary>
    /// <param name="profileId">The identifier of the profile.</param>
    /// <param name="resource">The new profile data.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated profile resource.</returns>
    [HttpPatch("{profileId:long}")]
    [EndpointSummary("Update a profile")]
    [EndpointDescription("Replaces the editable data of the profile of the caller")]
    [ProducesResponseType(typeof(ProfileResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProfile([FromRoute] long profileId,
        [FromBody] UpdateProfileResource resource, CancellationToken cancellationToken)
    {
        var profile = await profileQueryService.Handle(new GetProfileByIdQuery(profileId), cancellationToken);
        if (profile is null)
            return ProfilesActionResultAssembler.ToActionResultFromError(this, ProfilesError.ProfileNotFound,
                _errorLocalizer, _problemDetailsFactory);

        var callerUserId = HttpContext.GetAuthenticatedUser()?.Id.Value;
        if (callerUserId is null || callerUserId != profile.UserId)
            return StatusCode(StatusCodes.Status403Forbidden);

        var command = UpdateProfileCommandFromResourceAssembler.ToCommandFromResource(profile.UserId, resource);
        var result = await profileCommandService.Handle(command, cancellationToken);

        return ProfilesActionResultAssembler.ToActionResultFromResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            updated => Ok(ProfileResourceFromEntityAssembler.ToResourceFromEntity(updated, callerUserId))
        );
    }
}
