using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Extensions;
using SumaqAgro.Platform.Profiles.Application.CommandServices;
using SumaqAgro.Platform.Profiles.Application.QueryServices;
using SumaqAgro.Platform.Profiles.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Profiles.Domain.Model;
using SumaqAgro.Platform.Profiles.Domain.Model.Queries;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;
using SumaqAgro.Platform.Shared.Interfaces.Rest.ProblemDetails;
using SumaqAgro.Platform.Shared.Resources.Errors;
namespace SumaqAgro.Platform.Profiles.Interfaces.Rest;
[Authorize]
[ApiController]
[Route("api/v1/profiles")]
[Produces("application/json")]
[Tags("Profiles")]
public class ProfilesController(IProfileCommandService commands, IProfileQueryService queries, IExternalIamService iam, IStringLocalizer<ErrorMessages> errors, ProblemDetailsFactory problems) : ControllerBase
{
    private IActionResult Missing(ProfilesError code) => ProfilesActionResultAssembler.ToActionResultFromError(this, code, errors, problems);

    private async Task<ProfileResource> Resource(Domain.Model.Aggregates.Profile p, CancellationToken ct)
    {
        var owner = HttpContext.GetAuthenticatedUser()?.Id.Value == p.UserId;
        return ProfileResourceFromEntityAssembler.ToResourceFromEntity(p, owner ? await iam.FetchEmailByUserId(p.UserId, ct) : null, owner);
    }
    [HttpGet]
    [EndpointSummary("Get the requested profile, or the caller's profile")]
    [ProducesResponseType(typeof(ProfileResource[]), 200)]
    public async Task<IActionResult> GetProfiles([FromQuery] long? userId, CancellationToken ct)
    {
        var id = userId ?? HttpContext.GetAuthenticatedUser()!.Id.Value;
        if (id <= 0) return BadRequest();
        var p = await queries.Handle(new GetProfileByUserIdQuery(id), ct);
        return Ok(p is null ? Array.Empty<ProfileResource>() : new[] { await Resource(p, ct) });
    }
    [HttpGet("{profileId:long}")]
    [EndpointSummary("Get profile by its identifier")]
    [ProducesResponseType(typeof(ProfileResource), 200)]
    public async Task<IActionResult> Get(long profileId, CancellationToken ct)
    {
        if (profileId <= 0) return BadRequest();
        var p = await queries.Handle(new GetProfileByIdQuery(profileId), ct);
        return p is null ? Missing(ProfilesError.ProfileNotFound) : Ok(await Resource(p, ct));
    }
    [HttpPatch("{profileId:long}")]
    [EndpointSummary("Update the caller's profile")]
    [ProducesResponseType(typeof(ProfileResource), 200)]
    public async Task<IActionResult> Update(long profileId, UpdateProfileResource resource, CancellationToken ct)
    {
        var p = await queries.Handle(new GetProfileByIdQuery(profileId), ct);
        if (p is not null && p.UserId != HttpContext.GetAuthenticatedUser()!.Id.Value) return StatusCode(403);
        var result = await commands.Handle(UpdateProfileCommandFromResourceAssembler.ToCommandFromResource(profileId, resource), ct);
        if (result.IsFailure) return ProfilesActionResultAssembler.ToActionResultFromResult(this, result, errors, problems, value => Ok(value));
        return Ok(await Resource(result.Value!, ct));
    }
}
