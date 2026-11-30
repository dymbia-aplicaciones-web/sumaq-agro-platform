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
[Route("api/v1/cooperatives/{cooperativeId:long}/invitations")]
[Produces("application/json")]
[Tags("Cooperatives")]
public class CooperativeInvitationsController(ICooperativeCommandService commands, ICooperativeQueryService queries, CooperativeAccess access, IStringLocalizer<ErrorMessages> errors, ProblemDetailsFactory problems) : ControllerBase
{
    private IActionResult Missing(ProfilesError code) => ProfilesActionResultAssembler.ToActionResultFromError(this, code, errors, problems);

    [HttpGet]
    [Authorize(ERoles.CooperativeDirector)]
    [EndpointSummary("Get pending and accepted agronomist invitations")]
    [ProducesResponseType(typeof(AgronomistInvitationResource[]), 200)]
    public async Task<IActionResult> List(long cooperativeId, CancellationToken ct)
    {
        if (!await access.Manages(HttpContext, cooperativeId, ct)) return Missing(ProfilesError.CooperativeNotFound);
        return Ok((await queries.FindInvitationsByCooperativeIdAsync(cooperativeId, ct)).Select(AgronomistInvitationResourceFromEntityAssembler.ToResourceFromEntity));
    }
    [HttpPost]
    [Authorize(ERoles.CooperativeDirector)]
    [EndpointSummary("Invite an agronomist to the technical team")]
    [ProducesResponseType(typeof(AgronomistInvitationResource), 201)]
    public async Task<IActionResult> Invite(long cooperativeId, InviteAgronomistResource resource, CancellationToken ct)
    {
        var result = await commands.Handle(InviteAgronomistCommandFromResourceAssembler.ToCommandFromResource(cooperativeId, HttpContext.GetAuthenticatedUser()!.Id.Value, resource), ct);
        return ProfilesActionResultAssembler.ToActionResultFromResult(this, result, errors, problems, value => CreatedResult(AgronomistInvitationResourceFromEntityAssembler.ToResourceFromEntity(value)));
    }
    private IActionResult CreatedResult(object value) => StatusCode(201, value);
}
