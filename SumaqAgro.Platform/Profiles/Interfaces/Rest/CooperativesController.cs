using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;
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
[Tags("Cooperatives")]
public class CooperativesController(
    ICooperativeCommandService cooperativeCommandService,
    ICooperativeQueryService cooperativeQueryService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    /// <summary>
    ///     Registers a cooperative directed by the caller.
    /// </summary>
    /// <param name="resource">The cooperative data.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The registered cooperative.</returns>
    [HttpPost]
    [Authorize(ERoles.CooperativeDirector)]
    [EndpointSummary("Register a cooperative")]
    [EndpointDescription("Registers a cooperative directed by the caller")]
    [ProducesResponseType(typeof(CooperativeResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RegisterCooperative([FromBody] RegisterCooperativeResource resource,
        CancellationToken cancellationToken)
    {
        var command = RegisterCooperativeCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await cooperativeCommandService.Handle(command, cancellationToken);

        return ProfilesActionResultAssembler.ToActionResultFromResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            created => CreatedAtAction(nameof(GetCooperativeById), new { cooperativeId = created.Id.Value },
                CooperativeResourceFromEntityAssembler.ToResourceFromEntity(created))
        );
    }

    /// <summary>
    ///     Lists the cooperatives, optionally filtered by director.
    /// </summary>
    /// <param name="managerUserId">The IAM account of the director, when filtering.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching cooperatives.</returns>
    [HttpGet]
    [EndpointSummary("Get cooperatives")]
    [EndpointDescription("Lists the cooperatives, optionally filtered by director")]
    [ProducesResponseType(typeof(IEnumerable<CooperativeResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCooperatives([FromQuery] long? managerUserId,
        CancellationToken cancellationToken)
    {
        var cooperatives = managerUserId is null
            ? await cooperativeQueryService.Handle(new GetAllCooperativesQuery(), cancellationToken)
            : await cooperativeQueryService.Handle(new GetCooperativesByManagerUserIdQuery(managerUserId.Value),
                cancellationToken);

        return Ok(cooperatives.Select(CooperativeResourceFromEntityAssembler.ToResourceFromEntity));
    }

    /// <summary>
    ///     Gets a cooperative by its identifier.
    /// </summary>
    /// <param name="cooperativeId">The identifier of the cooperative.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cooperative resource.</returns>
    [HttpGet("{cooperativeId:long}")]
    [EndpointSummary("Get a cooperative by its id")]
    [EndpointDescription("Get a cooperative by its id")]
    [ProducesResponseType(typeof(CooperativeResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCooperativeById([FromRoute] long cooperativeId,
        CancellationToken cancellationToken)
    {
        var cooperative = await cooperativeQueryService.Handle(new GetCooperativeByIdQuery(cooperativeId),
            cancellationToken);

        return ProfilesActionResultAssembler.ToActionResultFromEntity(
            this,
            cooperative,
            ProfilesError.CooperativeNotFound,
            _errorLocalizer,
            _problemDetailsFactory,
            found => Ok(CooperativeResourceFromEntityAssembler.ToResourceFromEntity(found))
        );
    }

    /// <summary>
    ///     Replaces the editable data of a cooperative.
    /// </summary>
    /// <param name="cooperativeId">The identifier of the cooperative.</param>
    /// <param name="resource">The new cooperative data.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated cooperative.</returns>
    [HttpPut("{cooperativeId:long}")]
    [Authorize(ERoles.CooperativeDirector)]
    [EndpointSummary("Update a cooperative")]
    [EndpointDescription("Replaces the editable data of a cooperative directed by the caller")]
    [ProducesResponseType(typeof(CooperativeResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateCooperative([FromRoute] long cooperativeId,
        [FromBody] UpdateCooperativeResource resource, CancellationToken cancellationToken)
    {
        if (await DirectsCooperativeAsync(cooperativeId, cancellationToken) is { } denied) return denied;

        var command = UpdateCooperativeCommandFromResourceAssembler.ToCommandFromResource(cooperativeId, resource);
        var result = await cooperativeCommandService.Handle(command, cancellationToken);

        return ProfilesActionResultAssembler.ToActionResultFromResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            updated => Ok(CooperativeResourceFromEntityAssembler.ToResourceFromEntity(updated))
        );
    }

    /// <summary>
    ///     Adds a producer to a cooperative.
    /// </summary>
    /// <param name="cooperativeId">The identifier of the cooperative.</param>
    /// <param name="resource">The member data.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The added member.</returns>
    [HttpPost("{cooperativeId:long}/members")]
    [Authorize(ERoles.CooperativeDirector)]
    [EndpointSummary("Add a member to a cooperative")]
    [EndpointDescription("Adds a producer to a cooperative directed by the caller")]
    [ProducesResponseType(typeof(CooperativeMemberResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddMember([FromRoute] long cooperativeId,
        [FromBody] AddCooperativeMemberResource resource, CancellationToken cancellationToken)
    {
        if (await DirectsCooperativeAsync(cooperativeId, cancellationToken) is { } denied) return denied;

        var command = AddCooperativeMemberCommandFromResourceAssembler.ToCommandFromResource(cooperativeId,
            resource);
        var result = await cooperativeCommandService.Handle(command, cancellationToken);

        return ProfilesActionResultAssembler.ToActionResultFromResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            created => StatusCode(StatusCodes.Status201Created,
                CooperativeMemberResourceFromEntityAssembler.ToResourceFromEntity(created))
        );
    }

    /// <summary>
    ///     Lists the members of a cooperative.
    /// </summary>
    /// <param name="cooperativeId">The identifier of the cooperative.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The members of the cooperative.</returns>
    [HttpGet("{cooperativeId:long}/members")]
    [EndpointSummary("Get the members of a cooperative")]
    [EndpointDescription("Lists the producers that belong to the cooperative")]
    [ProducesResponseType(typeof(IEnumerable<CooperativeMemberResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMembers([FromRoute] long cooperativeId, CancellationToken cancellationToken)
    {
        var members = await cooperativeQueryService.Handle(
            new GetCooperativeMembersByCooperativeIdQuery(cooperativeId), cancellationToken);

        return Ok(members.Select(CooperativeMemberResourceFromEntityAssembler.ToResourceFromEntity));
    }

    /// <summary>
    ///     Looks up whether a national identity document already belongs to the cooperative.
    /// </summary>
    /// <param name="cooperativeId">The identifier of the cooperative.</param>
    /// <param name="dni">The national identity document to look up.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The candidate resource.</returns>
    [HttpGet("{cooperativeId:long}/member-candidates")]
    [Authorize(ERoles.CooperativeDirector)]
    [EndpointSummary("Find a member candidate")]
    [EndpointDescription("Tells whether a DNI already belongs to the cooperative before adding it")]
    [ProducesResponseType(typeof(MemberCandidateResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> FindMemberCandidate([FromRoute] long cooperativeId, [FromQuery] string? dni,
        CancellationToken cancellationToken)
    {
        if (await DirectsCooperativeAsync(cooperativeId, cancellationToken) is { } denied) return denied;

        if (string.IsNullOrWhiteSpace(dni))
            return ProfilesActionResultAssembler.ToActionResultFromError(this,
                ProfilesError.InvalidRequestParameters, _errorLocalizer, _problemDetailsFactory);

        var member = await cooperativeQueryService.FindMemberByDniAsync(cooperativeId, dni.Trim(),
            cancellationToken);

        return Ok(member is null
            ? new MemberCandidateResource(dni.Trim(), null, null, false, null)
            : new MemberCandidateResource(member.Dni, member.FirstName, member.LastName, true, member.Id.Value));
    }

    /// <summary>
    ///     Links an IAM account to an existing member of the cooperative.
    /// </summary>
    /// <param name="cooperativeId">The identifier of the cooperative.</param>
    /// <param name="memberId">The identifier of the member.</param>
    /// <param name="resource">The account to link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The linked member.</returns>
    [HttpPut("{cooperativeId:long}/members/{memberId:long}/account")]
    [Authorize(ERoles.CooperativeDirector)]
    [EndpointSummary("Link an account to a member")]
    [EndpointDescription("Links an IAM account to an existing member of the cooperative")]
    [ProducesResponseType(typeof(CooperativeMemberResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> LinkMemberAccount([FromRoute] long cooperativeId, [FromRoute] long memberId,
        [FromBody] LinkCooperativeMemberAccountResource resource, CancellationToken cancellationToken)
    {
        if (await DirectsCooperativeAsync(cooperativeId, cancellationToken) is { } denied) return denied;

        var command = LinkCooperativeMemberAccountCommandFromResourceAssembler.ToCommandFromResource(cooperativeId,
            memberId, resource);
        var result = await cooperativeCommandService.Handle(command, cancellationToken);

        return ProfilesActionResultAssembler.ToActionResultFromResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            linked => Ok(CooperativeMemberResourceFromEntityAssembler.ToResourceFromEntity(linked))
        );
    }

    /// <summary>
    ///     Lists the agronomist invitations sent by the cooperative.
    /// </summary>
    /// <param name="cooperativeId">The identifier of the cooperative.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invitations of the cooperative.</returns>
    [HttpGet("{cooperativeId:long}/invitations")]
    [Authorize(ERoles.CooperativeDirector)]
    [EndpointSummary("Get the invitations of a cooperative")]
    [EndpointDescription("Lists the agronomist invitations sent by the cooperative")]
    [ProducesResponseType(typeof(IEnumerable<AgronomistInvitationResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetInvitations([FromRoute] long cooperativeId,
        CancellationToken cancellationToken)
    {
        if (await DirectsCooperativeAsync(cooperativeId, cancellationToken) is { } denied) return denied;

        var invitations = await cooperativeQueryService.FindInvitationsByCooperativeIdAsync(cooperativeId,
            cancellationToken);

        return Ok(invitations.Select(AgronomistInvitationResourceFromEntityAssembler.ToResourceFromEntity));
    }

    /// <summary>
    ///     Invites an agronomist to create an account for the cooperative.
    /// </summary>
    /// <param name="cooperativeId">The identifier of the cooperative.</param>
    /// <param name="resource">The invitation data.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sent invitation.</returns>
    [HttpPost("{cooperativeId:long}/invitations")]
    [Authorize(ERoles.CooperativeDirector)]
    [EndpointSummary("Invite an agronomist")]
    [EndpointDescription("Invites an agronomist to create an account for the cooperative")]
    [ProducesResponseType(typeof(AgronomistInvitationResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> InviteAgronomist([FromRoute] long cooperativeId,
        [FromBody] InviteAgronomistResource resource, CancellationToken cancellationToken)
    {
        if (await DirectsCooperativeAsync(cooperativeId, cancellationToken) is { } denied) return denied;

        var command = InviteAgronomistCommandFromResourceAssembler.ToCommandFromResource(cooperativeId, resource);
        var result = await cooperativeCommandService.Handle(command, cancellationToken);

        return ProfilesActionResultAssembler.ToActionResultFromResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            created => StatusCode(StatusCodes.Status201Created,
                AgronomistInvitationResourceFromEntityAssembler.ToResourceFromEntity(created))
        );
    }

    /// <summary>
    ///     Checks that the caller directs the cooperative.
    /// </summary>
    /// <param name="cooperativeId">The identifier of the cooperative.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The problem details result when the caller is not the director, otherwise null.</returns>
    private async Task<IActionResult?> DirectsCooperativeAsync(long cooperativeId,
        CancellationToken cancellationToken)
    {
        var cooperative = await cooperativeQueryService.Handle(new GetCooperativeByIdQuery(cooperativeId),
            cancellationToken);
        if (cooperative is null)
            return ProfilesActionResultAssembler.ToActionResultFromError(this, ProfilesError.CooperativeNotFound,
                _errorLocalizer, _problemDetailsFactory);

        var callerUserId = HttpContext.GetAuthenticatedUser()?.Id.Value;
        return callerUserId == cooperative.ManagerUserId
            ? null
            : ProfilesActionResultAssembler.ToActionResultFromError(this, ProfilesError.NotCooperativeDirector,
                _errorLocalizer, _problemDetailsFactory);
    }
}
