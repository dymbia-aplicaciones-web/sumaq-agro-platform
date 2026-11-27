namespace SumaqAgro.Platform.Shared.Application.Internal.OutboundServices;

/// <summary>
///     Outbound port to send notification emails, shared by every bounded context.
/// </summary>
/// <remarks>
///     The contexts only know this contract; the infrastructure decides the provider (Brevo)
///     or disables delivery when notifications are turned off.
/// </remarks>
public interface IEmailSender
{
    /// <summary>
    ///     Gets a value indicating whether emails really leave the application.
    /// </summary>
    bool IsEnabled { get; }

    /// <summary>
    ///     Sends one HTML email.
    /// </summary>
    /// <param name="recipientEmail">The destination address.</param>
    /// <param name="subject">The subject.</param>
    /// <param name="htmlContent">The body, already escaped by the caller.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="EmailDeliveryFailedException">
    ///     Thrown when the provider rejects the email or cannot be reached.
    /// </exception>
    Task SendAsync(string recipientEmail, string subject, string htmlContent,
        CancellationToken cancellationToken = default);
}

/// <summary>
///     Raised when the email provider rejects the message or cannot be reached.
/// </summary>
/// <param name="reason">The reason of the failure, without personal data.</param>
public sealed class EmailDeliveryFailedException(string reason) : Exception(reason);
