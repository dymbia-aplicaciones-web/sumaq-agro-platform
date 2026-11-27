using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using SumaqAgro.Platform.Certification.Domain.Model;
using SumaqAgro.Platform.Certification.Domain.Model.Errors;
using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Shared.Domain.Repositories;
namespace SumaqAgro.Platform.Certification.Application.Internal.CommandServices;

internal static class CertificationResults
{
    internal static Result<T> Fail<T>(CertificationError e) => Result<T>.Failure(CertificationErrors.For(e), e);
    internal static async Task<Result<T>> Save<T>(T entity, IUnitOfWork work, CertificationError duplicate, CancellationToken ct)
    {
        try { await work.CompleteAsync(ct); return Result<T>.Success(entity); }
        catch (DbUpdateConcurrencyException) { return Fail<T>(CertificationError.ConcurrentChange); }
        catch (DbUpdateException e) when (e.InnerException is MySqlException { Number: 1062 }) { return Fail<T>(duplicate); }
    }
}
