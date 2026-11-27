using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using SumaqAgro.Platform.Subscriptions.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Subscriptions.Infrastructure.Payments.MercadoPago.Configuration;

namespace SumaqAgro.Platform.Subscriptions.Infrastructure.Payments.MercadoPago.Services;

/// <summary>
///     Implementation of <see cref="IPaymentGateway" /> on top of Mercado Pago Checkout Pro.
/// </summary>
/// <remarks>
///     Creates a preference for the plan being paid and reads the resulting payment back from the
///     provider, so the outcome is never trusted from the browser or the notification.
/// </remarks>
public class MercadoPagoPaymentGateway : IPaymentGateway
{
    private readonly HttpClient _client;
    private readonly ILogger<MercadoPagoPaymentGateway> _logger;
    private readonly MercadoPagoSettings _settings;

    /// <summary>
    ///     Initializes the adapter and validates that the access token is present.
    /// </summary>
    /// <param name="client">The typed HTTP client pointing at the Mercado Pago API.</param>
    /// <param name="settings">The Mercado Pago settings.</param>
    /// <param name="logger">The logger.</param>
    public MercadoPagoPaymentGateway(HttpClient client, IOptions<MercadoPagoSettings> settings,
        ILogger<MercadoPagoPaymentGateway> logger)
    {
        _client = client;
        _logger = logger;
        _settings = settings.Value;

        if (!string.IsNullOrWhiteSpace(_settings.AccessToken))
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _settings.AccessToken);
    }

    /// <inheritdoc />
    public async Task<CheckoutSession> CreateCheckout(CheckoutRequest request,
        CancellationToken cancellationToken)
    {
        EnsureConfigured();

        var preference = new Dictionary<string, object?>
        {
            ["external_reference"] = request.Reference,
            ["items"] = new[]
            {
                new
                {
                    title = request.Title,
                    quantity = 1,
                    unit_price = request.Amount,
                    currency_id = request.Currency
                }
            }
        };

        if (!string.IsNullOrWhiteSpace(_settings.ReturnUrl))
        {
            preference["back_urls"] = new
            {
                success = _settings.ReturnUrl,
                pending = _settings.ReturnUrl,
                failure = _settings.ReturnUrl
            };
            preference["auto_return"] = "approved";
        }

        if (!string.IsNullOrWhiteSpace(_settings.NotificationUrl))
            preference["notification_url"] = _settings.NotificationUrl;

        HttpResponseMessage response;
        try
        {
            response = await _client.PostAsJsonAsync("checkout/preferences", preference, cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            _logger.LogWarning(exception, "Mercado Pago could not be reached while creating a checkout.");
            throw new PaymentGatewayUnavailableException("Mercado Pago could not be reached.");
        }

        if (!response.IsSuccessStatusCode)
            throw new PaymentGatewayUnavailableException(
                $"Mercado Pago rejected the checkout with status {(int)response.StatusCode}.");

        var preferenceDocument = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken);
        var checkoutId = preferenceDocument.TryGetProperty("id", out var id) ? id.ToString() : string.Empty;
        var checkoutUrl = ReadUri(preferenceDocument, "init_point")
                          ?? throw new PaymentGatewayUnavailableException(
                              "Mercado Pago did not return a checkout URL.");

        return new CheckoutSession(checkoutId, checkoutUrl, ReadUri(preferenceDocument, "sandbox_init_point"));
    }

    /// <inheritdoc />
    public async Task<ProviderPayment?> FindPayment(string providerPaymentId,
        CancellationToken cancellationToken)
    {
        EnsureConfigured();

        HttpResponseMessage response;
        try
        {
            response = await _client.GetAsync($"v1/payments/{providerPaymentId}", cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            _logger.LogWarning(exception, "Mercado Pago could not be reached while reading a payment.");
            throw new PaymentGatewayUnavailableException("Mercado Pago could not be reached.");
        }

        if (response.StatusCode == HttpStatusCode.NotFound) return null;

        if (!response.IsSuccessStatusCode)
            throw new PaymentGatewayUnavailableException(
                $"Mercado Pago answered the payment with status {(int)response.StatusCode}.");

        var payment = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken);
        var status = payment.TryGetProperty("status", out var statusElement) ? statusElement.GetString() : null;
        var reference = payment.TryGetProperty("external_reference", out var referenceElement)
            ? referenceElement.GetString()
            : null;
        var amount = payment.TryGetProperty("transaction_amount", out var amountElement) &&
                     amountElement.ValueKind == JsonValueKind.Number
            ? amountElement.GetDecimal()
            : (decimal?)null;
        var currency = payment.TryGetProperty("currency_id", out var currencyElement)
            ? currencyElement.GetString()
            : null;

        return new ProviderPayment(providerPaymentId, reference, ToStatus(status), amount, currency);
    }

    private void EnsureConfigured()
    {
        if (string.IsNullOrWhiteSpace(_settings.AccessToken))
            throw new PaymentGatewayUnavailableException("Mercado Pago is not configured.");
    }

    private static Uri? ReadUri(JsonElement document, string propertyName) =>
        document.TryGetProperty(propertyName, out var element) &&
        Uri.TryCreate(element.GetString(), UriKind.Absolute, out var uri)
            ? uri
            : null;

    private static EProviderPaymentStatus ToStatus(string? status) => status switch
    {
        "approved" => EProviderPaymentStatus.Approved,
        "authorized" => EProviderPaymentStatus.Approved,
        "pending" => EProviderPaymentStatus.Pending,
        "in_process" => EProviderPaymentStatus.Pending,
        "in_mediation" => EProviderPaymentStatus.Pending,
        _ => EProviderPaymentStatus.Rejected
    };
}
