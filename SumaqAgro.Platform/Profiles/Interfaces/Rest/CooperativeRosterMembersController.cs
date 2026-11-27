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
[Route("api/v1/cooperatives/{cooperativeId:long}/members")]
[Produces("application/json")]
[Tags("Cooperatives")]
public class CooperativeRosterMembersController(ICooperativeCommandService commands, ICooperativeQueryService queries, IStringLocalizer<ErrorMessages> errors, ProblemDetailsFactory problems) : ControllerBase
{
    private IActionResult Missing(ProfilesError code) => ProfilesActionResultAssembler.ToActionResultFromError(this, code, errors, problems);

    [HttpGet]
    [EndpointSummary("Get cooperative members")]
    [ProducesResponseType(typeof(CooperativeMemberResource[]), 200)]
    public async Task<IActionResult> Get(long cooperativeId, CancellationToken ct)
    {
        if (await queries.Handle(new GetCooperativeByIdQuery(cooperativeId), ct) is null) return Missing(ProfilesError.CooperativeNotFound);
        return Ok((await queries.Handle(new GetCooperativeMembersByCooperativeIdQuery(cooperativeId), ct)).Select(CooperativeMemberResourceFromEntityAssembler.ToResourceFromEntity));
    }
    [HttpPost]
    [Authorize(ERoles.CooperativeDirector)]
    [EndpointSummary("Add a cooperative member")]
    [ProducesResponseType(typeof(CooperativeMemberResource), 201)]
    public async Task<IActionResult> Add(long cooperativeId, AddCooperativeMemberResource resource, CancellationToken ct)
    {
        var result = await commands.Handle(AddCooperativeMemberCommandFromResourceAssembler.ToCommandFromResource(cooperativeId, HttpContext.GetAuthenticatedUser()!.Id.Value, resource), ct);
        return ProfilesActionResultAssembler.ToActionResultFromResult(this, result, errors, problems, value => CreatedResult(CooperativeMemberResourceFromEntityAssembler.ToResourceFromEntity(value)));
    }
    private IActionResult CreatedResult(object value) => StatusCode(201, value);
}
