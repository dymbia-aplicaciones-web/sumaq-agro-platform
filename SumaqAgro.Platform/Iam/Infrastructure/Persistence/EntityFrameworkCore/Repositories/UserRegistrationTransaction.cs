using Microsoft.EntityFrameworkCore.Storage;
using SumaqAgro.Platform.Iam.Domain.Repositories;

namespace SumaqAgro.Platform.Iam.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

internal sealed class UserRegistrationTransaction(IDbContextTransaction transaction) : IUserRegistrationTransaction
{
    public Task CommitAsync(CancellationToken cancellationToken) => transaction.CommitAsync(cancellationToken);
    public ValueTask DisposeAsync() => transaction.DisposeAsync();
}
