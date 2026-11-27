using SumaqAgro.Platform.Farming.Domain.Model.Aggregates;
using SumaqAgro.Platform.Farming.Domain.Model.Commands;
using SumaqAgro.Platform.Shared.Application.Model;
namespace SumaqAgro.Platform.Farming.Application.CommandServices;
public interface IFieldPlotCommandService
{
    Task<Result<FieldPlot>> Handle(RegisterFieldPlotCommand command, CancellationToken ct);
    Task<Result<FieldPlot>> Handle(DelineateFieldPlotCommand command, CancellationToken ct);
    Task<Result<FieldPlot>> Handle(RecordSoilBaselineCommand command, CancellationToken ct);
    Task<Result<FieldPlot>> Handle(LinkPlotPolygonCommand command, CancellationToken ct);
}
