using SumaqAgro.Platform.Shared.Application.Internal.OutboundServices;
namespace SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
public class AfterCommitActions(ILogger<AfterCommitActions> logger) : IAfterCommitActions
{
    private readonly Queue<Func<CancellationToken, Task>> _actions = new();
    public void Enqueue(Func<CancellationToken, Task> action) => _actions.Enqueue(action);
    public void Discard() => _actions.Clear();
    public async Task ExecuteAsync(CancellationToken ct)
    {
        while (_actions.TryDequeue(out var action))
        {
            try { await action(ct); }
            catch (Exception) { logger.LogWarning("A notification could not be delivered after commit."); }
        }
    }
}
