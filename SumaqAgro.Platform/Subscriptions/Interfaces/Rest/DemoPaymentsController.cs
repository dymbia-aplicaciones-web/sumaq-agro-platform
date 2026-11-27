using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Extensions;
using SumaqAgro.Platform.Shared.Interfaces.Rest.ProblemDetails;
using SumaqAgro.Platform.Shared.Resources.Errors;
using SumaqAgro.Platform.Subscriptions.Application.CommandServices;
using SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Resources;
using SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Transform;

namespace SumaqAgro.Platform.Subscriptions.Interfaces.Rest;

[Authorize]
[ApiController]
[Route("api/v1/subscriptions/me/demo-payments")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Subscriptions")]
public class DemoPaymentsController(
    ISubscriptionCommandService subscriptionCommandService,
    IConfiguration configuration,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    /// <summary>
    ///     Records a demo payment of a plan without reaching the payment provider.
    /// </summary>
    /// <remarks>
    ///     Only available while demo payments are enabled, which is disabled by default.
    /// </remarks>
    /// <param name="resource">The demo checkout data.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recorded payment.</returns>
    [HttpPost]
    [EndpointSummary("Pay a plan with a demo payment")]
    [EndpointDescription("Records a demo payment of a plan without reaching the payment provider")]
    [ProducesResponseType(typeof(PaymentResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Checkout([FromBody] CheckoutResource resource,
        CancellationToken cancellationToken)
    {
        if (!configuration.GetValue("Subscriptions:DemoPayments:Enabled", false))
            return NotFound();

        if (HttpContext.GetAuthenticatedUser() is not { } account) return Unauthorized();

        if (!PlanSelectionAccess.CanSelect(account, resource.PlanCode)) return StatusCode(403);

        var command = PaymentCommandFromResourceAssembler.ToCommandFromResource(account.Id.Value, resource);
        var result = await subscriptionCommandService.Handle(command, cancellationToken);

        return SubscriptionsActionResultAssembler.ToActionResultFromResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            payment => StatusCode(StatusCodes.Status201Created,
                PaymentResourceFromEntityAssembler.ToResourceFromEntity(payment))
        );
    }
}
