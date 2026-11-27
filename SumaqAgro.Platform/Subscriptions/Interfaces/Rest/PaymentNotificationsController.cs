using System.Net.Mime;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using SumaqAgro.Platform.Subscriptions.Application.CommandServices;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Commands;

namespace SumaqAgro.Platform.Subscriptions.Interfaces.Rest;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Subscriptions")]
public class PaymentNotificationsController(
    ISubscriptionCommandService subscriptionCommandService,
    ILogger<PaymentNotificationsController> logger)
    : ControllerBase
{
    /// <summary>
    ///     Receives a payment notification from the provider.
    /// </summary>
    /// <remarks>
    ///     The provider calls this endpoint without a token, so it is anonymous. Nothing in the request is
    ///     trusted: the payment is always re-read from the provider before the subscription changes.
    ///     It always answers 200 so the provider does not retry a notification that was already handled.
    /// </remarks>
    /// <param name="type">The notification type sent by the provider.</param>
    /// <param name="topic">The legacy notification topic sent by the provider.</param>
    /// <param name="id">The resource identifier sent by the provider.</param>
    /// <param name="dataId">The payment identifier sent by the provider as <c>data.id</c>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [HttpPost]
    [AllowAnonymous]
    [EndpointSummary("Receive a payment notification")]
    [EndpointDescription("Receives a payment notification from the payment provider")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ReceiveNotification(
        [FromQuery] string? type,
        [FromQuery] string? topic,
        [FromQuery] string? id,
        [FromQuery(Name = "data.id")] string? dataId,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        CancellationToken cancellationToken)
    {
        var notificationType = type ?? topic;
        if (notificationType is null && body is { ValueKind: JsonValueKind.Object } document &&
            document.TryGetProperty("type", out var bodyType) && bodyType.ValueKind == JsonValueKind.String)
            notificationType = bodyType.GetString();
        string? bodyId = null;
        if (body is { ValueKind: JsonValueKind.Object } payload &&
            payload.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.Object &&
            data.TryGetProperty("id", out var nestedId) && nestedId.ValueKind is JsonValueKind.String or JsonValueKind.Number)
            bodyId = nestedId.ToString();
        var providerPaymentId = dataId ?? bodyId ?? id;

        if (notificationType != "payment")
            return Ok();

        try
        {
            var result = await subscriptionCommandService.Handle(
                new ConfirmPaymentCommand(providerPaymentId!, null), cancellationToken);
            if (result.IsFailure) logger.LogWarning("A payment notification could not be applied: {Code}", result.Error);
        }
        catch (ArgumentException)
        {
            logger.LogWarning("A payment notification contained an invalid identifier.");
        }

        return Ok();
    }
}
