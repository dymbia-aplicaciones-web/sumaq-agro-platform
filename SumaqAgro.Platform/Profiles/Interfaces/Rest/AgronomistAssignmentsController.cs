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
[Route("api/v1/agronomist-assignments")]
[Produces("application/json")]
[Tags("Agronomist Assignments")]
public class AgronomistAssignmentsController(IAgronomistAssignmentCommandService commands, IAgronomistAssignmentQueryService queries, CooperativeAccess access, IStringLocalizer<ErrorMessages> errors, ProblemDetailsFactory problems) : ControllerBase
{
    private IActionResult Missing(ProfilesError code) => ProfilesActionResultAssembler.ToActionResultFromError(this, code, errors, problems);

    [HttpGet("{assignmentId:long}")]
    [EndpointSummary("Get an agronomist assignment")]
    [ProducesResponseType(typeof(AgronomistAssignmentResource), 200)]
    public async Task<IActionResult> Get(long assignmentId, CancellationToken ct)
    {
        var a = await queries.Handle(new GetAgronomistAssignmentByIdQuery(assignmentId), ct);
        return a is null ? Missing(ProfilesError.AgronomistAssignmentNotFound) : Ok(AgronomistAssignmentResourceFromEntityAssembler.ToResourceFromEntity(a));
    }
    [HttpGet]
    [EndpointSummary("Find agronomist assignments")]
    [ProducesResponseType(typeof(AgronomistAssignmentResource[]), 200)]
    public async Task<IActionResult> List([FromQuery] long? cooperativeId, [FromQuery] long? producerUserId, [FromQuery] long? agronomistUserId, [FromQuery] long? plotId, CancellationToken ct)
    {
        var items = cooperativeId is not null ? await queries.Handle(new GetAgronomistAssignmentsByCooperativeQuery(cooperativeId.Value), ct) : producerUserId is not null ? await queries.Handle(new GetAgronomistAssignmentsByProducerUserIdQuery(producerUserId.Value), ct) : agronomistUserId is not null ? await queries.Handle(new GetAgronomistAssignmentsByAgronomistUserIdQuery(agronomistUserId.Value), ct) : plotId is not null ? await queries.Handle(new GetAgronomistAssignmentsByPlotIdQuery(plotId.Value), ct) : await queries.Handle(new GetAllAgronomistAssignmentsQuery(), ct);
        return Ok(items.Select(AgronomistAssignmentResourceFromEntityAssembler.ToResourceFromEntity));
    }
    [HttpPost]
    [Authorize(ERoles.CooperativeDirector)]
    [EndpointSummary("Assign a technical-team agronomist to a member's plot")]
    [ProducesResponseType(typeof(AgronomistAssignmentResource), 201)]
    public async Task<IActionResult> Assign(AssignAgronomistToPlotResource resource, CancellationToken ct)
    {
        if (!await access.Manages(HttpContext, resource.CooperativeId, ct)) return Missing(ProfilesError.CooperativeNotFound);
        var result = await commands.Handle(AssignAgronomistToPlotCommandFromResourceAssembler.ToCommandFromResource(resource), ct);
        return ProfilesActionResultAssembler.ToActionResultFromResult(this, result, errors, problems, value => CreatedResult(AgronomistAssignmentResourceFromEntityAssembler.ToResourceFromEntity(value)));
    }
    private IActionResult CreatedResult(object value) => StatusCode(201, value);
    [HttpPost("{assignmentId:long}/reassignments")]
    [Authorize(ERoles.CooperativeDirector)]
    [EndpointSummary("Reassign a plot and preserve assignment history")]
    [ProducesResponseType(typeof(AgronomistAssignmentResource), 200)]
    public async Task<IActionResult> Reassign(long assignmentId, ReassignAgronomistResource resource, CancellationToken ct)
    {
        if (!await access.ManagesAssignment(HttpContext, assignmentId, ct)) return Missing(ProfilesError.AgronomistAssignmentNotFound);
        var result = await commands.Handle(ReassignAgronomistCommandFromResourceAssembler.ToCommandFromResource(assignmentId, resource), ct);
        return ProfilesActionResultAssembler.ToActionResultFromResult(this, result, errors, problems, value => Ok(AgronomistAssignmentResourceFromEntityAssembler.ToResourceFromEntity(value)));
    }
}
