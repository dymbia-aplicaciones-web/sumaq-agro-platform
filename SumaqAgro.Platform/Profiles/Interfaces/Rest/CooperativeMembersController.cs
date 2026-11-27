using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;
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
[Tags("Cooperatives")]
public class CooperativeMembersController(
    ICooperativeQueryService cooperativeQueryService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    /// <summary>
    ///     Finds cooperative members by cooperative or by account.
    /// </summary>
    /// <remarks>
    ///     Send <c>cooperativeId</c> for the member list of a cooperative, or <c>userId</c> for the
    ///     memberships of a user.
    /// </remarks>
    /// <param name="cooperativeId">The identifier of the cooperative.</param>
    /// <param name="userId">The IAM account of the member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching members.</returns>
    [HttpGet]
    [EndpointSummary("Find cooperative members")]
    [EndpointDescription("Finds the members of a cooperative, or the memberships of a user")]
    [ProducesResponseType(typeof(IEnumerable<CooperativeMemberResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetMembers([FromQuery] long? cooperativeId, [FromQuery] long? userId,
        CancellationToken cancellationToken)
    {
        if (cooperativeId is null && userId is null)
            return ProfilesActionResultAssembler.ToActionResultFromError(this,
                ProfilesError.InvalidRequestParameters, _errorLocalizer, _problemDetailsFactory);

        var members = cooperativeId is not null
            ? await cooperativeQueryService.Handle(
                new GetCooperativeMembersByCooperativeIdQuery(cooperativeId.Value), cancellationToken)
            : await cooperativeQueryService.Handle(new GetCooperativeMembersByUserIdQuery(userId!.Value),
                cancellationToken);

        return Ok(members.Select(CooperativeMemberResourceFromEntityAssembler.ToResourceFromEntity));
    }
}
