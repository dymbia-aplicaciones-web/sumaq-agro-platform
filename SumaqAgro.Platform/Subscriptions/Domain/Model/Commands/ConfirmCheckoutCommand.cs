namespace SumaqAgro.Platform.Subscriptions.Domain.Model.Commands;

public sealed record ConfirmCheckoutCommand(string Reference, long UserId);
