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
[Route("api/v1/cooperatives")]
[Produces("application/json")]
[Tags("Cooperatives")]
public class CooperativesController(ICooperativeCommandService commands, ICooperativeQueryService queries, CooperativeAccess access, IStringLocalizer<ErrorMessages> errors, ProblemDetailsFactory problems) : ControllerBase
{
    private IActionResult Missing(ProfilesError code) => ProfilesActionResultAssembler.ToActionResultFromError(this, code, errors, problems);

    [HttpGet]
    [EndpointSummary("List cooperatives, optionally filtered by director")]
    [ProducesResponseType(typeof(CooperativeResource[]), 200)]
    public async Task<IActionResult> List([FromQuery] long? directorUserId, CancellationToken ct) =>
        Ok((directorUserId is null ? await queries.Handle(new GetAllCooperativesQuery(), ct) : await queries.Handle(new GetCooperativesByManagerUserIdQuery(directorUserId.Value), ct)).Select(CooperativeResourceFromEntityAssembler.ToResourceFromEntity));
    [HttpGet("{cooperativeId:long}")]
    [EndpointSummary("Get a cooperative")]
    [ProducesResponseType(typeof(CooperativeResource), 200)]
    public async Task<IActionResult> Get(long cooperativeId, CancellationToken ct)
    {
        var c = await queries.Handle(new GetCooperativeByIdQuery(cooperativeId), ct);
        return c is null ? Missing(ProfilesError.CooperativeNotFound) : Ok(CooperativeResourceFromEntityAssembler.ToResourceFromEntity(c));
    }
    [HttpPost]
    [Authorize(ERoles.CooperativeDirector)]
    [EndpointSummary("Register a cooperative")]
    [ProducesResponseType(typeof(CooperativeResource), 201)]
    public async Task<IActionResult> Register(RegisterCooperativeResource resource, CancellationToken ct)
    {
        if (resource.ManagerUserId != HttpContext.GetAuthenticatedUser()!.Id.Value) return StatusCode(403);
        var result = await commands.Handle(RegisterCooperativeCommandFromResourceAssembler.ToCommandFromResource(resource), ct);
        return ProfilesActionResultAssembler.ToActionResultFromResult(this, result, errors, problems, value => CreatedResult(CooperativeResourceFromEntityAssembler.ToResourceFromEntity(value)));
    }
    private IActionResult CreatedResult(object value) => StatusCode(201, value);
    [HttpPut("{cooperativeId:long}")]
    [Authorize(ERoles.CooperativeDirector)]
    [EndpointSummary("Replace cooperative institutional data")]
    [ProducesResponseType(typeof(CooperativeResource), 200)]
    public async Task<IActionResult> Update(long cooperativeId, UpdateCooperativeResource resource, CancellationToken ct)
    {
        if (!await access.Manages(HttpContext, cooperativeId, ct)) return Missing(ProfilesError.CooperativeNotFound);
        var result = await commands.Handle(UpdateCooperativeCommandFromResourceAssembler.ToCommandFromResource(cooperativeId, resource), ct);
        return ProfilesActionResultAssembler.ToActionResultFromResult(this, result, errors, problems, value => Ok(CooperativeResourceFromEntityAssembler.ToResourceFromEntity(value)));
    }
}
