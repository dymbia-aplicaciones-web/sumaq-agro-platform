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
[Route("api/v1/cooperative-members")]
[Produces("application/json")]
[Tags("Cooperatives")]
public class CooperativeMembersController(ICooperativeQueryService queries, IStringLocalizer<ErrorMessages> errors, ProblemDetailsFactory problems) : ControllerBase
{
    private IActionResult Missing(ProfilesError code) => ProfilesActionResultAssembler.ToActionResultFromError(this, code, errors, problems);

    [HttpGet]
    [EndpointSummary("Find memberships by cooperative or account")]
    [ProducesResponseType(typeof(CooperativeMemberResource[]), 200)]
    public async Task<IActionResult> Get([FromQuery] long? cooperativeId, [FromQuery] long? userId, CancellationToken ct)
    {
        if (cooperativeId is null && userId is null) return Missing(ProfilesError.InvalidRequestParameters);
        var members = cooperativeId is not null ? await queries.Handle(new GetCooperativeMembersByCooperativeIdQuery(cooperativeId.Value), ct) : await queries.Handle(new GetCooperativeMembersByUserIdQuery(userId!.Value), ct);
        return Ok(members.Select(CooperativeMemberResourceFromEntityAssembler.ToResourceFromEntity));
    }
}
