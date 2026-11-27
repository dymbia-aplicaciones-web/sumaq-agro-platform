using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using SumaqAgro.Platform.Iam.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Iam.Infrastructure.Email.Configuration;

namespace SumaqAgro.Platform.Iam.Infrastructure.Email.Brevo.Services;

public class BrevoPasswordResetEmail(HttpClient client, IOptions<PasswordRecoverySettings> settings) : IPasswordResetEmail
{
    public bool IsEnabled => true;

    public async Task SendAsync(string email, string token, CancellationToken cancellationToken)
    {
        var configuration = settings.Value;
        if (string.IsNullOrWhiteSpace(configuration.Brevo.ApiKey) ||
            string.IsNullOrWhiteSpace(configuration.Brevo.SenderEmail) ||
            !Uri.TryCreate(configuration.ResetUrl, UriKind.Absolute, out var resetUri))
            throw new HttpRequestException("Password recovery email is not configured.");

        var link = WebUtility.HtmlEncode(QueryHelpers.AddQueryString(resetUri.AbsoluteUri, "token", token));
        using var request = new HttpRequestMessage(HttpMethod.Post, "v3/smtp/email");
        request.Headers.Add("api-key", configuration.Brevo.ApiKey);
        request.Content = JsonContent.Create(new
        {
            sender = new { email = configuration.Brevo.SenderEmail, name = "SumaqAgro" },
            to = new[] { new { email } },
            subject = "Restablece tu contraseña de SumaqAgro",
            htmlContent = $"<p>Recibimos una solicitud para restablecer tu contraseña en SumaqAgro.</p><p><a href=\"{link}\">Restablecer contraseña</a></p><p>Si no solicitaste este cambio, puedes ignorar este correo.</p>"
        });
        using var response = await client.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
