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
[Route("api/v1/cooperatives/{cooperativeId:long}/members/{memberId:long}/account")]
[Produces("application/json")]
[Tags("Cooperatives")]
public class CooperativeMemberAccountsController(ICooperativeCommandService commands, IStringLocalizer<ErrorMessages> errors, ProblemDetailsFactory problems) : ControllerBase
{
    private IActionResult Missing(ProfilesError code) => ProfilesActionResultAssembler.ToActionResultFromError(this, code, errors, problems);

    [HttpPut]
    [Authorize(ERoles.CooperativeDirector)]
    [EndpointSummary("Link a member to a producer account by email")]
    [ProducesResponseType(typeof(CooperativeMemberResource), 200)]
    public async Task<IActionResult> Link(long cooperativeId, long memberId, LinkCooperativeMemberAccountResource resource, CancellationToken ct)
    {
        var result = await commands.Handle(LinkCooperativeMemberAccountCommandFromResourceAssembler.ToCommandFromResource(cooperativeId, HttpContext.GetAuthenticatedUser()!.Id.Value, memberId, resource), ct);
        return ProfilesActionResultAssembler.ToActionResultFromResult(this, result, errors, problems, value => Ok(CooperativeMemberResourceFromEntityAssembler.ToResourceFromEntity(value)));
    }
}
