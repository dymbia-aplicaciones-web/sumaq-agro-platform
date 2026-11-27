namespace SumaqAgro.Platform.Subscriptions.Domain.Model.Commands;
public record ConfirmPaymentCommand
{
    public ConfirmPaymentCommand(string providerPaymentId, long? requestedByUserId)
    {
        var id = providerPaymentId?.Trim();
        if (id is null || id.Length is < 1 or > 30 || !id.All(char.IsAsciiDigit))
            throw new ArgumentException("Provider payment ID must contain 1 to 30 digits.");
        ProviderPaymentId = id;
        RequestedByUserId = requestedByUserId;
    }
    public string ProviderPaymentId { get; }
    public long? RequestedByUserId { get; }
}
