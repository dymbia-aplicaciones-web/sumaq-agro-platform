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
[Route("api/v1/cooperatives/{cooperativeId:long}/member-candidates")]
[Produces("application/json")]
[Tags("Cooperatives")]
public class CooperativeMemberCandidatesController(ICooperativeQueryService queries, IProfileQueryService profiles, IExternalIamService iam, CooperativeAccess access, IStringLocalizer<ErrorMessages> errors, ProblemDetailsFactory problems) : ControllerBase
{
    private IActionResult Missing(ProfilesError code) => ProfilesActionResultAssembler.ToActionResultFromError(this, code, errors, problems);

    [HttpGet]
    [Authorize(ERoles.CooperativeDirector)]
    [EndpointSummary("Look up a producer by email")]
    [ProducesResponseType(typeof(MemberCandidateResource), 200)]
    public async Task<IActionResult> Find(long cooperativeId, [FromQuery, Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired] string email, CancellationToken ct)
    {
        if (!await access.Manages(HttpContext, cooperativeId, ct)) return Missing(ProfilesError.CooperativeNotFound);
        var userId = await iam.FindFarmerUserIdByEmail(email, ct);
        var p = userId is null ? null : await profiles.Handle(new GetProfileByUserIdQuery(userId.Value), ct);
        if (p is null) return Missing(ProfilesError.ProfileNotFound);
        var c = await queries.Handle(new GetCooperativeByIdQuery(cooperativeId), ct);
        return Ok(new MemberCandidateResource(p.UserId, email.Trim().ToLowerInvariant(), p.FirstName, p.LastName, p.Dni, p.PhoneNumber, c!.HasActiveMember(p.UserId)));
    }
}
