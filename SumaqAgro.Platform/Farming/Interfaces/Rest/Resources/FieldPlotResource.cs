using System.ComponentModel.DataAnnotations;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest.Resources;
public record FieldPlotResource(
    long Id,
    long OwnerUserId,
    string Name,
    string Region,
    string Status,
    decimal AreaHectares,
    string? AgroMonitoringPolygonId,
    IEnumerable<GeoCoordinateResource> Boundary,
    SoilBaselineResource? SoilBaseline,
    long? CooperativeId,
    long? CooperativeMemberId);
