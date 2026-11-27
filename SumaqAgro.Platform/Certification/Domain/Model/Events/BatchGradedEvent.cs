using SumaqAgro.Platform.Shared.Domain.Model.Events;
namespace SumaqAgro.Platform.Certification.Domain.Model.Events;

public record BatchGradedEvent(long HarvestBatchId, string CropType) : IEvent;
