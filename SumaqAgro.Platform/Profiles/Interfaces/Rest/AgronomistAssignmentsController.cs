using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using SumaqAgro.Platform.Profiles.Application.CommandServices;
using SumaqAgro.Platform.Profiles.Application.QueryServices;
using SumaqAgro.Platform.Profiles.Domain.Model;
using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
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
[Tags("Agronomist Assignments")]
public class AgronomistAssignmentsController(
    IAgronomistAssignmentCommandService agronomistAssignmentCommandService,
    IAgronomistAssignmentQueryService agronomistAssignmentQueryService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    /// <summary>
    ///     Assigns an agronomist of a cooperative to a field plot.
    /// </summary>
    /// <param name="resource">The assignment data.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created assignment.</returns>
    [HttpPost]
    [Authorize(ERoles.CooperativeDirector)]
    [EndpointSummary("Assign an agronomist to a plot")]
    [EndpointDescription("Assigns an agronomist of a cooperative to a field plot")]
    [ProducesResponseType(typeof(AgronomistAssignmentResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AssignAgronomistToPlot([FromBody] AssignAgronomistToPlotResource resource,
        CancellationToken cancellationToken)
    {
        var command = AssignAgronomistToPlotCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await agronomistAssignmentCommandService.Handle(command, cancellationToken);

        return ProfilesActionResultAssembler.ToActionResultFromResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            created => CreatedAtAction(nameof(GetAssignmentById), new { assignmentId = created.Id.Value },
                AgronomistAssignmentResourceFromEntityAssembler.ToResourceFromEntity(created))
        );
    }

    /// <summary>
    ///     Gets an agronomist assignment by its identifier.
    /// </summary>
    /// <param name="assignmentId">The identifier of the assignment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The assignment resource.</returns>
    [HttpGet("{assignmentId:long}")]
    [EndpointSummary("Get an assignment by its id")]
    [EndpointDescription("Get an agronomist assignment by its id")]
    [ProducesResponseType(typeof(AgronomistAssignmentResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAssignmentById([FromRoute] long assignmentId,
        CancellationToken cancellationToken)
    {
        var assignment = await agronomistAssignmentQueryService.Handle(
            new GetAgronomistAssignmentByIdQuery(assignmentId), cancellationToken);

        return ProfilesActionResultAssembler.ToActionResultFromEntity(
            this,
            assignment,
            ProfilesError.AgronomistAssignmentNotFound,
            _errorLocalizer,
            _problemDetailsFactory,
            found => Ok(AgronomistAssignmentResourceFromEntityAssembler.ToResourceFromEntity(found))
        );
    }

    /// <summary>
    ///     Finds agronomist assignments.
    /// </summary>
    /// <remarks>
    ///     Send at most one filter: cooperativeId, producerUserId, agronomistUserId or plotId.
    ///     Without filters it returns every assignment.
    /// </remarks>
    /// <param name="cooperativeId">The identifier of the cooperative.</param>
    /// <param name="producerUserId">The IAM account of the plot owner.</param>
    /// <param name="agronomistUserId">The IAM account of the agronomist.</param>
    /// <param name="plotId">The identifier of the field plot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching assignments.</returns>
    [HttpGet]
    [EndpointSummary("Find assignments")]
    [EndpointDescription("Finds agronomist assignments by cooperative, producer, agronomist or plot")]
    [ProducesResponseType(typeof(IEnumerable<AgronomistAssignmentResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAssignments(
        [FromQuery] long? cooperativeId,
        [FromQuery] long? producerUserId,
        [FromQuery] long? agronomistUserId,
        [FromQuery] long? plotId,
        CancellationToken cancellationToken)
    {
        IEnumerable<AgronomistAssignment> assignments;

        if (cooperativeId is not null)
            assignments = await agronomistAssignmentQueryService.Handle(
                new GetAgronomistAssignmentsByCooperativeQuery(cooperativeId.Value), cancellationToken);
        else if (producerUserId is not null)
            assignments = await agronomistAssignmentQueryService.Handle(
                new GetAgronomistAssignmentsByProducerUserIdQuery(producerUserId.Value), cancellationToken);
        else if (agronomistUserId is not null)
            assignments = await agronomistAssignmentQueryService.Handle(
                new GetAgronomistAssignmentsByAgronomistUserIdQuery(agronomistUserId.Value), cancellationToken);
        else if (plotId is not null)
            assignments = await agronomistAssignmentQueryService.Handle(
                new GetAgronomistAssignmentsByPlotIdQuery(plotId.Value), cancellationToken);
        else
            assignments = await agronomistAssignmentQueryService.Handle(new GetAllAgronomistAssignmentsQuery(),
                cancellationToken);

        return Ok(assignments.Select(AgronomistAssignmentResourceFromEntityAssembler.ToResourceFromEntity));
    }

    /// <summary>
    ///     Replaces the agronomist of an existing assignment.
    /// </summary>
    /// <param name="assignmentId">The identifier of the assignment.</param>
    /// <param name="resource">The new agronomist.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reassigned assignment.</returns>
    [HttpPost("{assignmentId:long}/reassignments")]
    [Authorize(ERoles.CooperativeDirector)]
    [EndpointSummary("Reassign an agronomist")]
    [EndpointDescription("Replaces the agronomist of an existing assignment")]
    [ProducesResponseType(typeof(AgronomistAssignmentResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ReassignAgronomist([FromRoute] long assignmentId,
        [FromBody] ReassignAgronomistResource resource, CancellationToken cancellationToken)
    {
        var command = ReassignAgronomistCommandFromResourceAssembler.ToCommandFromResource(assignmentId, resource);
        var result = await agronomistAssignmentCommandService.Handle(command, cancellationToken);

        return ProfilesActionResultAssembler.ToActionResultFromResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            reassigned => CreatedAtAction(nameof(GetAssignmentById),
                new { assignmentId = reassigned.Id.Value },
                AgronomistAssignmentResourceFromEntityAssembler.ToResourceFromEntity(reassigned))
        );
    }
}
