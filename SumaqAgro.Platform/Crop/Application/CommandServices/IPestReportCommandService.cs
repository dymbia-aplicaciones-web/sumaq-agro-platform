using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Model.Commands;
using SumaqAgro.Platform.Shared.Application.Model;
namespace SumaqAgro.Platform.Crop.Application.CommandServices;
public interface IPestReportCommandService
{
    Task<Result<PestReport>> Handle(RecordPestReportCommand c,CancellationToken ct);
    Task<Result<long>> Handle(DeletePestReportCommand c,CancellationToken ct);
    Task<Result<PestReport>> Handle(MarkPestReportAsInspectedCommand c,CancellationToken ct);
    Task<Result<PestReport>> Handle(ResolvePestReportCommand c,CancellationToken ct);
}
