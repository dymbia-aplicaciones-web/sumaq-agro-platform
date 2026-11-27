namespace SumaqAgro.Platform.Profiles.Application.Internal.OutboundServices;

public interface IAdvisorPlotQuotaLock : IAsyncDisposable
{
    Task CommitAsync(CancellationToken ct);
}
