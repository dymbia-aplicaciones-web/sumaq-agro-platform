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
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> StartPaymentCheckout([FromBody] StartPaymentCheckoutResource resource,
        CancellationToken cancellationToken)
    {
        if (HttpContext.GetAuthenticatedUser() is not { } account) return Unauthorized();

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

    /// <summary>
    ///     Applies the outcome of a provider payment started by the caller.
    /// </summary>
    /// <remarks>
    ///     The outcome is always read from the provider, never trusted from the browser.
    /// </remarks>
    /// <param name="resource">The provider payment to confirm.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The confirmed payment.</returns>
    [HttpPost("payment-confirmations")]
    [EndpointSummary("Confirm a payment")]
    [EndpointDescription("Reads the payment from the provider and applies its outcome")]
    [ProducesResponseType(typeof(PaymentResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> ConfirmPayment([FromBody] ConfirmPaymentResource resource,
        CancellationToken cancellationToken)
    {
        if (HttpContext.GetAuthenticatedUser() is not { } account) return Unauthorized();

        var command = ConfirmPaymentCommandFromResourceAssembler.ToCommandFromResource(resource,
            account.Id.Value);
        var result = await subscriptionCommandService.Handle(command, cancellationToken);

        return SubscriptionsActionResultAssembler.ToActionResultFromResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            payment => Ok(PaymentResourceFromEntityAssembler.ToResourceFromEntity(payment))
        );
    }
}
