using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using SumaqAgro.Platform.Subscriptions.Application.QueryServices;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Queries;
using SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Resources;
using SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Transform;

namespace SumaqAgro.Platform.Subscriptions.Interfaces.Rest;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Subscriptions")]
public class PlansController(IPlanQueryService planQueryService) : ControllerBase
{
    /// <summary>
    ///     Lists the plans of the catalog.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Every plan of the catalog.</returns>
    [HttpGet]
    [EndpointSummary("Get all plans")]
    [EndpointDescription("Lists the subscription plans of the catalog")]
    [ProducesResponseType(typeof(IEnumerable<PlanResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllPlans(CancellationToken cancellationToken)
    {
        var plans = await planQueryService.Handle(new GetAllPlansQuery(), cancellationToken);
        return Ok(plans.Select(PlanResourceFromEntityAssembler.ToResourceFromEntity));
    }
}
