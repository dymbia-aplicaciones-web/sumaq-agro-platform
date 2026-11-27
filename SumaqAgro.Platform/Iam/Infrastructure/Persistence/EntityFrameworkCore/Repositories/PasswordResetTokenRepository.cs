using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Iam.Domain.Model.Aggregates;
using SumaqAgro.Platform.Iam.Domain.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

namespace SumaqAgro.Platform.Iam.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
///     Represents the password reset token repository in the SumaqAgro platform.
/// </summary>
/// <param name="context">The <see cref="AppDbContext" /> to use.</param>
public class PasswordResetTokenRepository(AppDbContext context) : IPasswordResetTokenRepository
{
    /// <inheritdoc />
    public void Add(PasswordResetToken token) => context.Add(token);

    /// <inheritdoc />
    public Task<PasswordResetToken?> FindByDigestAsync(string digest, CancellationToken cancellationToken) =>
        context.Set<PasswordResetToken>().SingleOrDefaultAsync(token => token.Digest == digest, cancellationToken);
}
