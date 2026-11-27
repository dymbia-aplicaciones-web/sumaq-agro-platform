using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Extensions;
using SumaqAgro.Platform.Shared.Interfaces.Rest.ProblemDetails;
using SumaqAgro.Platform.Shared.Resources.Errors;
using SumaqAgro.Platform.Subscriptions.Application.CommandServices;
using SumaqAgro.Platform.Subscriptions.Application.QueryServices;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Commands;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Queries;
using SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Resources;
using SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Transform;

namespace SumaqAgro.Platform.Subscriptions.Interfaces.Rest;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Subscriptions")]
public class SubscriptionsController(
    ISubscriptionCommandService subscriptionCommandService,
    ISubscriptionQueryService subscriptionQueryService,
    IPaymentQueryService paymentQueryService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    /// <summary>
    ///     Gets the subscription of the caller.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The subscription resource, or no content when the caller has none.</returns>
    [HttpGet("me")]
    [EndpointSummary("Get my subscription")]
    [EndpointDescription("Gets the subscription of the authenticated account")]
    [ProducesResponseType(typeof(SubscriptionResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> GetMySubscription(CancellationToken cancellationToken)
    {
        if (HttpContext.GetAuthenticatedUser() is not { } account) return Unauthorized();

        var subscription = await subscriptionQueryService.Handle(
            new GetSubscriptionByUserIdQuery(account.Id.Value), cancellationToken);

        return subscription is null
            ? NoContent()
            : Ok(SubscriptionResourceFromEntityAssembler.ToResourceFromEntity(subscription));
    }

    /// <summary>
    ///     Gets the payment attempts of the caller.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payment attempts of the caller.</returns>
    [HttpGet("me/payments")]
    [EndpointSummary("Get my payments")]
    [EndpointDescription("Lists the payment attempts of the authenticated account")]
    [ProducesResponseType(typeof(IEnumerable<PaymentResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyPayments(CancellationToken cancellationToken)
    {
        if (HttpContext.GetAuthenticatedUser() is not { } account) return Unauthorized();

        var payments = await paymentQueryService.Handle(new GetPaymentsByUserIdQuery(account.Id.Value),
            cancellationToken);

        return Ok(payments.Select(PaymentResourceFromEntityAssembler.ToResourceFromEntity));
    }

    /// <summary>
    ///     Stops the renewal of the subscription of the caller.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cancelled subscription.</returns>
    [HttpPost("me/cancellation")]
    [EndpointSummary("Cancel my subscription")]
    [EndpointDescription("Stops the renewal of the subscription of the authenticated account")]
    [ProducesResponseType(typeof(SubscriptionResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelMySubscription(CancellationToken cancellationToken)
    {
        if (HttpContext.GetAuthenticatedUser() is not { } account) return Unauthorized();

        var result = await subscriptionCommandService.Handle(
            new CancelSubscriptionCommand(account.Id.Value), cancellationToken);

        return SubscriptionsActionResultAssembler.ToActionResultFromResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            cancelled => Ok(SubscriptionResourceFromEntityAssembler.ToResourceFromEntity(cancelled))
        );
    }
}
