using SumaqAgro.Platform.Iam.Domain.Model.Events;
using SumaqAgro.Platform.Shared.Application.Internal.EventHandlers;
namespace SumaqAgro.Platform.Iam.Application.Internal.EventHandlers;
public class UserRegisteredEventHandler(ILogger<UserRegisteredEventHandler> logger) : IEventHandler<UserRegisteredEvent>
{
    public Task Handle(UserRegisteredEvent domainEvent, CancellationToken cancellationToken)
    {
        logger.LogInformation("Registered user {UserId}", domainEvent.UserId);
        return Task.CompletedTask;
    }
}
