using System.ComponentModel.DataAnnotations;

namespace SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Resources;

/// <summary>
///     Confirm payment resource for the REST API.
/// </summary>
/// <param name="PaymentId">The payment id given by the provider, digits only.</param>
public record ConfirmPaymentResource(
    [param: Required(ErrorMessage = "Required"), RegularExpression("^[0-9]{1,30}$", ErrorMessage = "RegularExpression")]
    string PaymentId);
