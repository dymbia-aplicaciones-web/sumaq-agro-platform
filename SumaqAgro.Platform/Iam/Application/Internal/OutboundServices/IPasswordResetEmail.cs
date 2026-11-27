namespace SumaqAgro.Platform.Iam.Application.Internal.OutboundServices;

public interface IPasswordResetEmail
{
    bool IsEnabled { get; }
    Task SendAsync(string email, string token, CancellationToken ct);
}
