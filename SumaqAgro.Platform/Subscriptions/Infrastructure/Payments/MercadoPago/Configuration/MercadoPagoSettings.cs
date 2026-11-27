namespace SumaqAgro.Platform.Subscriptions.Infrastructure.Payments.MercadoPago.Configuration;

/// <summary>
///     Settings of the Mercado Pago Checkout Pro adapter.
/// </summary>
/// <remarks>
///     Bound from the <c>Payments:MercadoPago</c> section of the application configuration.
/// </remarks>
public class MercadoPagoSettings
{
    /// <summary>
    ///     Gets or sets the base address of the Mercado Pago API.
    /// </summary>
    public string BaseUrl { get; set; } = "https://api.mercadopago.com";

    /// <summary>
    ///     Gets or sets the access token of the application. Use the test credentials in development.
    /// </summary>
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the page of the frontend the producer returns to after paying.
    /// </summary>
    public string ReturnUrl { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the public URL of the payment notifications endpoint. Empty on localhost.
    /// </summary>
    public string NotificationUrl { get; set; } = string.Empty;
}
