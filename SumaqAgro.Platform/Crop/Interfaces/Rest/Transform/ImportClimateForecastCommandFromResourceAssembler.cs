using SumaqAgro.Platform.Crop.Domain.Model.Commands;
using SumaqAgro.Platform.Crop.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Crop.Interfaces.Rest.Transform;
public static class ImportClimateForecastCommandFromResourceAssembler
{
    public static ImportClimateForecastCommand ToCommandFromResource(long userId,ImportClimateForecastResource r) => new(r.PlotId,userId);
}
