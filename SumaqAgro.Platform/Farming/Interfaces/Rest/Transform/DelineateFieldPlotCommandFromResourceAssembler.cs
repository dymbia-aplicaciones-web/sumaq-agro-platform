using SumaqAgro.Platform.Farming.Domain.Model.Commands;
using SumaqAgro.Platform.Farming.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest.Transform;
public static class DelineateFieldPlotCommandFromResourceAssembler
{
    public static DelineateFieldPlotCommand ToCommandFromResource(long id, DelineatePlotBoundaryResource r) => new(id, r.Coordinates.Select(p => new Domain.Model.ValueObjects.GeoCoordinate(p?.Latitude ?? double.NaN, p?.Longitude ?? double.NaN)).ToArray());
}
