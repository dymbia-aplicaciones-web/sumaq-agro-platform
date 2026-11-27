using SumaqAgro.Platform.Certification.Domain.Model.Aggregates;
using SumaqAgro.Platform.Certification.Domain.Model.Commands;
using SumaqAgro.Platform.Shared.Application.Model;
namespace SumaqAgro.Platform.Certification.Application.CommandServices;

public interface IHarvestBatchCommandService
{
    Task<Result<HarvestBatch>> Handle(RegisterHarvestBatchCommand command, CancellationToken ct);
    Task<Result<HarvestBatch>> Handle(WeighHarvestBatchCommand command, CancellationToken ct);
    Task<Result<HarvestBatch>> Handle(ExtractRepresentativeSampleCommand command, CancellationToken ct);
    Task<Result<HarvestBatch>> Handle(GradePotatoCalibersCommand command, CancellationToken ct);
    Task<Result<HarvestBatch>> Handle(CupCoffeeCommand command, CancellationToken ct);
}
