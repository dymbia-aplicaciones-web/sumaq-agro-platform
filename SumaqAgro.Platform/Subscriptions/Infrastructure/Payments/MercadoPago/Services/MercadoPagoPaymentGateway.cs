using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using SumaqAgro.Platform.Subscriptions.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Subscriptions.Infrastructure.Payments.MercadoPago.Configuration;

namespace SumaqAgro.Platform.Subscriptions.Infrastructure.Payments.MercadoPago.Services;

public class MercadoPagoPaymentGateway(HttpClient client, IOptions<MercadoPagoSettings> settings) : IPaymentGateway
{
    private readonly MercadoPagoSettings _settings = settings.Value;

    public async Task<CheckoutSession> CreateCheckout(CheckoutRequest checkout, CancellationToken ct)
    {
        var preference = new Dictionary<string, object?>
        {
            ["external_reference"] = checkout.Reference,
            ["items"] = new[] { new { id = checkout.Reference, title = checkout.Title, quantity = 1,
                unit_price = checkout.Amount, currency_id = checkout.Currency } },
            ["back_urls"] = new { success = _settings.ReturnUrl, pending = _settings.ReturnUrl, failure = _settings.ReturnUrl }
        };
        if (_settings.ReturnUrl.StartsWith("https://", StringComparison.Ordinal)) preference["auto_return"] = "approved";
        if (!string.IsNullOrWhiteSpace(_settings.NotificationUrl)) preference["notification_url"] = _settings.NotificationUrl;
        using var request = new HttpRequestMessage(HttpMethod.Post, "checkout/preferences") { Content = JsonContent.Create(preference) };
        request.Headers.TryAddWithoutValidation("X-Idempotency-Key", checkout.Reference);
        var payload = await Read(request, false, ct);
        if (payload is not { } document || ReadText(document, "id") is not { Length: > 0 } id || ReadUri(document, "init_point") is not { } url)
            throw new PaymentGatewayUnavailableException("Mercado Pago returned an invalid preference.");
        return new CheckoutSession(id, url, ReadUri(document, "sandbox_init_point"));
    }

    public async Task<string?> FindApprovedPaymentId(string reference, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get,
            $"v1/payments/search?status=approved&sort=date_created&criteria=desc&external_reference={Uri.EscapeDataString(reference)}");
        var payload = await Read(request, false, ct);
        if (payload is not { } data || !data.TryGetProperty("results", out var results)
            || results.ValueKind != JsonValueKind.Array)
            throw new PaymentGatewayUnavailableException("Mercado Pago returned an invalid search response.");

        foreach (var result in results.EnumerateArray())
        {
            if (result.ValueKind == JsonValueKind.Object && ReadText(result, "external_reference") == reference
                && ReadText(result, "status") == "approved"
                && ReadText(result, "id") is { Length: >= 1 and <= 30 } id && id.All(char.IsAsciiDigit))
                return id;
        }

        return null;
    }

    public async Task<ProviderPayment?> FindPayment(string providerPaymentId, CancellationToken ct)
    {
        if (providerPaymentId.Length is < 1 or > 30 || !providerPaymentId.All(char.IsAsciiDigit))
            throw new ArgumentException("Provider payment ID must contain 1 to 30 digits.");
        using var request = new HttpRequestMessage(HttpMethod.Get, $"v1/payments/{providerPaymentId}");
        var payload = await Read(request, true, ct);
        if (payload is not { } document || ReadText(document, "id") is not { Length: > 0 } id) return null;
        decimal? amount = document.TryGetProperty("transaction_amount", out var value) &&
            value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out var number) ? number : null;
        var status = ReadText(document, "status") switch
        {
            "approved" => EProviderPaymentStatus.Approved,
            "rejected" or "cancelled" or "refunded" or "charged_back" => EProviderPaymentStatus.Rejected,
            _ => EProviderPaymentStatus.Pending
        };
        return new ProviderPayment(id, ReadText(document, "external_reference"), status, amount, ReadText(document, "currency_id"));
    }

    private async Task<JsonElement?> Read(HttpRequestMessage request, bool allowNotFound, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(_settings.AccessToken)) throw new PaymentGatewayUnavailableException("Mercado Pago is not configured.");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.AccessToken);
        try
        {
            using var response = await client.SendAsync(request, ct);
            if (allowNotFound && response.StatusCode == HttpStatusCode.NotFound) return null;
            if (!response.IsSuccessStatusCode) throw new PaymentGatewayUnavailableException($"Mercado Pago answered status {(int)response.StatusCode}.");
            var payload = await response.Content.ReadFromJsonAsync<JsonElement>(ct);
            return payload.ValueKind == JsonValueKind.Object ? payload : null;
        }
        catch (HttpRequestException) { throw new PaymentGatewayUnavailableException("Mercado Pago could not be reached."); }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested) { throw new PaymentGatewayUnavailableException("Mercado Pago timed out."); }
        catch (JsonException) { throw new PaymentGatewayUnavailableException("Mercado Pago returned invalid JSON."); }
    }

    private static string? ReadText(JsonElement document, string name) => document.TryGetProperty(name, out var value) &&
        value.ValueKind is JsonValueKind.String or JsonValueKind.Number ? value.ToString() : null;
    private static Uri? ReadUri(JsonElement document, string name) => Uri.TryCreate(ReadText(document, name), UriKind.Absolute, out var uri) ? uri : null;
}
