using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Model.Queries;
namespace SumaqAgro.Platform.Crop.Application.QueryServices;
public interface IPestReportQueryService
{
    Task<PestReport?> Handle(GetPestReportByIdQuery q,CancellationToken ct);
    Task<IEnumerable<PestReport>> Handle(GetPestReportsByPlotIdQuery q,CancellationToken ct);
}
