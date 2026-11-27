using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Model.Commands;
using SumaqAgro.Platform.Shared.Application.Model;
namespace SumaqAgro.Platform.Crop.Application.CommandServices;
public interface ITechnicalPrescriptionCommandService
{
    Task<Result<TechnicalPrescription>> Handle(IssueTechnicalPrescriptionCommand c,CancellationToken ct);
    Task<Result<TechnicalPrescription>> Handle(RegisterTechnicalPrescriptionApplicationCommand c,CancellationToken ct);
}
