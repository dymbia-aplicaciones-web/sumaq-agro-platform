using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using SumaqAgro.Platform.Subscriptions.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Subscriptions.Infrastructure.Payments.MercadoPago.Configuration;
using SumaqAgro.Platform.Subscriptions.Infrastructure.Payments.MercadoPago.Services;

namespace SharedIam.Verification;

internal static class MercadoPagoChecks
{
    public static async Task Run(Action<bool, string> check)
    {
        using var handler = new ProviderHandler();
        using var client = new HttpClient(handler) { BaseAddress = new Uri("https://provider.example/") };
        var settings = new MercadoPagoSettings { AccessToken = "test-only", ReturnUrl = "http://localhost/return" };
        var gateway = new MercadoPagoPaymentGateway(client, Options.Create(settings));
        handler.Response = """{"id":"pref1","init_point":"https://checkout.example/1"}""";
        await gateway.CreateCheckout(new CheckoutRequest("mp-reference", "Plan", 49m, "PEN"), default);
        using var payload = JsonDocument.Parse(handler.Payload!);
        check(handler.Path == "/checkout/preferences" && handler.IdempotencyKey == "mp-reference" && handler.Authorization == "Bearer test-only" &&
            payload.RootElement.GetProperty("items")[0].GetProperty("id").GetString() == "mp-reference", "Mercado Pago request includes item reference, Bearer and idempotency key");
        check(!payload.RootElement.TryGetProperty("auto_return", out _), "Mercado Pago localhost return omits auto_return");
        settings.ReturnUrl = "https://frontend.example/return";
        await gateway.CreateCheckout(new CheckoutRequest("mp-second", "Plan", 49m, "PEN"), default);
        check(handler.Payload!.Contains("auto_return"), "Mercado Pago HTTPS return enables approved auto_return");
        foreach (var status in new[] { "authorized", "pending", "in_process", "in_mediation", "unknown" })
        {
            handler.Response = $$"""{"id":123,"external_reference":"mp-reference","status":"{{status}}","transaction_amount":49,"currency_id":"PEN"}""";
            var payment = await gateway.FindPayment("123", default);
            check(payment!.Status == EProviderPaymentStatus.Pending, $"Mercado Pago {status} remains pending");
        }
        handler.Response = """{"id":123,"external_reference":"mp-reference","status":"approved","transaction_amount":49,"currency_id":"PEN"}""";
        check((await gateway.FindPayment("123", default))!.Status == EProviderPaymentStatus.Approved, "Mercado Pago approved is the only approval status");
        foreach (var status in new[] { "rejected", "cancelled", "refunded", "charged_back" })
        {
            handler.Response = $$"""{"id":123,"status":"{{status}}"}""";
            check((await gateway.FindPayment("123", default))!.Status == EProviderPaymentStatus.Rejected, $"Mercado Pago {status} maps to rejected");
        }
        handler.Response = """{"results":[{"id":111,"external_reference":"other","status":"approved"},{"id":222,"external_reference":"mp-reference","status":"pending"},{"id":333,"external_reference":"mp-reference","status":"approved"}]}""";
        check(await gateway.FindApprovedPaymentId("mp-reference", default) == "333" && handler.Path == "/v1/payments/search",
            "Mercado Pago search matches the exact approved external reference");
        handler.Status = HttpStatusCode.NotFound;
        check(await gateway.FindPayment("123", default) is null, "Mercado Pago 404 maps to unknown payment");
        handler.Status = HttpStatusCode.OK;
        handler.Response = "malformed";
        var unavailable = false;
        try { await gateway.FindPayment("123", default); } catch (PaymentGatewayUnavailableException) { unavailable = true; }
        check(unavailable, "malformed provider JSON becomes gateway unavailable");
    }
    private sealed class ProviderHandler : HttpMessageHandler
    {
        public string Response = "{}";
        public HttpStatusCode Status = HttpStatusCode.OK;
        public string? Payload, Path, IdempotencyKey, Authorization;
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Payload = request.Content is null ? null : await request.Content.ReadAsStringAsync(ct);
            Path = request.RequestUri!.AbsolutePath;
            IdempotencyKey = request.Headers.TryGetValues("X-Idempotency-Key", out var values) ? values.Single() : null;
            Authorization = request.Headers.Authorization?.ToString();
            return new HttpResponseMessage(Status) { Content = new StringContent(Response, Encoding.UTF8, "application/json") };
        }
    }
}
