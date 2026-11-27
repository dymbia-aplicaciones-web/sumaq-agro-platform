namespace SumaqAgro.Platform.Subscriptions.Domain.Model.Commands;

/// <summary>
///     Command to stop the renewal of the subscription of an account.
/// </summary>
/// <param name="UserId">The IAM account that owns the subscription.</param>
public record CancelSubscriptionCommand(long UserId);
