using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Model.Queries;
namespace SumaqAgro.Platform.Crop.Application.QueryServices;
public interface ITechnicalPrescriptionQueryService
{
    Task<TechnicalPrescription?> Handle(GetTechnicalPrescriptionByIdQuery q,CancellationToken ct);
    Task<IEnumerable<TechnicalPrescription>> Handle(GetTechnicalPrescriptionsByPlotIdQuery q,CancellationToken ct);
}
