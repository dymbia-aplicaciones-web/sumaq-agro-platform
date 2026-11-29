using System.ComponentModel.DataAnnotations;
using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Extensions;
using SumaqAgro.Platform.Shared.Interfaces.Rest.ProblemDetails;
using SumaqAgro.Platform.Shared.Resources.Errors;
using SumaqAgro.Platform.Subscriptions.Application.CommandServices;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Commands;
using SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Resources;
using SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Transform;

namespace SumaqAgro.Platform.Subscriptions.Interfaces.Rest;

[Authorize]
[ApiController]
[Route("api/v1/subscriptions/me/payment-confirmations")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Subscriptions")]
public class PaymentConfirmationsController(
    ISubscriptionCommandService subscriptionCommandService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    [HttpPost("by-reference")]
    [EndpointSummary("Confirm the authenticated account's checkout by reference")]
    [ProducesResponseType(typeof(PaymentResource), StatusCodes.Status200OK)]
    public async Task<IActionResult> ConfirmCheckout(
        [FromQuery, Required, RegularExpression("^mp-[0-9a-f]{8}(-[0-9a-f]{4}){3}-[0-9a-f]{12}$")] string reference,
        CancellationToken cancellationToken)
    {
        if (HttpContext.GetAuthenticatedUser() is not { } account) return Unauthorized();

        var result = await subscriptionCommandService.Handle(
            new ConfirmCheckoutCommand(reference, account.Id.Value), cancellationToken);
        return SubscriptionsActionResultAssembler.ToActionResultFromResult(
            this, result, _errorLocalizer, _problemDetailsFactory,
            payment => Ok(PaymentResourceFromEntityAssembler.ToResourceFromEntity(payment)));
    }

    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    /// <summary>
    ///     Applies the outcome of a provider payment started by the caller.
    /// </summary>
    /// <remarks>
    ///     The outcome is always read from the provider, never trusted from the browser.
    /// </remarks>
    /// <param name="resource">The provider payment to confirm.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The confirmed payment.</returns>
    [HttpPost]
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
