using SumaqAgro.Platform.Farming.Domain.Model.Aggregates;
using SumaqAgro.Platform.Farming.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest.Transform;
public static class FieldPlotResourceFromEntityAssembler
{
    public static FieldPlotResource ToResourceFromEntity(FieldPlot e) => new(e.Id, e.OwnerUserId, e.Name, e.Region, e.Status, e.AreaHectares, e.AgroMonitoringPolygonId, (e.Boundary ?? []).Select(p => new GeoCoordinateResource(p.Latitude, p.Longitude)), e.SoilBaseline is null ? null : new SoilBaselineResource(e.SoilBaseline.Ph, e.SoilBaseline.Texture, e.SoilBaseline.OrganicMatterPercentage, e.SoilBaseline.RecordedAt), e.CooperativeId, e.CooperativeMemberId);
}
