using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Shared.Domain.Repositories;
using SumaqAgro.Platform.Subscriptions.Application.CommandServices;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Commands;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Entities;
using SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Subscriptions.Domain.Repositories;

namespace SumaqAgro.Platform.Subscriptions.Application.Internal.CommandServices;

/// <summary>
///     Plan command service.
/// </summary>
/// <param name="planRepository">The plan repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public class PlanCommandService(IPlanRepository planRepository, IUnitOfWork unitOfWork) : IPlanCommandService
{
    private static readonly Plan[] Catalog =
    [
        new(EPlanCode.Seed, 19m, 190m, 3, 0, 0),
        new(EPlanCode.CooperativePro, 149m, 1490m, 0, 100, 0),
        new(EPlanCode.TechnicalAdvisor, 89m, 890m, 0, 0, 20)
    ];

    /// <inheritdoc />
    public async Task<Result> Handle(SeedPlansCommand command, CancellationToken cancellationToken)
    {
        var added = false;

        foreach (var plan in Catalog)
        {
            if (await planRepository.ExistsByCodeAsync(plan.Code, cancellationToken)) continue;
            await planRepository.AddAsync(plan, cancellationToken);
            added = true;
        }

        if (added) await unitOfWork.CompleteAsync(cancellationToken);

        return Result.Success();
    }
}
