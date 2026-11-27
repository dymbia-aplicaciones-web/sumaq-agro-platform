using SumaqAgro.Platform.Shared.Application.Internal.OutboundServices;
using Microsoft.EntityFrameworkCore.Storage;
using SumaqAgro.Platform.Iam.Domain.Repositories;

namespace SumaqAgro.Platform.Iam.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

internal sealed class UserRegistrationTransaction(IDbContextTransaction transaction, IAfterCommitActions actions) : IUserRegistrationTransaction
{
    private bool _committed;
    public async Task CommitAsync(CancellationToken ct)
    {
        await transaction.CommitAsync(ct);
        await transaction.DisposeAsync();
        _committed = true;
        await actions.ExecuteAsync(CancellationToken.None);
    }
    public async ValueTask DisposeAsync()
    {
        if (!_committed) { actions.Discard(); await transaction.DisposeAsync(); }
    }
}
