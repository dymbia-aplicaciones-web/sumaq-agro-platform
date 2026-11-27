using SumaqAgro.Platform.Shared.Domain.Model.Events;
namespace SumaqAgro.Platform.Certification.Domain.Model.Events;

public record DeliveredBatchWeighedEvent(long HarvestBatchId, long PlotId, decimal NetWeightKg) : IEvent;
