using SumaqAgro.Platform.Subscriptions.Application.CommandServices;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Commands;

namespace SumaqAgro.Platform.Subscriptions.Application.Internal.EventHandlers;

/// <summary>
///     Seeds the subscription catalog once the application is ready.
/// </summary>
/// <remarks>
///     ASP.NET Core equivalent of the Spring <c>ApplicationReadyEvent</c> listener: it runs after the
///     pending migrations have been applied and before the server starts accepting requests.
/// </remarks>
/// <param name="serviceScopeFactory">The scope factory used to resolve the scoped plan command service.</param>
/// <param name="logger">The logger.</param>
public class PlanCatalogReadyEventHandler(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<PlanCatalogReadyEventHandler> logger)
    : IHostedService
{
    /// <inheritdoc />
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = serviceScopeFactory.CreateScope();
        var planCommandService = scope.ServiceProvider.GetRequiredService<IPlanCommandService>();

        await planCommandService.Handle(new SeedPlansCommand(), cancellationToken);
        logger.LogInformation("The subscription catalog is ready.");
    }

    /// <inheritdoc />
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
