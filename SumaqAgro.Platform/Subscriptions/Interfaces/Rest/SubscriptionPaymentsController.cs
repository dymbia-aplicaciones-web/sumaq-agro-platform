using Microsoft.AspNetCore.Mvc;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Extensions;
using SumaqAgro.Platform.Subscriptions.Application.QueryServices;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Queries;
using SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Resources;
using SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Transform;
namespace SumaqAgro.Platform.Subscriptions.Interfaces.Rest;
[Authorize]
[ApiController]
[Route("api/v1/subscriptions/me/payments")]
[Produces("application/json")]
[Tags("Subscriptions")]
public class SubscriptionPaymentsController(IPaymentQueryService paymentQueryService) : ControllerBase
{
    /// <summary>
    ///     Gets the payment attempts of the caller.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payment attempts of the caller.</returns>
    [HttpGet]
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


}
