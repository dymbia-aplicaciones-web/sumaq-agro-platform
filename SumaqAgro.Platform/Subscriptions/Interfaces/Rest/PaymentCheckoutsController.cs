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
[Route("api/v1/subscriptions/me")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Subscriptions")]
public class PaymentCheckoutsController(
    ISubscriptionCommandService subscriptionCommandService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    /// <summary>
    ///     Starts paying a plan in the payment provider checkout.
    /// </summary>
    /// <param name="resource">The plan and billing cycle to pay.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The checkout the producer must open.</returns>
    [HttpPost("checkout-sessions")]
    [EndpointSummary("Start a payment checkout")]
    [EndpointDescription("Creates a checkout in the payment provider so the producer can pay a plan")]
    [ProducesResponseType(typeof(PaymentCheckoutResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> StartPaymentCheckout([FromBody] StartPaymentCheckoutResource resource,
        CancellationToken cancellationToken)
    {
        if (HttpContext.GetAuthenticatedUser() is not { } account) return Unauthorized();

        if (!PlanSelectionAccess.CanSelect(account, resource.PlanCode)) return StatusCode(403);

        var command = StartPaymentCheckoutCommandFromResourceAssembler.ToCommandFromResource(account.Id.Value,
            resource);
        var result = await subscriptionCommandService.Handle(command, cancellationToken);

        return SubscriptionsActionResultAssembler.ToActionResultFromResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            checkout => StatusCode(StatusCodes.Status201Created,
                PaymentCheckoutResourceFromEntityAssembler.ToResourceFromEntity(checkout))
        );
    }

}
