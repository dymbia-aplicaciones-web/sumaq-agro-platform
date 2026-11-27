namespace SumaqAgro.Platform.Subscriptions.Domain.Model.Queries;

/// <summary>
///     Query to get the payment attempts of an account.
/// </summary>
/// <param name="UserId">The IAM account that paid.</param>
public record GetPaymentsByUserIdQuery(long UserId);
