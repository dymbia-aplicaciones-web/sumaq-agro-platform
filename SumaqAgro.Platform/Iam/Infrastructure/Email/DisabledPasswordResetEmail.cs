using SumaqAgro.Platform.Iam.Application.Internal.OutboundServices;

namespace SumaqAgro.Platform.Iam.Infrastructure.Email;

public class DisabledPasswordResetEmail : IPasswordResetEmail
{
    public bool IsEnabled => false;
    public Task SendAsync(string email, string token, CancellationToken cancellationToken) => Task.CompletedTask;
}
