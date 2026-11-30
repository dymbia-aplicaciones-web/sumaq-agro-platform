using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Model.Commands;
using SumaqAgro.Platform.Shared.Application.Model;
namespace SumaqAgro.Platform.Crop.Application.CommandServices;
public interface IClimateForecastCommandService
{
    Task<Result<ClimateForecast>> Handle(RecordClimateForecastCommand c,CancellationToken ct);
    Task<Result<IReadOnlyList<ClimateForecast>>> Handle(ImportClimateForecastCommand c,CancellationToken ct);
}
