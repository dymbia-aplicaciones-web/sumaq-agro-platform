using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using SumaqAgro.Platform.Shared.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Shared.Infrastructure.Email.Configuration;

namespace SumaqAgro.Platform.Shared.Infrastructure.Email.Brevo.Services;

/// <summary>
///     Implementation of <see cref="IEmailSender" /> on top of the Brevo transactional email API
///     (<c>POST https://api.brevo.com/v3/smtp/email</c>).
/// </summary>
/// <remarks>
///     Registered only when <c>Notifications:Email:Enabled = true</c>. The API key needs the
///     transactional emails permission and the sender must be verified in Brevo.
/// </remarks>
public class BrevoEmailSender : IEmailSender
{
    private readonly HttpClient _client;
    private readonly BrevoSettings _settings;

    /// <summary>
    ///     Initializes the sender and validates that the Brevo credentials are present.
    /// </summary>
    /// <param name="client">The typed HTTP client pointing at the Brevo API.</param>
    /// <param name="settings">The notification email settings.</param>
    /// <exception cref="InvalidOperationException">Thrown when the API key or the sender address is missing.</exception>
    public BrevoEmailSender(HttpClient client, IOptions<EmailNotificationSettings> settings)
    {
        _settings = settings.Value.Brevo;
        if (string.IsNullOrWhiteSpace(_settings.ApiKey) || string.IsNullOrWhiteSpace(_settings.SenderEmail))
            throw new InvalidOperationException(
                "Email notifications require Notifications:Email:Brevo:ApiKey and SenderEmail.");

        _client = client;
        if (!_client.DefaultRequestHeaders.Contains("api-key"))
            _client.DefaultRequestHeaders.Add("api-key", _settings.ApiKey);
    }

    /// <inheritdoc />
    public bool IsEnabled => true;

    /// <inheritdoc />
    public async Task SendAsync(string recipientEmail, string subject, string htmlContent,
        CancellationToken cancellationToken = default)
    {
        var message = new
        {
            sender = new { email = _settings.SenderEmail, name = _settings.SenderName },
            to = new[] { new { email = recipientEmail } },
            subject,
            htmlContent
        };

        HttpResponseMessage response;
        try
        {
            response = await _client.PostAsJsonAsync("v3/smtp/email", message, cancellationToken);
        }
        catch (HttpRequestException)
        {
            throw new EmailDeliveryFailedException("Brevo could not be reached.");
        }

        // Only the status code: the body could echo the recipient or the content
        if (!response.IsSuccessStatusCode)
            throw new EmailDeliveryFailedException(
                $"Brevo rejected the email with status {(int)response.StatusCode}.");
    }
}
