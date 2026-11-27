using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Model.Queries;
using SumaqAgro.Platform.Crop.Domain.Repositories;
using SumaqAgro.Platform.Crop.Application.QueryServices;
namespace SumaqAgro.Platform.Crop.Application.Internal.QueryServices;
public class TechnicalPrescriptionQueryService(ITechnicalPrescriptionRepository repository) : ITechnicalPrescriptionQueryService
{
    public Task<TechnicalPrescription?> Handle(GetTechnicalPrescriptionByIdQuery q,CancellationToken ct) => repository.FindByIdAsNoTrackingAsync(q.Id,ct);
    public Task<IEnumerable<TechnicalPrescription>> Handle(GetTechnicalPrescriptionsByPlotIdQuery q,CancellationToken ct) => repository.FindByPlotId(q.PlotId,ct);
}
