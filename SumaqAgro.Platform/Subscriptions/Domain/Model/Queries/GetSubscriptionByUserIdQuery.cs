namespace SumaqAgro.Platform.Subscriptions.Domain.Model.Queries;

/// <summary>
///     Query to get the subscription of an account.
/// </summary>
/// <param name="UserId">The IAM account that owns the subscription.</param>
public record GetSubscriptionByUserIdQuery(long UserId);
