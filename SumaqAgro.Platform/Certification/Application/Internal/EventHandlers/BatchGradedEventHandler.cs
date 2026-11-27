using SumaqAgro.Platform.Certification.Domain.Model.Events;
using SumaqAgro.Platform.Certification.Domain.Repositories;
using SumaqAgro.Platform.Shared.Application.Internal.EventHandlers;
namespace SumaqAgro.Platform.Certification.Application.Internal.EventHandlers;

public sealed class BatchGradedEventHandler(IHarvestBatchRepository batches) : IEventHandler<BatchGradedEvent>
{
    public async Task Handle(BatchGradedEvent e, CancellationToken ct)
    {
        var batch = await batches.FindByIdAsync(e.HarvestBatchId, ct);
        if (batch is null || batch.Status != "GRADED" || batch.QualityCategory is not null) return;
        if (batch.CropType == "ANDEAN_POTATO")
            batch.AssignQualityScore(batch.FirstCaliberPercentage!.Value, batch.PestDamagePercentage > 15 ? "B_GRADE_REQUIRES_SORTING" : batch.FirstCaliberPercentage >= 50 ? "PREMIUM_GOLD" : "STANDARD");
        else batch.AssignQualityScore(batch.CoffeeCuppingScore!.Value, !batch.CoffeeFermentDefect && batch.CoffeeCuppingScore >= 80 ? "SPECIALTY_COFFEE" : "COMMERCIAL_COFFEE");
    }
}
