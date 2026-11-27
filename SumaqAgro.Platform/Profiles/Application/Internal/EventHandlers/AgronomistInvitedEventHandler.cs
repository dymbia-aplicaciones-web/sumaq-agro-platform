using SumaqAgro.Platform.Profiles.Domain.Model.Events;
using SumaqAgro.Platform.Shared.Application.Internal.EventHandlers;
using SumaqAgro.Platform.Shared.Application.Internal.OutboundServices;

namespace SumaqAgro.Platform.Profiles.Application.Internal.EventHandlers;

/// <summary>
///     Sends the sign-up invitation to the agronomist when a cooperative invites them.
/// </summary>
/// <param name="emailSender">The shared email sender.</param>
/// <param name="configuration">The application configuration.</param>
/// <param name="logger">The logger.</param>
public class AgronomistInvitedEventHandler(
    IEmailSender emailSender,
    IConfiguration configuration,
    ILogger<AgronomistInvitedEventHandler> logger)
    : IEventHandler<AgronomistInvitedEvent>
{
    /// <inheritdoc />
    public async Task Handle(AgronomistInvitedEvent domainEvent, CancellationToken cancellationToken)
    {
        var signUpUrl = configuration["Profiles:AgronomistInvitation:FrontendUrl"]
                        ?? "http://localhost:4200/iam/sign-up";

        var htmlContent =
            $"""
             <p>A cooperative invited you to join SumaqAgro as an agronomist.</p>
             <p><a href="{signUpUrl}">Create your account</a></p>
             """;

        try
        {
            await emailSender.SendAsync(domainEvent.Email, "You were invited to SumaqAgro", htmlContent,
                cancellationToken);
        }
        catch (EmailDeliveryFailedException exception)
        {
            // The recipient is not logged: it is personal data
            logger.LogWarning(exception, "The agronomist invitation could not be delivered.");
        }
    }
}
