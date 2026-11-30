using SumaqAgro.Platform.Farming.Domain.Model.Commands;
using SumaqAgro.Platform.Farming.Domain.Model.Events;
using SumaqAgro.Platform.Farming.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Shared.Domain.Model.Aggregates.Internal;
namespace SumaqAgro.Platform.Farming.Domain.Model.Aggregates;
public class FieldPlot : AggregateRoot
{
    private FieldPlot() { }
    public FieldPlot(long ownerUserId, string name, string region, decimal areaHectares, long? cooperativeId = null, long? cooperativeMemberId = null)
    {
        if (ownerUserId <= 0 || areaHectares < 0) throw new ArgumentException("Invalid owner or area.");
        ArgumentException.ThrowIfNullOrWhiteSpace(name); ArgumentException.ThrowIfNullOrWhiteSpace(region);
        if ((cooperativeId is null) != (cooperativeMemberId is null) || cooperativeId is <= 0 || cooperativeMemberId is <= 0)
            throw new ArgumentException("Cooperative and member must be supplied together.");
        OwnerUserId = ownerUserId; Name = name; Region = region; AreaHectares = areaHectares;
        CooperativeId = cooperativeId; CooperativeMemberId = cooperativeMemberId;
    }
    public FieldPlot(RegisterFieldPlotCommand c) : this(c.OwnerUserId, c.Name, c.Region, c.AreaHectares, c.CooperativeId, c.CooperativeMemberId) { }
    public FieldPlotId Id { get; private set; }
    public long OwnerUserId { get; private set; }
    public long? CooperativeId { get; private set; }
    public long? CooperativeMemberId { get; private set; }
    public string Name { get; private set; } = "";
    public string Region { get; private set; } = "";
    public string Status { get; private set; } = "WITHOUT_POLYGON";
    public decimal AreaHectares { get; private set; }
    public string? AgroMonitoringPolygonId { get; private set; }
    public GeoCoordinate[]? Boundary { get; private set; }
    public SoilBaseline? SoilBaseline { get; private set; }
    public void RecordSoilBaseline(SoilBaseline baseline) { ArgumentNullException.ThrowIfNull(baseline); SoilBaseline = baseline; }
    public void Delineate(PlotBoundary boundary)
    {
        ArgumentNullException.ThrowIfNull(boundary);
        if (boundary.Area is < 1 or > 3000) throw new ArgumentException("Polygon area must be between 1 and 3000 hectares.");
        var previous = AgroMonitoringPolygonId;
        Boundary = boundary.Vertices.ToArray(); AreaHectares = boundary.Area;
        AgroMonitoringPolygonId = null; Status = "WITHOUT_POLYGON";
        AddDomainEvent(new PlotBoundaryDelineatedEvent(Id, Name, boundary, previous));
    }
    public void LinkPolygon(string polygonId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(polygonId);
        if (Boundary is null) throw new InvalidOperationException("A boundary is required before linking a polygon.");
        AgroMonitoringPolygonId = polygonId; Status = "ACTIVE_MONITORING";
        AddDomainEvent(new FieldPlotPolygonLinkedEvent(Id, polygonId));
    }
}
