using System.ComponentModel.DataAnnotations;

namespace SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Resources;

/// <summary>
///     Confirm payment resource for the REST API.
/// </summary>
/// <param name="ProviderPaymentId">The payment id given by the provider, digits only.</param>
public record ConfirmPaymentResource(
    [property: Required, RegularExpression(@"^\d{1,30}$")]
    string ProviderPaymentId);
