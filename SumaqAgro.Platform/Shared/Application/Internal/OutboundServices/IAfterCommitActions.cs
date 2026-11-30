namespace SumaqAgro.Platform.Shared.Application.Internal.OutboundServices;
public interface IAfterCommitActions
{
    void Enqueue(Func<CancellationToken, Task> action);
    Task ExecuteAsync(CancellationToken ct);
    void Discard();
}
