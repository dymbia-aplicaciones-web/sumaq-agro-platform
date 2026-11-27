using SumaqAgro.Platform.Shared.Application.Internal.OutboundServices;

namespace SumaqAgro.Platform.Shared.Infrastructure.Email;

/// <summary>
///     <see cref="IEmailSender" /> used when email notifications are turned off
///     (<c>Notifications:Email:Enabled = false</c>).
/// </summary>
/// <remarks>
///     It sends nothing, so the application starts without Brevo credentials.
/// </remarks>
public class DisabledEmailSender(ILogger<DisabledEmailSender> logger) : IEmailSender
{
    /// <inheritdoc />
    public bool IsEnabled => false;

    /// <inheritdoc />
    public Task SendAsync(string recipientEmail, string subject, string htmlContent,
        CancellationToken cancellationToken = default)
    {
        // The recipient is not logged: it is personal data
        logger.LogInformation("Email notifications are disabled; the email '{Subject}' was not sent", subject);
        return Task.CompletedTask;
    }
}
