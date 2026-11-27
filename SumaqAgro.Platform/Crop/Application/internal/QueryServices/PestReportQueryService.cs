using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Model.Queries;
using SumaqAgro.Platform.Crop.Domain.Repositories;
using SumaqAgro.Platform.Crop.Application.QueryServices;
namespace SumaqAgro.Platform.Crop.Application.Internal.QueryServices;
public class PestReportQueryService(IPestReportRepository repository) : IPestReportQueryService
{
    public Task<PestReport?> Handle(GetPestReportByIdQuery q,CancellationToken ct) => repository.FindByIdAsNoTrackingAsync(q.Id,ct);
    public Task<IEnumerable<PestReport>> Handle(GetPestReportsByPlotIdQuery q,CancellationToken ct) => repository.FindByPlotId(q.PlotId,ct);
}
